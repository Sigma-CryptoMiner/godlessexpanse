namespace godlessexpanse.Content.Bosses.DreamAnomaly
{
    // PLACEHOLDERS. None of these numbers are final design decisions.
    // Loosely based on the Sentinels (Signus / Ceaseless Void / Storm Weaver).
    public static class DreamAnomalyStats
    {
        public const float ArtScale = 0.5f;         // All sprites are stored at 2x size

        public const int LifeMax = 300000;          // Normal mode; scales up in Expert/Master
        public const int ContactDamage = 160;       // Only applies while dashing
        public const int Defense = 60;
        public const int DiamondDamage = 70;        // Vanilla doubles this in Normal, x4 in Expert

        // Dash
        public const int DashCount = 3;
        public const int DashSetupTime = 40;
        public const int DashWarningTime = 22;
        public const int DashTime = 34;
        public const float DashSpeed = 42f;

        // Diamond wall
        public const int WallCount = 3;
        public const int WallInterval = 65;
        public const float WallSpacing = 85f;
        public const int WallColumnsEachSide = 13;
        public const float WallFallSpeed = 13f;

        // Closing ring
        public const int RingDiamonds = 20;
        public const int RingGap = 3;
        public const float RingRadius = 540f;
        public const float RingSpeed = 11f;

        // Desperation (times are in ticks, 60 = 1 second)
        public const float DesperationTrigger = 0.05f;
        public const float DesperationHeal = 0.10f;
        public const float BlackoutHealth = 0.02f;   // Screen is fully covered here
        public const int HealTime = 90;
        public const int DesperationTime = 2400;     // 40 seconds
        public const int BladeCycle = 300;
        public const int BladeWarning = 60;
        public const int BladeActive = 150;
        public const int OrbitInterval = 110;
        public const int OrbitDiamonds = 12;
        public const float OrbitRadius = 900f;
        public const int ExtraAttackInterval = 160;
        public const float RingLaserRadius = 1100f;

        // Screen distortion
        public const int DistortionStepTicks = 6;   // Higher = less flickery
        public const float DistortionWidth = 0.13f; // Fraction of screen width, per side
        public const float DistortionLowHealthScale = 1.8f; // Width multiplier as health nears 0
    }
}
