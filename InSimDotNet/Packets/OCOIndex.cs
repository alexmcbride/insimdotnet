namespace InSimDotNet.Packets {
    /// <summary>
    /// Represents the IS_OCO index.
    /// </summary>
    public enum OCOIndex {
        /// <summary>
        /// Set all lights including main start lights and AutoX lights.
        /// </summary>
        OCO_INDEX_MAIN = 240,

        /// <summary>
        /// Set just the AutoX start lights of type 1.
        /// </summary>
        AXO_START_LIGHTS1 = 149,

        /// <summary>
        /// Set just the AutoX start lights of type 2.
        /// </summary>
        AXO_START_LIGHTS2 = 150,

        /// <summary>
        /// Set just the AutoX start lights of type 3.
        /// </summary>
        AXO_START_LIGHTS3 = 151,
    }
}
