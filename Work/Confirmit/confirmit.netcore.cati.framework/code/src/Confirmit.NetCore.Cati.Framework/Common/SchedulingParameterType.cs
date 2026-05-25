using System.Xml.Serialization;

namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// Type of parameters used in scheduling scripts.
    /// </summary>
    public enum SchedulingParameterType
    {
        [XmlEnum("Integer")]
        Integer,
        [XmlEnum("ShiftType")]
        ShiftType,
        [XmlEnum("Shift")]
        Shift,
        [XmlEnum("Resource")]
        Resource,
        [XmlEnum("ExtendedStatus")]
        ExtendedStatus
    }
}