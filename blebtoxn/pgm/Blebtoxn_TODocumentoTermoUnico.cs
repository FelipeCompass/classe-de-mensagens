/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Identifica o processo do Termo Unico para o BLE.</summary>
    [Serializable()]
    public class TODocumentoTermoUnico : TOTabela
    {
        /// <summary>Identificador da execucao do processo.</summary>
        [XmlAttribute("id_proc_execucao")]
        public CampoObrigatorio<Int32> IdProcessoExecucao { get; set; }

        /// <summary>Identificador CSS recebido do BCG.</summary>
        [XmlAttribute("css_id")]
        public CampoObrigatorio<String> CssId { get; set; }

        /// <summary>Data e hora de inicio do processo.</summary>
        [XmlAttribute("dthr_inicio_processo")]
        public CampoObrigatorio<DateTime> DthrInicioProcesso { get; set; }

        /// <summary>Data e hora de geracao do documento.</summary>
        [XmlAttribute("dthr_geracao")]
        public CampoObrigatorio<DateTime> DthrGeracao { get; set; }

        /// <summary>Codigo da agencia.</summary>
        [XmlAttribute("cod_agencia")]
        public CampoObrigatorio<Int16> CodAgencia { get; set; }

        /// <summary>Codigo da especie da conta.</summary>
        [XmlAttribute("cod_especie")]
        public CampoObrigatorio<Int16> CodEspecie { get; set; }

        /// <summary>Codigo da conta.</summary>
        [XmlAttribute("cod_conta")]
        public CampoObrigatorio<Int32> CodConta { get; set; }

        /// <summary>Codigo de tipo de pessoa recebido do BCG.</summary>
        [XmlAttribute("tipo_pessoa")]
        public CampoObrigatorio<String> TipoPessoa { get; set; }

        /// <summary>Codigo do cliente.</summary>
        [XmlAttribute("cod_cliente")]
        public CampoObrigatorio<String> CodCliente { get; set; }
    }
}
