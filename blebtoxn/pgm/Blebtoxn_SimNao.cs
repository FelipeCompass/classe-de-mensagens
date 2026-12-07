using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>
    /// Indicador simples de Sim/Nao serializado no padrao de uma letra.
    /// </summary>
    public enum SimNao
    {
        [XmlEnum("S")]
        Sim,

        [XmlEnum("N")]
        Nao
    }
}
