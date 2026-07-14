using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_PF_TIPO_PROD da base de dados BLE.</summary>
    public class TOHistPfTipoProd : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CLASSIFIC_RISCO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_LG da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo LG_CONTRATADO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_contratado")]
        [CampoTabela("LG_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgContratado { get; set; }
        
        /// <summary>Campo LG_DEFERIDO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_deferido")]
        [CampoTabela("LG_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgDeferido { get; set; }
        
        /// <summary>Campo LG_MIN_SUGERIDO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_min_sugerido")]
        [CampoTabela("LG_MIN_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgMinSugerido { get; set; }
        
        /// <summary>Campo LG_SOLICITADO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_solicitado")]
        [CampoTabela("LG_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSolicitado { get; set; }
        
        /// <summary>Campo LG_SUGERIDO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_sugerido")]
        [CampoTabela("LG_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSugerido { get; set; }
        
        /// <summary>Campo PERC_UTILIZ_DIV da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("perc_utiliz_div")]
        [CampoTabela("PERC_UTILIZ_DIV", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercUtilizDiv { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo LG_CONTR_ORIGINAL da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_contr_original")]
        [CampoTabela("LG_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgContrOriginal { get; set; }
        
        /// <summary>Campo LG_MAX_SUGERIDO da tabela HIST_PF_TIPO_PROD.</summary>
        [XmlAttribute("lg_max_sugerido")]
        [CampoTabela("LG_MAX_SUGERIDO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgMaxSugerido { get; set; }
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
                    case "DTHR_SOLICITACAO":
                        DthrSolicitacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE":
                        Num2Cliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE":
                        NumCliente = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROD_CRED":
                        TipoProdCred = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_LG":
                        CodLg = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "LG_CONTRATADO":
                        LgContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_DEFERIDO":
                        LgDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_MIN_SUGERIDO":
                        LgMinSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_SOLICITADO":
                        LgSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_SUGERIDO":
                        LgSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_UTILIZ_DIV":
                        PercUtilizDiv = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "LG_CONTR_ORIGINAL":
                        LgContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_MAX_SUGERIDO":
                        LgMaxSugerido = LerCampoOpcional<decimal>(campo);
                        break;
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