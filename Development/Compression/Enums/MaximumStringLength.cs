using System.Xml.Serialization;

namespace Gurux.DLMS.Compression.Enums
{
    /// <summary>
    /// Specifies the supported maximum dictionary string lengths for V.44 compression.
    /// </summary>
    /// <remarks>The V.44 compression settings support maximum string lengths of 46, 78, 142,
    /// and 255 bytes. It can be used to standardize string length constraints across an application.</remarks>
    public enum MaximumStringLength : byte
    {
        /// <summary>
        /// The maximum string length is 46 bytes.
        /// </summary>
        [XmlEnum("46")]
        Value46 = 46,
        /// <summary>
        /// The maximum string length is 78 bytes.
        /// </summary>
        [XmlEnum("78")]
        Value78 = 78,
        /// <summary>
        /// The maximum string length is 142 bytes.
        /// </summary>
        [XmlEnum("142")]
        Value142 = 142,
        /// <summary>
        /// The maximum string length is 255 bytes.
        /// </summary>
        [XmlEnum("255")]
        Value255 = 255
    }
}
