using Drova_Modding_API.Systems.Networking;

namespace DrovaCoopMod.Messages
{
    /// <summary>
    /// What a mod raised on an enemy it spawned on the host. Its health is not in here, that travels as
    /// <see cref="EnemyHealthMessage"/>.
    /// </summary>
    public struct EnemyBuffMessage : INetMessage
    {
        private const float MaxFactor = 1000f;

        /// <summary>Which creature.</summary>
        public EnemyNetId NetId;

        /// <summary>Factor on its damage.</summary>
        public float DamageFactor;

        /// <summary>Damage added to each hit.</summary>
        public int DamagePoints;

        /// <summary>Factor on its armour.</summary>
        public float ArmourFactor;

        /// <summary>Armour added.</summary>
        public int ArmourPoints;

        /// <summary>Factor on its magic resistance.</summary>
        public float MagicResistanceFactor;

        /// <summary>Magic resistance added.</summary>
        public int MagicResistancePoints;

        /// <summary>Factor on what the kill pays.</summary>
        public float ExperienceFactor;

        /// <summary>Experience added to the kill.</summary>
        public int ExperiencePoints;

        /// <summary>Factor on its movement speed.</summary>
        public float MoveSpeedFactor;

        /// <summary>Factor on the speed of its attacks.</summary>
        public float AttackSpeedFactor;

        /// <inheritdoc/>
        public readonly void Write(INetWriter writer)
        {
            writer.Put(NetId.Value);
            writer.Put(DamageFactor);
            writer.Put(DamagePoints);
            writer.Put(ArmourFactor);
            writer.Put(ArmourPoints);
            writer.Put(MagicResistanceFactor);
            writer.Put(MagicResistancePoints);
            writer.Put(ExperienceFactor);
            writer.Put(ExperiencePoints);
            writer.Put(MoveSpeedFactor);
            writer.Put(AttackSpeedFactor);
        }

        /// <inheritdoc/>
        public void Read(INetReader reader)
        {
            NetId = new EnemyNetId(reader.GetUShort());
            DamageFactor = reader.GetFloat();
            DamagePoints = reader.GetInt();
            ArmourFactor = reader.GetFloat();
            ArmourPoints = reader.GetInt();
            MagicResistanceFactor = reader.GetFloat();
            MagicResistancePoints = reader.GetInt();
            ExperienceFactor = reader.GetFloat();
            ExperiencePoints = reader.GetInt();
            MoveSpeedFactor = reader.GetFloat();
            AttackSpeedFactor = reader.GetFloat();
        }

        /// <summary>Whether every factor is a sane one. A buff cannot be taken off again.</summary>
        public readonly bool IsPlausible()
        {
            return IsFactor(DamageFactor) && IsFactor(ArmourFactor) && IsFactor(MagicResistanceFactor)
                && IsFactor(ExperienceFactor) && IsFactor(MoveSpeedFactor) && IsFactor(AttackSpeedFactor);
        }

        private static bool IsFactor(float value) => value > 0f && value <= MaxFactor;
    }
}
