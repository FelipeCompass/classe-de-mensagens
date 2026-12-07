/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Parametro simples para geracao do Termo Unico.</summary>
    [Serializable()]
    public class TODocumentoTermoUnicoRetornoParametro : TOTabela
    {
        /// <summary>Tag do parametro, com o prefixo do sistema de origem.</summary>
        [XmlAttribute("tag")]
        public CampoObrigatorio<String> Tag { get; set; }

        /// <summary>Valor do parametro.</summary>
        [XmlAttribute("valor")]
        public CampoObrigatorio<String> Valor { get; set; }

        /// <summary>Parametro no formato TAG=VALOR.</summary>
        [XmlIgnore]
        public CampoObrigatorio<String> ParametroFormatado
        {
            get
            {
                return String.Concat(this.Tag, "=", this.Valor);
            }
        }
    }
}
