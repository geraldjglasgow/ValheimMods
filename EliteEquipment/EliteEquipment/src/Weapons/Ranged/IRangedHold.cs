namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>What a player holds of ours that has to be moved after each pose (<see cref="RangedHolds"/>).</summary>
    public interface IRangedHold
    {
        /// <summary>It is still in the hand.</summary>
        bool Still();

        /// <summary>Every frame, after the animator.</summary>
        void Step();

        /// <summary>Every physics step, before the animator.</summary>
        void Pace(float dt);

        /// <summary>Put away.</summary>
        void End();
    }
}
