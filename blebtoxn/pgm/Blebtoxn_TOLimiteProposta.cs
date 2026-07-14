using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIMITE_PROPOSTA da base de dados BLE.</summary>
    public class TOLimiteProposta : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_SOLICITACAO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo AGE_PROPOSTA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("age_proposta")]
        [CampoTabela("AGE_PROPOSTA", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgeProposta { get; set; }
        
        /// <summary>Campo CLASSIFIC_RISCO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo CLASSIF_RISCO_MIX da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("classif_risco_mix")]
        [CampoTabela("CLASSIF_RISCO_MIX", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassifRiscoMix { get; set; }
        
        /// <summary>Campo COD_ALCADA_CALC da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_alcada_calc")]
        [CampoTabela("COD_ALCADA_CALC", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcadaCalc { get; set; }
        
        /// <summary>Campo COD_ALCADA_REAL da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_alcada_real")]
        [CampoTabela("COD_ALCADA_REAL", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcadaReal { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodTpPerfil { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL_MIX da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_tp_perfil_mix")]
        [CampoTabela("COD_TP_PERFIL_MIX", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodTpPerfilMix { get; set; }
        
        /// <summary>Campo IND_AVALISTA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("ind_avalista")]
        [CampoTabela("IND_AVALISTA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAvalista { get; set; }
        
        /// <summary>Campo IND_CONTRATO_BJP da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("ind_contrato_bjp")]
        [CampoTabela("IND_CONTRATO_BJP", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndContratoBjp { get; set; }
        
        /// <summary>Campo IND_CORPORATIVO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("ind_corporativo")]
        [CampoTabela("IND_CORPORATIVO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndCorporativo { get; set; }
        
        /// <summary>Campo IND_GARANTIA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("ind_garantia")]
        [CampoTabela("IND_GARANTIA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndGarantia { get; set; }
        
        /// <summary>Campo LC_FIDE_ANTERIOR da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_anterior")]
        [CampoTabela("LC_FIDE_ANTERIOR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideAnterior { get; set; }
        
        /// <summary>Campo LC_FIDE_CALC_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_calc_lider")]
        [CampoTabela("LC_FIDE_CALC_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideCalcLider { get; set; }
        
        /// <summary>Campo LC_FIDE_CONTRATADO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_contratado")]
        [CampoTabela("LC_FIDE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideContratado { get; set; }
        
        /// <summary>Campo LC_FIDE_CONT_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_cont_lider")]
        [CampoTabela("LC_FIDE_CONT_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideContLider { get; set; }
        
        /// <summary>Campo LC_FIDE_DEFERIDO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_deferido")]
        [CampoTabela("LC_FIDE_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideDeferido { get; set; }
        
        /// <summary>Campo LC_FIDE_RES_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_res_lider")]
        [CampoTabela("LC_FIDE_RES_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideResLider { get; set; }
        
        /// <summary>Campo LC_FIDE_SOLICITADO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_fide_solicitado")]
        [CampoTabela("LC_FIDE_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideSolicitado { get; set; }
        
        /// <summary>Campo LC_REAL_ANTERIOR da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_anterior")]
        [CampoTabela("LC_REAL_ANTERIOR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealAnterior { get; set; }
        
        /// <summary>Campo LC_REAL_CALC_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_calc_lider")]
        [CampoTabela("LC_REAL_CALC_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealCalcLider { get; set; }
        
        /// <summary>Campo LC_REAL_CONTRATADO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_contratado")]
        [CampoTabela("LC_REAL_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealContratado { get; set; }
        
        /// <summary>Campo LC_REAL_CONT_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_cont_lider")]
        [CampoTabela("LC_REAL_CONT_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealContLider { get; set; }
        
        /// <summary>Campo LC_REAL_DEFERIDO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_deferido")]
        [CampoTabela("LC_REAL_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealDeferido { get; set; }
        
        /// <summary>Campo LC_REAL_RES_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_res_lider")]
        [CampoTabela("LC_REAL_RES_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealResLider { get; set; }
        
        /// <summary>Campo LC_REAL_SOLICITADO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_real_solicitado")]
        [CampoTabela("LC_REAL_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealSolicitado { get; set; }
        
        /// <summary>Campo LC_TOT_CALC_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_tot_calc_lider")]
        [CampoTabela("LC_TOT_CALC_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotCalcLider { get; set; }
        
        /// <summary>Campo LC_TOT_CONT_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_tot_cont_lider")]
        [CampoTabela("LC_TOT_CONT_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotContLider { get; set; }
        
        /// <summary>Campo LC_TOT_RES_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("lc_tot_res_lider")]
        [CampoTabela("LC_TOT_RES_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotResLider { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcCliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("num_cliente_lider")]
        [CampoTabela("NUM_CLIENTE_LIDER", Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumClienteLider { get; set; }
        
        /// <summary>Campo SISTEMA_ORIGEM da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("sistema_origem")]
        [CampoTabela("SISTEMA_ORIGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SistemaOrigem { get; set; }
        
        /// <summary>Campo SIT_DEFERIMENTO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("sit_deferimento")]
        [CampoTabela("SIT_DEFERIMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitDeferimento { get; set; }
        
        /// <summary>Campo SIT_PROPOSTA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("sit_proposta")]
        [CampoTabela("SIT_PROPOSTA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitProposta { get; set; }
        
        /// <summary>Campo TIPO_ENQUADRAMENTO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("tipo_enquadramento")]
        [CampoTabela("TIPO_ENQUADRAMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoEnquadramento { get; set; }
        
        /// <summary>Campo TIPO_PESSOA_LIDER da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("tipo_pessoa_lider")]
        [CampoTabela("TIPO_PESSOA_LIDER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoaLider { get; set; }
        
        /// <summary>Campo TIPO_PROPOSTA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("tipo_proposta")]
        [CampoTabela("TIPO_PROPOSTA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProposta { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo AGE_CONCESSAO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("age_concessao")]
        [CampoTabela("AGE_CONCESSAO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> AgeConcessao { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ENC da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_operador_enc")]
        [CampoTabela("COD_OPERADOR_ENC", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorEnc { get; set; }
        
        /// <summary>Campo COD_OPERADOR_REG da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_operador_reg")]
        [CampoTabela("COD_OPERADOR_REG", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorReg { get; set; }
        
        /// <summary>Campo COD_OPERADOR_SOL da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cod_operador_sol")]
        [CampoTabela("COD_OPERADOR_SOL", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorSol { get; set; }
        
        /// <summary>Campo CTA_CONCESSAO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cta_concessao")]
        [CampoTabela("CTA_CONCESSAO", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CtaConcessao { get; set; }
        
        /// <summary>Campo CTA_PROPOSTA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("cta_proposta")]
        [CampoTabela("CTA_PROPOSTA", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CtaProposta { get; set; }
        
        /// <summary>Campo DTHR_SOLIC_ANT da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("dthr_solic_ant")]
        [CampoTabela("DTHR_SOLIC_ANT", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrSolicAnt { get; set; }
        
        /// <summary>Campo DT_DEFERIMENTO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("dt_deferimento")]
        [CampoTabela("DT_DEFERIMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtDeferimento { get; set; }
        
        /// <summary>Campo DT_ENCERRAMENTO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("dt_encerramento")]
        [CampoTabela("DT_ENCERRAMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtEncerramento { get; set; }
        
        /// <summary>Campo DT_REGISTRO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("dt_registro")]
        [CampoTabela("DT_REGISTRO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtRegistro { get; set; }
        
        /// <summary>Campo DT_ULT_IMPRESSAO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("dt_ult_impressao")]
        [CampoTabela("DT_ULT_IMPRESSAO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtUltImpressao { get; set; }
        
        /// <summary>Campo ESP_CONCESSAO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("esp_concessao")]
        [CampoTabela("ESP_CONCESSAO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EspConcessao { get; set; }
        
        /// <summary>Campo ESP_PROPOSTA da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("esp_proposta")]
        [CampoTabela("ESP_PROPOSTA", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EspProposta { get; set; }
        
        /// <summary>Campo ID_DEFERIMENTO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("id_deferimento")]
        [CampoTabela("ID_DEFERIMENTO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15)]
        public CampoOpcional<decimal> IdDeferimento { get; set; }
        
        /// <summary>Campo ID_PROPOSTA_CALC da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("id_proposta_calc")]
        [CampoTabela("ID_PROPOSTA_CALC", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15)]
        public CampoOpcional<decimal> IdPropostaCalc { get; set; }
        
        /// <summary>Campo NUM_UNICO_CREDITO da tabela LIMITE_PROPOSTA.</summary>
        [XmlAttribute("num_unico_credito")]
        [CampoTabela("NUM_UNICO_CREDITO", TipoParametro = DbType.String, Tamanho = 22, Precisao = 22)]
        public CampoOpcional<string> NumUnicoCredito { get; set; }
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
                    #endregion

                    #region Campos Obrigatórios
                    case "AGE_PROPOSTA":
                        AgeProposta = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIF_RISCO_MIX":
                        ClassifRiscoMix = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_ALCADA_CALC":
                        CodAlcadaCalc = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_ALCADA_REAL":
                        CodAlcadaReal = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL_MIX":
                        CodTpPerfilMix = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "IND_AVALISTA":
                        IndAvalista = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_CONTRATO_BJP":
                        IndContratoBjp = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_CORPORATIVO":
                        IndCorporativo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_GARANTIA":
                        IndGarantia = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LC_FIDE_ANTERIOR":
                        LcFideAnterior = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_CALC_LIDER":
                        LcFideCalcLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_CONTRATADO":
                        LcFideContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_CONT_LIDER":
                        LcFideContLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_DEFERIDO":
                        LcFideDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_RES_LIDER":
                        LcFideResLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_SOLICITADO":
                        LcFideSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_ANTERIOR":
                        LcRealAnterior = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CALC_LIDER":
                        LcRealCalcLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CONTRATADO":
                        LcRealContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CONT_LIDER":
                        LcRealContLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_DEFERIDO":
                        LcRealDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_RES_LIDER":
                        LcRealResLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_SOLICITADO":
                        LcRealSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOT_CALC_LIDER":
                        LcTotCalcLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOT_CONT_LIDER":
                        LcTotContLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOT_RES_LIDER":
                        LcTotResLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE_LIDER":
                        NumClienteLider = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "SISTEMA_ORIGEM":
                        SistemaOrigem = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIT_DEFERIMENTO":
                        SitDeferimento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIT_PROPOSTA":
                        SitProposta = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_ENQUADRAMENTO":
                        TipoEnquadramento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PESSOA_LIDER":
                        TipoPessoaLider = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROPOSTA":
                        TipoProposta = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "AGE_CONCESSAO":
                        AgeConcessao = LerCampoOpcional<short>(campo);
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
                    case "COD_OPERADOR_SOL":
                        CodOperadorSol = LerCampoOpcional<string>(campo);
                        if(CodOperadorSol.TemConteudo)
                        {
                            CodOperadorSol = CodOperadorSol.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CTA_CONCESSAO":
                        CtaConcessao = LerCampoOpcional<int>(campo);
                        break;
                    case "CTA_PROPOSTA":
                        CtaProposta = LerCampoOpcional<int>(campo);
                        break;
                    case "DTHR_SOLIC_ANT":
                        DthrSolicAnt = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_DEFERIMENTO":
                        DtDeferimento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_ENCERRAMENTO":
                        DtEncerramento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_REGISTRO":
                        DtRegistro = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_ULT_IMPRESSAO":
                        DtUltImpressao = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ESP_CONCESSAO":
                        EspConcessao = LerCampoOpcional<short>(campo);
                        break;
                    case "ESP_PROPOSTA":
                        EspProposta = LerCampoOpcional<short>(campo);
                        break;
                    case "ID_DEFERIMENTO":
                        IdDeferimento = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_PROPOSTA_CALC":
                        IdPropostaCalc = LerCampoOpcional<decimal>(campo);
                        break;
                    case "NUM_UNICO_CREDITO":
                        NumUnicoCredito = LerCampoOpcional<string>(campo);
                        if(NumUnicoCredito.TemConteudo)
                        {
                            NumUnicoCredito = NumUnicoCredito.LerConteudoOuPadrao().Trim();
                        }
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