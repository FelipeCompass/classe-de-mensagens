/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Lista de dados para geracao do Termo Unico.</summary>
    [Serializable()]
    public class TODocumentoTermoUnicoRetornoLista : TOTabela
    {
        /// <summary>Identificador do modelo da lista.</summary>
        [XmlAttribute("modelo_lista")]
        public CampoObrigatorio<String> ModeloLista { get; set; }

        /// <summary>Itens da lista de dados.</summary>
        [XmlAttribute("lista")]
        public CampoOpcional<List<TODocumentoTermoUnicoRetornoListaItem>> Lista { get; set; } =
            new CampoOpcional<List<TODocumentoTermoUnicoRetornoListaItem>>(new List<TODocumentoTermoUnicoRetornoListaItem>());
    }
}
