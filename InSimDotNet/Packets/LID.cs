namespace InSimDotNet.Packets {
    /// <summary>
    /// Represents LFS code page identifiers (see <see cref="IS_MSO.CodePage"/>).
    /// </summary>
    public enum LID : byte {
        /// <summary>
        /// ^L - Latin 1 (CP1252).
        /// </summary>
        LID_LATIN,

        /// <summary>
        /// ^E - Central Europe (CP1250).
        /// </summary>
        LID_EUROPEAN,

        /// <summary>
        /// ^T - Turkish (CP1254).
        /// </summary>
        LID_TURKISH,

        /// <summary>
        /// ^B - Baltic (CP1257).
        /// </summary>
        LID_BALTIC,

        /// <summary>
        /// ^J - Japanese (CP932).
        /// </summary>
        LID_JAPANESE,

        /// <summary>
        /// ^C - Cyrillic (CP1251).
        /// </summary>
        LID_CYRILLIC,

        /// <summary>
        /// ^G - Greek (CP1253).
        /// </summary>
        LID_GREEK,

        /// <summary>
        /// ^H - Traditional Chinese (CP950).
        /// </summary>
        LID_TRADITIONAL_CHINESE,

        /// <summary>
        /// ^S - Simplified Chinese (CP936).
        /// </summary>
        LID_SIMPLIFIED_CHINESE,

        /// <summary>
        /// ^K - Korean (CP949).
        /// </summary>
        LID_KOREAN,

        /// <summary>
        /// The number of code pages (not a valid code page).
        /// </summary>
        LID_NUM_CP,
    }
}
