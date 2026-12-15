namespace InSimDotNet.Helpers {
    /// <summary>
    /// Front or rear differential type in a car setup.
    /// </summary>
    public enum DiffType {
        /// <summary>Open differential.</summary>
        Open = 0,

        /// <summary>Locked differential.</summary>
        Locked = 1,

        /// <summary>Viscous differential.</summary>
        Viscous = 2,

        /// <summary>Clutch pack (limited slip) differential.</summary>
        ClutchPack = 3
    }

    /// <summary>
    /// Centre differential type in a car setup (four wheel drive cars).
    /// </summary>
    public enum CenterDiffType {
        /// <summary>Open differential.</summary>
        Open = 0,

        /// <summary>Viscous differential.</summary>
        Viscous = 1
    }

    /// <summary>
    /// Tyre compound in a car setup.
    /// </summary>
    public enum TyreCompound {
        /// <summary>Racing slick R1 (softest).</summary>
        R1 = 0,

        /// <summary>Racing slick R2.</summary>
        R2 = 1,

        /// <summary>Racing slick R3.</summary>
        R3 = 2,

        /// <summary>Racing slick R4 (hardest).</summary>
        R4 = 3,

        /// <summary>Road super.</summary>
        RoadSuper = 4,

        /// <summary>Road normal.</summary>
        RoadNormal = 5,

        /// <summary>Hybrid.</summary>
        Hybrid = 6,

        /// <summary>Knobbly.</summary>
        Knobbly = 7
    }

    /// <summary>
    /// Wheel manufacturer in a car setup.
    /// </summary>
    public enum WheelManufacturer {
        /// <summary>Cromo plain.</summary>
        CromoPlain = 0,

        /// <summary>Cromo.</summary>
        Cromo = 1,

        /// <summary>Torro.</summary>
        Torro = 2,

        /// <summary>Michelin.</summary>
        Michelin = 3,

        /// <summary>Evostar.</summary>
        Evostar = 4,

        /// <summary>Bridgestone.</summary>
        Bridgestone = 5,

        /// <summary>Avon.</summary>
        Avon = 6
    }

    /// <summary>
    /// Extension methods to get human-readable names of the car setup enums.
    /// </summary>
    public static class SetupEnumExtensions {
        /// <summary>
        /// Gets the human-readable name of a differential type.
        /// </summary>
        /// <param name="value">The differential type.</param>
        /// <returns>The display name, or "Unknown (n)" for unknown values.</returns>
        public static string ToDisplayName(this DiffType value) {
            switch (value) {
                case DiffType.Open:       return "Open";
                case DiffType.Locked:     return "Locked";
                case DiffType.Viscous:    return "Viscous";
                case DiffType.ClutchPack: return "Clutch Pack";
                default: return "Unknown (" + (int)value + ")";
            }
        }

        /// <summary>
        /// Gets the human-readable name of a centre differential type.
        /// </summary>
        /// <param name="value">The centre differential type.</param>
        /// <returns>The display name, or "Unknown (n)" for unknown values.</returns>
        public static string ToDisplayName(this CenterDiffType value) {
            switch (value) {
                case CenterDiffType.Open:    return "Open";
                case CenterDiffType.Viscous: return "Viscous";
                default: return "Unknown (" + (int)value + ")";
            }
        }

        /// <summary>
        /// Gets the human-readable name of a tyre compound.
        /// </summary>
        /// <param name="value">The tyre compound.</param>
        /// <returns>The display name, or "Unknown (n)" for unknown values.</returns>
        public static string ToDisplayName(this TyreCompound value) {
            switch (value) {
                case TyreCompound.R1:         return "R1";
                case TyreCompound.R2:         return "R2";
                case TyreCompound.R3:         return "R3";
                case TyreCompound.R4:         return "R4";
                case TyreCompound.RoadSuper:  return "Road Super";
                case TyreCompound.RoadNormal: return "Road Normal";
                case TyreCompound.Hybrid:     return "Hybrid";
                case TyreCompound.Knobbly:    return "Knobbly";
                default: return "Unknown (" + (int)value + ")";
            }
        }

        /// <summary>
        /// Gets the human-readable name of a wheel manufacturer.
        /// </summary>
        /// <param name="value">The wheel manufacturer.</param>
        /// <returns>The display name, or "Unknown (n)" for unknown values.</returns>
        public static string ToDisplayName(this WheelManufacturer value) {
            switch (value) {
                case WheelManufacturer.CromoPlain:  return "Cromo Plain";
                case WheelManufacturer.Cromo:       return "Cromo";
                case WheelManufacturer.Torro:       return "Torro";
                case WheelManufacturer.Michelin:    return "Michelin";
                case WheelManufacturer.Evostar:     return "Evostar";
                case WheelManufacturer.Bridgestone: return "Bridgestone";
                case WheelManufacturer.Avon:        return "Avon";
                default: return "Unknown (" + (int)value + ")";
            }
        }
    }
}
