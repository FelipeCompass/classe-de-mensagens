using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{
    /// <summary>Mensagem massificada. Contrato alinhado aos campos e parametros enviados pelo gerador.</summary>
    public class TOMensagemMassif : TOTabela
    {
        /// <summary>Campo COD_MSG_MASSIF.</summary>
        [XmlAttribute("cod_msg_massif")]
        [CampoTabela("COD_MSG_MASSIF", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodMsgMassif { get; set; }

        /// <summary>Campo DESCR_MENSAGEM.</summary>
        [XmlAttribute("descr_mensagem")]
        [CampoTabela("DESCR_MENSAGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 100, Precisao = 100)]
        public CampoObrigatorio<string> DescrMensagem { get; set; }

        /// <summary>Campo COD_BVK_MSG.</summary>
        [XmlAttribute("cod_bvk_msg")]
        [CampoTabela("COD_BVK_MSG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodBvkMsg { get; set; }

        /// <summary>Campo COD_BVK_SMS.</summary>
        [XmlAttribute("cod_bvk_sms")]
        [CampoTabela("COD_BVK_SMS", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodBvkSms { get; set; }

        /// <summary>Campo COMPLEMENTO.</summary>
        [XmlAttribute("complemento")]
        [CampoTabela("COMPLEMENTO", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> Complemento { get; set; }

        /// <summary>Campo IND_PRINCIPAL.</summary>
        [XmlAttribute("ind_principal")]
        [CampoTabela("IND_PRINCIPAL", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPrincipal { get; set; }

        /// <summary>Campo COD_OPERADOR.</summary>
        [XmlAttribute("cod_operador")]
        [CampoTabela("COD_OPERADOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodOperador { get; set; }

        /// <summary>Campo ULT_ATUALIZACAO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, Escala = 6, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }

        /// <summary>Preenche o TO com o retorno da consulta.</summary>
        public override void PopularRetorno(Linha linha)
        {
            foreach (Campo campo in linha.Campos)
            {
                switch (campo.Nome)
                {
                    case "COD_MSG_MASSIF": CodMsgMassif = Convert.ToInt16(campo.Conteudo); break;
                    case "DESCR_MENSAGEM": DescrMensagem = Convert.ToString(campo.Conteudo).TrimEnd(); break;
                    case "COD_BVK_MSG": CodBvkMsg = Convert.ToInt16(campo.Conteudo); break;
                    case "COD_BVK_SMS": CodBvkSms = Convert.ToInt16(campo.Conteudo); break;
                    case "COMPLEMENTO": Complemento = this.LerCampoOpcional<string>(campo); break;
                    case "IND_PRINCIPAL": IndPrincipal = Convert.ToString(campo.Conteudo).Trim(); break;
                    case "COD_OPERADOR": CodOperador = Convert.ToString(campo.Conteudo).TrimEnd(); break;
                    case "ULT_ATUALIZACAO": UltAtualizacao = Convert.ToDateTime(campo.Conteudo); break;
                }
            }
        }
    }
}
