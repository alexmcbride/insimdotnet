namespace InSimDotNet.Helpers {
    /// <summary>
    /// Identifies a specific field in an LFS car setup.
    /// Used in <see cref="SetupDifference"/> so callers can selectively ignore differences.
    /// </summary>
    public enum SetupField {
        // Restrictions
        /// <summary>Extra weight (restriction).</summary>
        ExtraWeight,
        /// <summary>Intake restriction (restriction).</summary>
        IntakeRestriction,
        /// <summary>Extra weight distribution.</summary>
        ExtraWeightDistribution,

        // Aerodynamics
        /// <summary>Rear wing angle.</summary>
        RearWing,
        /// <summary>Front wing angle.</summary>
        FrontWing,

        // Brakes
        /// <summary>Brake power.</summary>
        BrakePower,
        /// <summary>Brake balance (front/rear distribution).</summary>
        BrakeDistribution,
        /// <summary>Engine brake reduction.</summary>
        EngineBrakeReduction,
        /// <summary>Handbrake strength.</summary>
        Handbrake,

        // Steering
        /// <summary>Maximum steering lock.</summary>
        MaxSteeringAngle,
        /// <summary>Parallel steering.</summary>
        SteeringParallel,
        /// <summary>Front toe.</summary>
        FrontToe,
        /// <summary>Rear toe.</summary>
        RearToe,
        /// <summary>Caster.</summary>
        Caster,

        // Gearbox
        /// <summary>Final drive ratio.</summary>
        FinalDriveRatio,
        /// <summary>1st gear ratio.</summary>
        Gear1,
        /// <summary>2nd gear ratio.</summary>
        Gear2,
        /// <summary>3rd gear ratio.</summary>
        Gear3,
        /// <summary>4th gear ratio.</summary>
        Gear4,
        /// <summary>5th gear ratio.</summary>
        Gear5,
        /// <summary>6th gear ratio.</summary>
        Gear6,
        /// <summary>7th gear ratio.</summary>
        Gear7,

        // Front Differential
        /// <summary>Front differential type.</summary>
        FrontDifferentialType,
        /// <summary>Front differential preload.</summary>
        FrontDifferentialPreload,
        /// <summary>Front differential power lock.</summary>
        FrontDifferentialPowerLock,
        /// <summary>Front differential coast lock.</summary>
        FrontDifferentialCoastLock,
        /// <summary>Front differential viscosity.</summary>
        FrontDifferentialViscosity,

        // Rear Differential
        /// <summary>Rear differential type.</summary>
        RearDifferentialType,
        /// <summary>Rear differential preload.</summary>
        RearDifferentialPreload,
        /// <summary>Rear differential power lock.</summary>
        RearDifferentialPowerLock,
        /// <summary>Rear differential coast lock.</summary>
        RearDifferentialCoastLock,
        /// <summary>Rear differential viscosity.</summary>
        RearDifferentialViscosity,

        // Center Differential
        /// <summary>Centre differential type.</summary>
        CenterDifferentialType,
        /// <summary>Centre differential viscosity.</summary>
        CenterDifferentialViscosity,
        /// <summary>Centre differential power split.</summary>
        CenterDifferentialPowerSplit,

        // Traction Control
        /// <summary>Traction control on/off.</summary>
        TractionControlActive,
        /// <summary>Traction control slip allowed.</summary>
        TractionControlSlipAllowed,
        /// <summary>Traction control minimum speed.</summary>
        TractionControlMinSpeed,

        // Anti-lock Brakes
        /// <summary>ABS on/off.</summary>
        AntiLockBrakesActive,

        // Front Suspension
        /// <summary>Front ride height.</summary>
        FrontSuspensionHeight,
        /// <summary>Front spring stiffness.</summary>
        FrontSuspensionStiffness,
        /// <summary>Front bump damping.</summary>
        FrontSuspensionBumpDamper,
        /// <summary>Front rebound damping.</summary>
        FrontSuspensionReboundDamper,
        /// <summary>Front anti-roll bar.</summary>
        FrontSuspensionAntiRollBar,

        // Rear Suspension
        /// <summary>Rear ride height.</summary>
        RearSuspensionHeight,
        /// <summary>Rear spring stiffness.</summary>
        RearSuspensionStiffness,
        /// <summary>Rear bump damping.</summary>
        RearSuspensionBumpDamper,
        /// <summary>Rear rebound damping.</summary>
        RearSuspensionReboundDamper,
        /// <summary>Rear anti-roll bar.</summary>
        RearSuspensionAntiRollBar,

        // Wheels
        /// <summary>Wheel manufacturer.</summary>
        WheelManufacturer,
        /// <summary>Front tyre compound.</summary>
        FrontTyreCompound,
        /// <summary>Rear tyre compound.</summary>
        RearTyreCompound,
        /// <summary>Front tyre size.</summary>
        FrontTyreSize,
        /// <summary>Rear tyre size.</summary>
        RearTyreSize,

        // Tyre Pressures
        /// <summary>Front left tyre pressure.</summary>
        FrontLeftTyrePressure,
        /// <summary>Front right tyre pressure.</summary>
        FrontRightTyrePressure,
        /// <summary>Rear left tyre pressure.</summary>
        RearLeftTyrePressure,
        /// <summary>Rear right tyre pressure.</summary>
        RearRightTyrePressure,

        // Camber
        /// <summary>Front left camber.</summary>
        FrontLeftCamber,
        /// <summary>Front right camber.</summary>
        FrontRightCamber,
        /// <summary>Rear left camber.</summary>
        RearLeftCamber,
        /// <summary>Rear right camber.</summary>
        RearRightCamber,

        // Passengers
        /// <summary>Passenger setting.</summary>
        Passenger,

        // Car Configuration
        /// <summary>Car configuration (e.g. roof open/closed).</summary>
        CarConfig,
    }
}
