using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_PF_PRODUTO da base de dados BLE.</summary>
    public class TOHistPfProduto : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_LG da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo IND_STATUS_BYA da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("ind_status_bya")]
        [CampoTabela("IND_STATUS_BYA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndStatusBya { get; set; }
        
        /// <summary>Campo LG_CONTRATADO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_contratado")]
        [CampoTabela("LG_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgContratado { get; set; }
        
        /// <summary>Campo LG_DEFERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_deferido")]
        [CampoTabela("LG_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgDeferido { get; set; }
        
        /// <summary>Campo LG_MAX_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_max_sugerido")]
        [CampoTabela("LG_MAX_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgMaxSugerido { get; set; }
        
        /// <summary>Campo LG_MIN_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_min_sugerido")]
        [CampoTabela("LG_MIN_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgMinSugerido { get; set; }
        
        /// <summary>Campo LG_SOLICITADO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_solicitado")]
        [CampoTabela("LG_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSolicitado { get; set; }
        
        /// <summary>Campo LG_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_sugerido")]
        [CampoTabela("LG_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSugerido { get; set; }
        
        /// <summary>Campo PERC_UTILIZ_DISTR da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("perc_utiliz_distr")]
        [CampoTabela("PERC_UTILIZ_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercUtilizDistr { get; set; }
        
        /// <summary>Campo SIT_PRODUTO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("sit_produto")]
        [CampoTabela("SIT_PRODUTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitProduto { get; set; }
        
        /// <summary>Campo VLR_CONTRATADO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_contratado")]
        [CampoTabela("VLR_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrContratado { get; set; }
        
        /// <summary>Campo VLR_DEFERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_deferido")]
        [CampoTabela("VLR_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrDeferido { get; set; }
        
        /// <summary>Campo VLR_MAX_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_max_sugerido")]
        [CampoTabela("VLR_MAX_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrMaxSugerido { get; set; }
        
        /// <summary>Campo VLR_MIN_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_min_sugerido")]
        [CampoTabela("VLR_MIN_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrMinSugerido { get; set; }
        
        /// <summary>Campo VLR_SOLICITADO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_solicitado")]
        [CampoTabela("VLR_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrSolicitado { get; set; }
        
        /// <summary>Campo VLR_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_sugerido")]
        [CampoTabela("VLR_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrSugerido { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_ENCERRAMENTO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("cod_encerramento")]
        [CampoTabela("COD_ENCERRAMENTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodEncerramento { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ENC da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("cod_operador_enc")]
        [CampoTabela("COD_OPERADOR_ENC", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorEnc { get; set; }
        
        /// <summary>Campo COD_PLANO_TARIFA da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("cod_plano_tarifa")]
        [CampoTabela("COD_PLANO_TARIFA", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CodPlanoTarifa { get; set; }
        
        /// <summary>Campo DIA_VCTO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("dia_vcto")]
        [CampoTabela("DIA_VCTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> DiaVcto { get; set; }
        
        /// <summary>Campo DT_ENCERRAMENTO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("dt_encerramento")]
        [CampoTabela("DT_ENCERRAMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtEncerramento { get; set; }
        
        /// <summary>Campo ECT_PRODUTO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("ect_produto")]
        [CampoTabela("ECT_PRODUTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EctProduto { get; set; }
        
        /// <summary>Campo ID_OPERACAO_BJU da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("id_operacao_bju")]
        [CampoTabela("ID_OPERACAO_BJU", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> IdOperacaoBju { get; set; }
        
        /// <summary>Campo LG_CONTR_ORIGINAL da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("lg_contr_original")]
        [CampoTabela("LG_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgContrOriginal { get; set; }
        
        /// <summary>Campo PERC_AMORT_SOLIC da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("perc_amort_solic")]
        [CampoTabela("PERC_AMORT_SOLIC", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercAmortSolic { get; set; }
        
        /// <summary>Campo PERC_AMORT_SUGER da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("perc_amort_suger")]
        [CampoTabela("PERC_AMORT_SUGER", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercAmortSuger { get; set; }
        
        /// <summary>Campo PRAZO_SOLICITADO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("prazo_solicitado")]
        [CampoTabela("PRAZO_SOLICITADO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> PrazoSolicitado { get; set; }
        
        /// <summary>Campo PRAZO_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("prazo_sugerido")]
        [CampoTabela("PRAZO_SUGERIDO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> PrazoSugerido { get; set; }
        
        /// <summary>Campo TAXA_SOLICITADO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("taxa_solicitado")]
        [CampoTabela("TAXA_SOLICITADO", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> TaxaSolicitado { get; set; }
        
        /// <summary>Campo TAXA_SUGERIDO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("taxa_sugerido")]
        [CampoTabela("TAXA_SUGERIDO", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> TaxaSugerido { get; set; }
        
        /// <summary>Campo UNIDADE_PRZ_SOLIC da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("unidade_prz_solic")]
        [CampoTabela("UNIDADE_PRZ_SOLIC", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> UnidadePrzSolic { get; set; }
        
        /// <summary>Campo UNIDADE_PRZ_SUGER da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("unidade_prz_suger")]
        [CampoTabela("UNIDADE_PRZ_SUGER", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> UnidadePrzSuger { get; set; }
        
        /// <summary>Campo VLR_CONTR_ORIGINAL da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_contr_original")]
        [CampoTabela("VLR_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> VlrContrOriginal { get; set; }
        
        /// <summary>Campo VLR_LIXO da tabela HIST_PF_PRODUTO.</summary>
        [XmlAttribute("vlr_lixo")]
        [CampoTabela("VLR_LIXO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> VlrLixo { get; set; }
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
                    case "COD_PROD_CRED":
                        CodProdCred = Convert.ToInt16(campo.Conteudo);
                        break;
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
                    case "COD_LG":
                        CodLg = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "IND_STATUS_BYA":
                        IndStatusBya = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LG_CONTRATADO":
                        LgContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_DEFERIDO":
                        LgDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_MAX_SUGERIDO":
                        LgMaxSugerido = Convert.ToDecimal(campo.Conteudo);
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
                    case "PERC_UTILIZ_DISTR":
                        PercUtilizDistr = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "SIT_PRODUTO":
                        SitProduto = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "VLR_CONTRATADO":
                        VlrContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_DEFERIDO":
                        VlrDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_MAX_SUGERIDO":
                        VlrMaxSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_MIN_SUGERIDO":
                        VlrMinSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_SOLICITADO":
                        VlrSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_SUGERIDO":
                        VlrSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_ENCERRAMENTO":
                        CodEncerramento = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_OPERADOR_ENC":
                        CodOperadorEnc = LerCampoOpcional<string>(campo);
                        if(CodOperadorEnc.TemConteudo)
                        {
                            CodOperadorEnc = CodOperadorEnc.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_PLANO_TARIFA":
                        CodPlanoTarifa = LerCampoOpcional<int>(campo);
                        break;
                    case "DIA_VCTO":
                        DiaVcto = LerCampoOpcional<short>(campo);
                        break;
                    case "DT_ENCERRAMENTO":
                        DtEncerramento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ECT_PRODUTO":
                        EctProduto = LerCampoOpcional<short>(campo);
                        break;
                    case "ID_OPERACAO_BJU":
                        IdOperacaoBju = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "LG_CONTR_ORIGINAL":
                        LgContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PERC_AMORT_SOLIC":
                        PercAmortSolic = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PERC_AMORT_SUGER":
                        PercAmortSuger = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PRAZO_SOLICITADO":
                        PrazoSolicitado = LerCampoOpcional<short>(campo);
                        break;
                    case "PRAZO_SUGERIDO":
                        PrazoSugerido = LerCampoOpcional<short>(campo);
                        break;
                    case "TAXA_SOLICITADO":
                        TaxaSolicitado = LerCampoOpcional<decimal>(campo);
                        break;
                    case "TAXA_SUGERIDO":
                        TaxaSugerido = LerCampoOpcional<decimal>(campo);
                        break;
                    case "UNIDADE_PRZ_SOLIC":
                        UnidadePrzSolic = LerCampoOpcional<string>(campo);
                        if(UnidadePrzSolic.TemConteudo)
                        {
                            UnidadePrzSolic = UnidadePrzSolic.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "UNIDADE_PRZ_SUGER":
                        UnidadePrzSuger = LerCampoOpcional<string>(campo);
                        if(UnidadePrzSuger.TemConteudo)
                        {
                            UnidadePrzSuger = UnidadePrzSuger.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "VLR_CONTR_ORIGINAL":
                        VlrContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "VLR_LIXO":
                        VlrLixo = LerCampoOpcional<decimal>(campo);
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