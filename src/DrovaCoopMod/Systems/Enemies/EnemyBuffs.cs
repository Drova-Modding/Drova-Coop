using Drova_Modding_API.Access;
using Drova_Modding_API.Systems.Networking;
using Drova_Modding_API.Systems.Spawning;
using DrovaCoopMod.Messages;
using DrovaCoopMod.Systems.Session;
using Il2CppDrova;

namespace DrovaCoopMod.Systems.Enemies
{
    /// <summary>
    /// Makes an enemy that a mod buffed on the host as strong for everybody, and its kill worth as much. The host repeats
    /// every buff, so a late joiner and a body that is still loading get theirs too.
    /// </summary>
    internal sealed class EnemyBuffs : ICoopSystem
    {
        private const float RepeatSeconds = 1f;

        /// <summary>Host: the buffed enemies. Kept without a session as well, since somebody can still join.</summary>
        private static readonly List<(Actor Enemy, ActorBuff Buff)> Buffed = new();

        /// <summary>Client: the body that has its buff. A body that is built again has lost it.</summary>
        private static readonly Dictionary<EnemyNetId, IntPtr> AppliedTo = new();

        private static readonly Queue<EnemyBuffMessage> Incoming = new();

        private static float _sinceSent;

        /// <summary>Copies this client has buffed. For tests.</summary>
        internal static int Applied { get; private set; }

        void ICoopSystem.Initialize(HarmonyLib.Harmony harmony)
        {
            SpawnTracker.OnBuffed += (enemy, buff) => Buffed.Add((enemy, buff));
        }

        void ICoopSystem.RegisterMessages()
        {
            CoopSession.Register<EnemyBuffMessage>(MessageIds.EnemyBuff,
                (_, m) => CoopSession.QueueFromHost(m, Incoming, CoopSession.MaxPendingFromHost, "enemy buffs"), worldOnly: true);
        }

        void ICoopSystem.Update(float unscaledDeltaTime)
        {
            while (Incoming.TryDequeue(out EnemyBuffMessage message)) Apply(message);

            _sinceSent += unscaledDeltaTime;
            if (_sinceSent < RepeatSeconds) return;

            _sinceSent = 0f;
            Buffed.RemoveAll(buffed => buffed.Enemy == null || buffed.Enemy.GetHealth().IsDead);
            if (!CoopSession.HostsWorld) return;

            foreach ((Actor enemy, ActorBuff buff) in Buffed)
            {
                if (EnemyRegistry.TryGetSessionId(enemy, out EnemyNetId id)) NetworkAccess.SendToAll(ToMessage(id, buff));
            }
        }

        private static EnemyBuffMessage ToMessage(EnemyNetId id, ActorBuff buff)
        {
            return new EnemyBuffMessage
            {
                NetId = id,
                DamageFactor = buff.DamageFactor,
                DamagePoints = buff.DamagePoints,
                ArmourFactor = buff.ArmorFactor,
                ArmourPoints = buff.Armor,
                MagicResistanceFactor = buff.MagicResistanceFactor,
                MagicResistancePoints = buff.MagicResistance,
                ExperienceFactor = buff.ExperienceFactor,
                ExperiencePoints = buff.ExperiencePoints,
                MoveSpeedFactor = buff.MoveSpeedFactor,
                AttackSpeedFactor = buff.AttackSpeedFactor,
            };
        }

        private static void Apply(in EnemyBuffMessage message)
        {
            if (!message.IsPlausible() || !EnemyRegistry.TryGetBody(message.NetId, out Actor? body)) return;
            if (AppliedTo.TryGetValue(message.NetId, out IntPtr buffed) && buffed == body.Pointer) return;

            Health health = body.GetHealth();
            int current = health.CurHealth;
            ActorBuff buff = new(DamageFactor: message.DamageFactor, Armor: message.ArmourPoints, MagicResistance: message.MagicResistancePoints)
            {
                DamagePoints = message.DamagePoints,
                ArmorFactor = message.ArmourFactor,
                MagicResistanceFactor = message.MagicResistanceFactor,
                ExperienceFactor = message.ExperienceFactor,
                ExperiencePoints = message.ExperiencePoints,
                MoveSpeedFactor = message.MoveSpeedFactor,
                AttackSpeedFactor = message.AttackSpeedFactor,
            };
            if (!ActorBuffAccess.TryApply(body, buff)) return;

            // A buff heals, but the enemy may have been hit before this player joined.
            health.SetHealth(current, null);
            AppliedTo[message.NetId] = body.Pointer;
            Applied++;
        }

        void ICoopSystem.EndSession()
        {
            Incoming.Clear();
            AppliedTo.Clear();
        }

        void ICoopSystem.ForgetWorld(bool loaded, bool keepHaulBindings)
        {
            if (!loaded) AppliedTo.Clear();
        }
    }
}
