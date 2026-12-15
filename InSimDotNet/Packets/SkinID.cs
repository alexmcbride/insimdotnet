using System;
using System.Linq;

namespace InSimDotNet.Packets
{
    /// <summary>
    /// Class for the <see cref="IS_MAL"/> Info collection.
    /// </summary>
    public class SkinID
    {
        /// <summary>
        /// Gets or sets the skin ID as a 6 character hex string (e.g. "3118BF"), as shown on the LFS mods page.
        /// </summary>
        public string StringForm { get; set; }

        /// <summary>
        /// Gets or sets the skin ID as a number, as sent in the <see cref="IS_MAL"/> packet.
        /// </summary>
        public uint CompressedForm { get; set; }

        /// <summary>
        /// Creates a new <see cref="SkinID"/> by reading it from a packet.
        /// </summary>
        /// <param name="reader">The packet reader positioned at the skin ID.</param>
        public SkinID(PacketReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            
            CompressedForm = reader.ReadUInt32();
            StringForm = ((byte)(CompressedForm >> 16)).ToString("X2")
                       + ((byte)(CompressedForm >> 8)).ToString("X2")
                       + ((byte)(CompressedForm)).ToString("X2");
        }

        /// <summary>
        /// Creates a new <see cref="SkinID"/> from its hex string form.
        /// </summary>
        /// <param name="stringForm">The skin ID as a hex string (e.g. "3118BF").</param>
        public SkinID(string stringForm)
        {
            CompressedForm = Convert.ToUInt32(stringForm, 16); 
            StringForm = stringForm.ToUpper();
        }

        /// <summary>
        /// Creates a new <see cref="SkinID"/> from its numeric form.
        /// </summary>
        /// <param name="compressed">The skin ID as a number.</param>
        public SkinID(uint compressed)
        {
            CompressedForm = compressed;
            StringForm = ((byte)(CompressedForm >> 24)).ToString("X2")
                       + ((byte)(CompressedForm >> 16)).ToString("X2")
                       + ((byte)(CompressedForm >> 8)).ToString("X2");
        }
    }
}