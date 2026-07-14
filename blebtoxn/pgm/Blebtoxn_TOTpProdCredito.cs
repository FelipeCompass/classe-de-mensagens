using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela TP_PROD_CREDITO da base de dados BLE.</summary>
    public class TOTpProdCredito : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo CLASSIFIC_RISCO da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Chave = true, Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfil { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_LG da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo DESCR_TIPO_PROD_CR da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("descr_tipo_prod_cr")]
        [CampoTabela("DESCR_TIPO_PROD_CR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrTipoProdCr { get; set; }
        
        /// <summary>Campo IND_PESSOA_FISCAL da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("ind_pessoa_fiscal")]
        [CampoTabela("IND_PESSOA_FISCAL", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPessoaFiscal { get; set; }
        
        /// <summary>Campo ORDEM_PRIORIDADE da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("ordem_prioridade")]
        [CampoTabela("ORDEM_PRIORIDADE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> OrdemPrioridade { get; set; }
        
        /// <summary>Campo PERC_MAX_LG da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("perc_max_lg")]
        [CampoTabela("PERC_MAX_LG", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercMaxLg { get; set; }
        
        /// <summary>Campo PERC_MIN_LG da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("perc_min_lg")]
        [CampoTabela("PERC_MIN_LG", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercMinLg { get; set; }
        
        /// <summary>Campo PERC_PADRAO_LG da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("perc_padrao_lg")]
        [CampoTabela("PERC_PADRAO_LG", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercPadraoLg { get; set; }
        
        /// <summary>Campo PERC_RESERVA_PJ da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("perc_reserva_pj")]
        [CampoTabela("PERC_RESERVA_PJ", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercReservaPj { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela TP_PROD_CREDITO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        #endregion
        
        #endregion

        #region Métodos
        /// <summary>Popula os atributos da classe a partir de uma linha de dados.</summary>
        /// <param name="linha">Linha de dados retornada pelo acesso à base de dados.</param>
        public override void PopularRetorno(Linha linha)
        {
            //Percorre os campos que foram retornados pela consulta e converte seus valores para tipos do .NET
            foreach (Campo campo in linha.Campos)
            {
                switch (campo.Nome)
                {   
                    #region Chaves Primárias
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "TIPO_PROD_CRED":
                        TipoProdCred = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_LG":
                        CodLg = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "DESCR_TIPO_PROD_CR":
                        DescrTipoProdCr = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_PESSOA_FISCAL":
                        IndPessoaFiscal = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ORDEM_PRIORIDADE":
                        OrdemPrioridade = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "PERC_MAX_LG":
                        PercMaxLg = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_MIN_LG":
                        PercMinLg = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_PADRAO_LG":
                        PercPadraoLg = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_RESERVA_PJ":
                        PercReservaPj = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    #endregion

                    default:
                        //TODO: Tratar situação em que a coluna da tabela não tiver sido mapeada para uma propriedade do TO
                        break;
                }
            }
        }
        #endregion
    }
}