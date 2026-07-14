using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIMITE_NEGOCIADO da base de dados BLE.</summary>
    public class TOLimiteNegociado : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_NEGOCIACAO_LG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dthr_negociacao_lg")]
        [CampoTabela("DTHR_NEGOCIACAO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrNegociacaoLg { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo AGENCIA_OPERADOR da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("agencia_operador")]
        [CampoTabela("AGENCIA_OPERADOR", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgenciaOperador { get; set; }
        
        /// <summary>Campo AGE_CONTA_CORR da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("age_conta_corr")]
        [CampoTabela("AGE_CONTA_CORR", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgeContaCorr { get; set; }
        
        /// <summary>Campo CLASSIFIC_RISCO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo CLASSIF_RISCO_MIX da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("classif_risco_mix")]
        [CampoTabela("CLASSIF_RISCO_MIX", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassifRiscoMix { get; set; }
        
        /// <summary>Campo COD_ALCADA da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcada { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_CONTRATO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_contrato")]
        [CampoTabela("COD_CONTRATO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodContrato { get; set; }
        
        /// <summary>Campo COD_OPERADOR da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_operador")]
        [CampoTabela("COD_OPERADOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodOperador { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfil { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL_MIX da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_tp_perfil_mix")]
        [CampoTabela("COD_TP_PERFIL_MIX", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfilMix { get; set; }
        
        /// <summary>Campo CTA_CONTA_CORR da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cta_conta_corr")]
        [CampoTabela("CTA_CONTA_CORR", Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> CtaContaCorr { get; set; }
        
        /// <summary>Campo DTHR_CALCULO_LG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dthr_calculo_lg")]
        [CampoTabela("DTHR_CALCULO_LG", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrCalculoLg { get; set; }
        
        /// <summary>Campo DT_ULT_IMPR_ADESAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dt_ult_impr_adesao")]
        [CampoTabela("DT_ULT_IMPR_ADESAO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<DateTime> DtUltImprAdesao { get; set; }
        
        /// <summary>Campo ESP_CONTA_CORR da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("esp_conta_corr")]
        [CampoTabela("ESP_CONTA_CORR", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> EspContaCorr { get; set; }
        
        /// <summary>Campo IND_ASSINATURA_APP da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("ind_assinatura_app")]
        [CampoTabela("IND_ASSINATURA_APP", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAssinaturaApp { get; set; }
        
        /// <summary>Campo IND_CLI_ESPECIAL da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("ind_cli_especial")]
        [CampoTabela("IND_CLI_ESPECIAL", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndCliEspecial { get; set; }
        
        /// <summary>Campo IND_CTR_VOLTA_BYA da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("ind_ctr_volta_bya")]
        [CampoTabela("IND_CTR_VOLTA_BYA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndCtrVoltaBya { get; set; }
        
        /// <summary>Campo IND_POSSUI_STATUS da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("ind_possui_status")]
        [CampoTabela("IND_POSSUI_STATUS", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPossuiStatus { get; set; }
        
        /// <summary>Campo LG_CT_CONTRATADO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_contratado")]
        [CampoTabela("LG_CT_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtContratado { get; set; }
        
        /// <summary>Campo LG_CT_DEFERIDO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_deferido")]
        [CampoTabela("LG_CT_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtDeferido { get; set; }
        
        /// <summary>Campo LG_CT_MAX_SUGERIDO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_max_sugerido")]
        [CampoTabela("LG_CT_MAX_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtMaxSugerido { get; set; }
        
        /// <summary>Campo LG_CT_MIN_SUGERIDO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_min_sugerido")]
        [CampoTabela("LG_CT_MIN_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtMinSugerido { get; set; }
        
        /// <summary>Campo LG_CT_SOLICITADO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_solicitado")]
        [CampoTabela("LG_CT_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtSolicitado { get; set; }
        
        /// <summary>Campo LG_CT_SUGERIDO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_sugerido")]
        [CampoTabela("LG_CT_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtSugerido { get; set; }
        
        /// <summary>Campo LIMITE_CONTRATADO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("limite_contratado")]
        [CampoTabela("LIMITE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteContratado { get; set; }
        
        /// <summary>Campo LIMITE_DEFERIDO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("limite_deferido")]
        [CampoTabela("LIMITE_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteDeferido { get; set; }
        
        /// <summary>Campo LIMITE_GLOBAL_CALC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("limite_global_calc")]
        [CampoTabela("LIMITE_GLOBAL_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteGlobalCalc { get; set; }
        
        /// <summary>Campo LIMITE_MAX_CALC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("limite_max_calc")]
        [CampoTabela("LIMITE_MAX_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteMaxCalc { get; set; }
        
        /// <summary>Campo LIMITE_MIN_CALC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("limite_min_calc")]
        [CampoTabela("LIMITE_MIN_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteMinCalc { get; set; }
        
        /// <summary>Campo LIM_GLOBAL_NEGOC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lim_global_negoc")]
        [CampoTabela("LIM_GLOBAL_NEGOC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimGlobalNegoc { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcCliente { get; set; }
        
        /// <summary>Campo NUMUNI_BLU_SEQ da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("numuni_blu_seq")]
        [CampoTabela("NUMUNI_BLU_SEQ", Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumuniBluSeq { get; set; }
        
        /// <summary>Campo SIGLA_SISTEMA_ORIG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("sigla_sistema_orig")]
        [CampoTabela("SIGLA_SISTEMA_ORIG", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SiglaSistemaOrig { get; set; }
        
        /// <summary>Campo SIT_DEFERIMENTO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("sit_deferimento")]
        [CampoTabela("SIT_DEFERIMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitDeferimento { get; set; }
        
        /// <summary>Campo SIT_NEGOCIACAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("sit_negociacao")]
        [CampoTabela("SIT_NEGOCIACAO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> SitNegociacao { get; set; }
        
        /// <summary>Campo TIPO_CONCESSAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("tipo_concessao")]
        [CampoTabela("TIPO_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoConcessao { get; set; }
        
        /// <summary>Campo TIPO_ENQUADRAMENTO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("tipo_enquadramento")]
        [CampoTabela("TIPO_ENQUADRAMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoEnquadramento { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo IND_ASSINAT_CONJUN da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("ind_assinat_conjun")]
        [CampoTabela("IND_ASSINAT_CONJUN", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAssinatConjun { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo AGE_CONCESSAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("age_concessao")]
        [CampoTabela("AGE_CONCESSAO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> AgeConcessao { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ASSIN da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_operador_assin")]
        [CampoTabela("COD_OPERADOR_ASSIN", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorAssin { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ENC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_operador_enc")]
        [CampoTabela("COD_OPERADOR_ENC", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorEnc { get; set; }
        
        /// <summary>Campo COD_OPERADOR_REG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_operador_reg")]
        [CampoTabela("COD_OPERADOR_REG", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorReg { get; set; }
        
        /// <summary>Campo CTA_CONCESSAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cta_concessao")]
        [CampoTabela("CTA_CONCESSAO", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CtaConcessao { get; set; }
        
        /// <summary>Campo DTHR_REG_AUTOMATIC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dthr_reg_automatic")]
        [CampoTabela("DTHR_REG_AUTOMATIC", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrRegAutomatic { get; set; }
        
        /// <summary>Campo DT_ASSINAT_ADESAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dt_assinat_adesao")]
        [CampoTabela("DT_ASSINAT_ADESAO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtAssinatAdesao { get; set; }
        
        /// <summary>Campo DT_DEFERIMENTO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dt_deferimento")]
        [CampoTabela("DT_DEFERIMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtDeferimento { get; set; }
        
        /// <summary>Campo DT_DISTRIBUICAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dt_distribuicao")]
        [CampoTabela("DT_DISTRIBUICAO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtDistribuicao { get; set; }
        
        /// <summary>Campo DT_ENCERRAMENTO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dt_encerramento")]
        [CampoTabela("DT_ENCERRAMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtEncerramento { get; set; }
        
        /// <summary>Campo ESP_CONCESSAO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("esp_concessao")]
        [CampoTabela("ESP_CONCESSAO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EspConcessao { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BJP da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_contrato_bjp")]
        [CampoTabela("ID_CONTRATO_BJP", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> IdContratoBjp { get; set; }
        
        /// <summary>Campo ID_DEFERIMENTO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_deferimento")]
        [CampoTabela("ID_DEFERIMENTO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15)]
        public CampoOpcional<decimal> IdDeferimento { get; set; }
        
        /// <summary>Campo ID_PROCESSO_ASSIN da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_processo_assin")]
        [CampoTabela("ID_PROCESSO_ASSIN", TipoParametro = DbType.Decimal, Tamanho = 20, Precisao = 20)]
        public CampoOpcional<decimal> IdProcessoAssin { get; set; }
        
        /// <summary>Campo ID_PROPOSTA_CALC da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_proposta_calc")]
        [CampoTabela("ID_PROPOSTA_CALC", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15)]
        public CampoOpcional<decimal> IdPropostaCalc { get; set; }
        
        /// <summary>Campo LG_CONTR_ORIGINAL da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_contr_original")]
        [CampoTabela("LG_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgContrOriginal { get; set; }
        
        /// <summary>Campo LG_CT_CONTR_ORIG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_contr_orig")]
        [CampoTabela("LG_CT_CONTR_ORIG", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgCtContrOrig { get; set; }
        
        /// <summary>Campo LG_CT_REGISTRADO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_ct_registrado")]
        [CampoTabela("LG_CT_REGISTRADO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgCtRegistrado { get; set; }
        
        /// <summary>Campo LG_REGISTRADO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("lg_registrado")]
        [CampoTabela("LG_REGISTRADO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgRegistrado { get; set; }
        
        /// <summary>Campo NUM_UNICO_CREDITO da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("num_unico_credito")]
        [CampoTabela("NUM_UNICO_CREDITO", TipoParametro = DbType.String, Tamanho = 22, Precisao = 22)]
        public CampoOpcional<string> NumUnicoCredito { get; set; }
        
        /// <summary>Campo PERC_VARIACAO_LG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("perc_variacao_lg")]
        [CampoTabela("PERC_VARIACAO_LG", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercVariacaoLg { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LAT_1 da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("geo_local_lat_1")]
        [CampoTabela("GEO_LOCAL_LAT_1", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLat1 { get; set; }
        
        /// <summary>Campo COD_POLITICA_BOV da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_politica_bov")]
        [CampoTabela("COD_POLITICA_BOV", TipoParametro = DbType.Decimal, Tamanho = 10, Precisao = 10)]
        public CampoOpcional<decimal> CodPoliticaBov { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BXF da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_contrato_bxf")]
        [CampoTabela("ID_CONTRATO_BXF", TipoParametro = DbType.String, Tamanho = 200, Precisao = 200)]
        public CampoOpcional<string> IdContratoBxf { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LAT_2 da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("geo_local_lat_2")]
        [CampoTabela("GEO_LOCAL_LAT_2", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLat2 { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LONG_1 da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("geo_local_long_1")]
        [CampoTabela("GEO_LOCAL_LONG_1", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLong1 { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LONG_2 da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("geo_local_long_2")]
        [CampoTabela("GEO_LOCAL_LONG_2", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLong2 { get; set; }
        
        /// <summary>Campo ID_PROCESSO_BCG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_processo_bcg")]
        [CampoTabela("ID_PROCESSO_BCG", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> IdProcessoBcg { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BCG da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_contrato_bcg")]
        [CampoTabela("ID_CONTRATO_BCG", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> IdContratoBcg { get; set; }
        
        /// <summary>Campo DTHR_COMUNICA_BVK da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("dthr_comunica_bvk")]
        [CampoTabela("DTHR_COMUNICA_BVK", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrComunicaBvk { get; set; }
        
        /// <summary>Campo ID_COMUNICA_BVK da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("id_comunica_bvk")]
        [CampoTabela("ID_COMUNICA_BVK", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> IdComunicaBvk { get; set; }
        
        /// <summary>Campo COD_MSG_BVK da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_msg_bvk")]
        [CampoTabela("COD_MSG_BVK", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodMsgBvk { get; set; }
        
        /// <summary>Campo COD_CANAL_BVK da tabela LIMITE_NEGOCIADO.</summary>
        [XmlAttribute("cod_canal_bvk")]
        [CampoTabela("COD_CANAL_BVK", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodCanalBvk { get; set; }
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
                    case "DTHR_NEGOCIACAO_LG":
                        DthrNegociacaoLg = Convert.ToDateTime(campo.Conteudo);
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
                    #endregion

                    #region Campos Obrigatórios
                    case "AGENCIA_OPERADOR":
                        AgenciaOperador = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "AGE_CONTA_CORR":
                        AgeContaCorr = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIF_RISCO_MIX":
                        ClassifRiscoMix = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_ALCADA":
                        CodAlcada = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_CONTRATO":
                        CodContrato = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_OPERADOR":
                        CodOperador = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL_MIX":
                        CodTpPerfilMix = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "CTA_CONTA_CORR":
                        CtaContaCorr = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "DTHR_CALCULO_LG":
                        DthrCalculoLg = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "DT_ULT_IMPR_ADESAO":
                        DtUltImprAdesao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "ESP_CONTA_CORR":
                        EspContaCorr = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "IND_ASSINATURA_APP":
                        IndAssinaturaApp = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_CLI_ESPECIAL":
                        IndCliEspecial = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_CTR_VOLTA_BYA":
                        IndCtrVoltaBya = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_POSSUI_STATUS":
                        IndPossuiStatus = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LG_CT_CONTRATADO":
                        LgCtContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_DEFERIDO":
                        LgCtDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_MAX_SUGERIDO":
                        LgCtMaxSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_MIN_SUGERIDO":
                        LgCtMinSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_SOLICITADO":
                        LgCtSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_SUGERIDO":
                        LgCtSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_CONTRATADO":
                        LimiteContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_DEFERIDO":
                        LimiteDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_GLOBAL_CALC":
                        LimiteGlobalCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_MAX_CALC":
                        LimiteMaxCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_MIN_CALC":
                        LimiteMinCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIM_GLOBAL_NEGOC":
                        LimGlobalNegoc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUMUNI_BLU_SEQ":
                        NumuniBluSeq = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "SIGLA_SISTEMA_ORIG":
                        SiglaSistemaOrig = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIT_DEFERIMENTO":
                        SitDeferimento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIT_NEGOCIACAO":
                        SitNegociacao = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_CONCESSAO":
                        TipoConcessao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_ENQUADRAMENTO":
                        TipoEnquadramento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "IND_ASSINAT_CONJUN":
                        IndAssinatConjun = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "AGE_CONCESSAO":
                        AgeConcessao = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_OPERADOR_ASSIN":
                        CodOperadorAssin = LerCampoOpcional<string>(campo);
                        if(CodOperadorAssin.TemConteudo)
                        {
                            CodOperadorAssin = CodOperadorAssin.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_OPERADOR_ENC":
                        CodOperadorEnc = LerCampoOpcional<string>(campo);
                        if(CodOperadorEnc.TemConteudo)
                        {
                            CodOperadorEnc = CodOperadorEnc.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_OPERADOR_REG":
                        CodOperadorReg = LerCampoOpcional<string>(campo);
                        if(CodOperadorReg.TemConteudo)
                        {
                            CodOperadorReg = CodOperadorReg.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CTA_CONCESSAO":
                        CtaConcessao = LerCampoOpcional<int>(campo);
                        break;
                    case "DTHR_REG_AUTOMATIC":
                        DthrRegAutomatic = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_ASSINAT_ADESAO":
                        DtAssinatAdesao = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_DEFERIMENTO":
                        DtDeferimento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_DISTRIBUICAO":
                        DtDistribuicao = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_ENCERRAMENTO":
                        DtEncerramento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ESP_CONCESSAO":
                        EspConcessao = LerCampoOpcional<short>(campo);
                        break;
                    case "ID_CONTRATO_BJP":
                        IdContratoBjp = LerCampoOpcional<string>(campo);
                        if(IdContratoBjp.TemConteudo)
                        {
                            IdContratoBjp = IdContratoBjp.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ID_DEFERIMENTO":
                        IdDeferimento = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_PROCESSO_ASSIN":
                        IdProcessoAssin = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_PROPOSTA_CALC":
                        IdPropostaCalc = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_CONTR_ORIGINAL":
                        LgContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_CT_CONTR_ORIG":
                        LgCtContrOrig = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_CT_REGISTRADO":
                        LgCtRegistrado = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_REGISTRADO":
                        LgRegistrado = LerCampoOpcional<decimal>(campo);
                        break;
                    case "NUM_UNICO_CREDITO":
                        NumUnicoCredito = LerCampoOpcional<string>(campo);
                        if(NumUnicoCredito.TemConteudo)
                        {
                            NumUnicoCredito = NumUnicoCredito.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PERC_VARIACAO_LG":
                        PercVariacaoLg = LerCampoOpcional<decimal>(campo);
                        break;
                    case "GEO_LOCAL_LAT_1":
                        GeoLocalLat1 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "COD_POLITICA_BOV":
                        CodPoliticaBov = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_CONTRATO_BXF":
                        IdContratoBxf = LerCampoOpcional<string>(campo);
                        if(IdContratoBxf.TemConteudo)
                        {
                            IdContratoBxf = IdContratoBxf.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "GEO_LOCAL_LAT_2":
                        GeoLocalLat2 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "GEO_LOCAL_LONG_1":
                        GeoLocalLong1 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "GEO_LOCAL_LONG_2":
                        GeoLocalLong2 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_PROCESSO_BCG":
                        IdProcessoBcg = LerCampoOpcional<int>(campo);
                        break;
                    case "ID_CONTRATO_BCG":
                        IdContratoBcg = LerCampoOpcional<string>(campo);
                        if(IdContratoBcg.TemConteudo)
                        {
                            IdContratoBcg = IdContratoBcg.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "DTHR_COMUNICA_BVK":
                        DthrComunicaBvk = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ID_COMUNICA_BVK":
                        IdComunicaBvk = LerCampoOpcional<string>(campo);
                        if(IdComunicaBvk.TemConteudo)
                        {
                            IdComunicaBvk = IdComunicaBvk.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_MSG_BVK":
                        CodMsgBvk = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_CANAL_BVK":
                        CodCanalBvk = LerCampoOpcional<short>(campo);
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