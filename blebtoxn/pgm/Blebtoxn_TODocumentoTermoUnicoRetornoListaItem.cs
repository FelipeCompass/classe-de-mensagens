/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Item de uma lista de dados do Termo Unico.</summary>
    [Serializable()]
    public class TODocumentoTermoUnicoRetornoListaItem : TOTabela
    {
        /// <summary>Nome do item da lista.</summary>
        [XmlAttribute("item")]
        public CampoObrigatorio<String> Item { get; set; }

        /// <summary>Valor do item.</summary>
        [XmlAttribute("valor")]
        public CampoObrigatorio<String> Valor { get; set; }

        /// <summary>Item no formato ITEM=VALOR.</summary>
        [XmlIgnore]
        public CampoObrigatorio<String> ItemFormatado
        {
            get
            {
                return String.Concat(this.Item, "=", this.Valor);
            }
        }
    }
}
