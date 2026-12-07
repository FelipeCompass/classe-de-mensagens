/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Parametros devolvidos ao BCG para geracao do Termo Unico.</summary>
    [Serializable()]
    public class TODocumentoTermoUnicoRetorno : TODocumentoTermoUnico
    {
        /// <summary>Sigla do sistema de origem.</summary>
        [XmlAttribute("sistema_origem")]
        public CampoObrigatorio<String> SistemaOrigem { get; set; }

        /// <summary>Identificador do modelo do documento.</summary>
        [XmlAttribute("modelo_documento")]
        public CampoObrigatorio<String> ModeloDocumento { get; set; }

        /// <summary>Descricao do documento.</summary>
        [XmlAttribute("descr_documento")]
        public CampoObrigatorio<String> DescrDocumento { get; set; }

        /// <summary>Parametros simples do documento.</summary>
        [XmlAttribute("lista_parametros_documento")]
        public CampoOpcional<List<TODocumentoTermoUnicoRetornoParametro>> ListaParametrosDocumento { get; set; } =
            new CampoOpcional<List<TODocumentoTermoUnicoRetornoParametro>>(new List<TODocumentoTermoUnicoRetornoParametro>());

        /// <summary>Listas de dados do documento.</summary>
        [XmlAttribute("listas_documento")]
        public CampoOpcional<List<TODocumentoTermoUnicoRetornoLista>> ListasDocumento { get; set; } =
            new CampoOpcional<List<TODocumentoTermoUnicoRetornoLista>>(new List<TODocumentoTermoUnicoRetornoLista>());

        /// <summary>Parametros concatenados no formato TAG=VALOR;.</summary>
        [XmlIgnore]
        public CampoOpcional<String> ListaParametrosDocumentoFormatados
        {
            get
            {
                StringBuilder parametrosFormatados = new StringBuilder();
                List<TODocumentoTermoUnicoRetornoParametro> parametros =
                    this.ListaParametrosDocumento.LerConteudoOuPadrao();
                if (parametros != null)
                {
                    foreach (TODocumentoTermoUnicoRetornoParametro parametro in parametros)
                    {
                        parametrosFormatados.Append(parametro.ParametroFormatado).Append(';');
                    }
                }

                return parametrosFormatados.ToString();
            }
        }
    }
}
