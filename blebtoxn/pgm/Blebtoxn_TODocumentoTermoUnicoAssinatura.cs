/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Dados recebidos na confirmacao de assinatura do Termo Unico.</summary>
    [Serializable()]
    public class TODocumentoTermoUnicoAssinatura : TODocumentoTermoUnico
    {
        /// <summary>Hash do documento assinado.</summary>
        [XmlAttribute("hash")]
        public CampoOpcional<String> Hash { get; set; }

        /// <summary>Identificador (UID) do documento no BJT/ECM. Pode ser numerico ou alfanumerico (ate 36 caracteres).</summary>
        [XmlAttribute("uid_bjt")]
        public CampoOpcional<String> UidBjt { get; set; }

        /// <summary>Data e hora da assinatura.</summary>
        [XmlAttribute("dthr_assinatura")]
        public CampoOpcional<DateTime> DthrAssinatura { get; set; }

        /// <summary>Codigo do tipo de assinatura recebido do BCG.</summary>
        [XmlAttribute("tipo_assinatura")]
        public CampoOpcional<String> TipoAssinatura { get; set; }
    }
}
