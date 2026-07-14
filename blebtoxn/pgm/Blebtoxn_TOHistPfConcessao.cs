using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_PF_CONCESSAO da base de dados BLE.</summary>
    public class TOHistPfConcessao : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo AGENCIA_OPERADOR da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("agencia_operador")]
        [CampoTabela("AGENCIA_OPERADOR", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgenciaOperador { get; set; }
        
        /// <summary>Campo COD_CONTRATO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("cod_contrato")]
        [CampoTabela("COD_CONTRATO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodContrato { get; set; }
        
        /// <summary>Campo DTHR_CALCULO_LG da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("dthr_calculo_lg")]
        [CampoTabela("DTHR_CALCULO_LG", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrCalculoLg { get; set; }
        
        /// <summary>Campo IND_ASSINATURA_APP da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("ind_assinatura_app")]
        [CampoTabela("IND_ASSINATURA_APP", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAssinaturaApp { get; set; }
        
        /// <summary>Campo IND_CLI_ESPECIAL da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("ind_cli_especial")]
        [CampoTabela("IND_CLI_ESPECIAL", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndCliEspecial { get; set; }
        
        /// <summary>Campo IND_CTR_VOLTA_BYA da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("ind_ctr_volta_bya")]
        [CampoTabela("IND_CTR_VOLTA_BYA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndCtrVoltaBya { get; set; }
        
        /// <summary>Campo IND_POSSUI_STATUS da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("ind_possui_status")]
        [CampoTabela("IND_POSSUI_STATUS", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPossuiStatus { get; set; }
        
        /// <summary>Campo LG_CONTRATADO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_contratado")]
        [CampoTabela("LG_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgContratado { get; set; }
        
        /// <summary>Campo LG_CT_CONTRATADO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_contratado")]
        [CampoTabela("LG_CT_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtContratado { get; set; }
        
        /// <summary>Campo LG_CT_DEFERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_deferido")]
        [CampoTabela("LG_CT_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtDeferido { get; set; }
        
        /// <summary>Campo LG_CT_MAX_SUGERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_max_sugerido")]
        [CampoTabela("LG_CT_MAX_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtMaxSugerido { get; set; }
        
        /// <summary>Campo LG_CT_MIN_SUGERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_min_sugerido")]
        [CampoTabela("LG_CT_MIN_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtMinSugerido { get; set; }
        
        /// <summary>Campo LG_CT_SOLICITADO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_solicitado")]
        [CampoTabela("LG_CT_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtSolicitado { get; set; }
        
        /// <summary>Campo LG_CT_SUGERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_sugerido")]
        [CampoTabela("LG_CT_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtSugerido { get; set; }
        
        /// <summary>Campo LG_DEFERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_deferido")]
        [CampoTabela("LG_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgDeferido { get; set; }
        
        /// <summary>Campo LG_MAX_SUGERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_max_sugerido")]
        [CampoTabela("LG_MAX_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgMaxSugerido { get; set; }
        
        /// <summary>Campo LG_MIN_SUGERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_min_sugerido")]
        [CampoTabela("LG_MIN_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgMinSugerido { get; set; }
        
        /// <summary>Campo LG_SOLICITADO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_solicitado")]
        [CampoTabela("LG_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSolicitado { get; set; }
        
        /// <summary>Campo LG_SUGERIDO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_sugerido")]
        [CampoTabela("LG_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSugerido { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DTHR_COMUNICA_BVK da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("dthr_comunica_bvk")]
        [CampoTabela("DTHR_COMUNICA_BVK", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrComunicaBvk { get; set; }
        
        /// <summary>Campo ID_COMUNICA_BVK da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("id_comunica_bvk")]
        [CampoTabela("ID_COMUNICA_BVK", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> IdComunicaBvk { get; set; }
        
        /// <summary>Campo COD_MSG_BVK da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("cod_msg_bvk")]
        [CampoTabela("COD_MSG_BVK", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodMsgBvk { get; set; }
        
        /// <summary>Campo COD_CANAL_BVK da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("cod_canal_bvk")]
        [CampoTabela("COD_CANAL_BVK", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodCanalBvk { get; set; }
        
        /// <summary>Campo ID_PROCESSO_BCG da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("id_processo_bcg")]
        [CampoTabela("ID_PROCESSO_BCG", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> IdProcessoBcg { get; set; }
        
        /// <summary>Campo COD_POLITICA_BOV da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("cod_politica_bov")]
        [CampoTabela("COD_POLITICA_BOV", TipoParametro = DbType.Decimal, Tamanho = 10, Precisao = 10)]
        public CampoOpcional<decimal> CodPoliticaBov { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BCG da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("id_contrato_bcg")]
        [CampoTabela("ID_CONTRATO_BCG", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> IdContratoBcg { get; set; }
        
        /// <summary>Campo DT_DISTRIBUICAO da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("dt_distribuicao")]
        [CampoTabela("DT_DISTRIBUICAO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtDistribuicao { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BJP da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("id_contrato_bjp")]
        [CampoTabela("ID_CONTRATO_BJP", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> IdContratoBjp { get; set; }
        
        /// <summary>Campo ID_PROCESSO_ASSIN da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("id_processo_assin")]
        [CampoTabela("ID_PROCESSO_ASSIN", TipoParametro = DbType.Decimal, Tamanho = 20, Precisao = 20)]
        public CampoOpcional<decimal> IdProcessoAssin { get; set; }
        
        /// <summary>Campo LG_CONTR_ORIGINAL da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_contr_original")]
        [CampoTabela("LG_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgContrOriginal { get; set; }
        
        /// <summary>Campo LG_CT_CONTR_ORIG da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("lg_ct_contr_orig")]
        [CampoTabela("LG_CT_CONTR_ORIG", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgCtContrOrig { get; set; }
        
        /// <summary>Campo PERC_VARIACAO_LG da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("perc_variacao_lg")]
        [CampoTabela("PERC_VARIACAO_LG", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercVariacaoLg { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BXF da tabela HIST_PF_CONCESSAO.</summary>
        [XmlAttribute("id_contrato_bxf")]
        [CampoTabela("ID_CONTRATO_BXF", TipoParametro = DbType.String, Tamanho = 200, Precisao = 200)]
        public CampoOpcional<string> IdContratoBxf { get; set; }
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
                    case "AGENCIA_OPERADOR":
                        AgenciaOperador = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTRATO":
                        CodContrato = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "DTHR_CALCULO_LG":
                        DthrCalculoLg = Convert.ToDateTime(campo.Conteudo);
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
                    case "LG_CONTRATADO":
                        LgContratado = Convert.ToDecimal(campo.Conteudo);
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
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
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
                    case "ID_PROCESSO_BCG":
                        IdProcessoBcg = LerCampoOpcional<int>(campo);
                        break;
                    case "COD_POLITICA_BOV":
                        CodPoliticaBov = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_CONTRATO_BCG":
                        IdContratoBcg = LerCampoOpcional<string>(campo);
                        if(IdContratoBcg.TemConteudo)
                        {
                            IdContratoBcg = IdContratoBcg.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "DT_DISTRIBUICAO":
                        DtDistribuicao = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ID_CONTRATO_BJP":
                        IdContratoBjp = LerCampoOpcional<string>(campo);
                        if(IdContratoBjp.TemConteudo)
                        {
                            IdContratoBjp = IdContratoBjp.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ID_PROCESSO_ASSIN":
                        IdProcessoAssin = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_CONTR_ORIGINAL":
                        LgContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "LG_CT_CONTR_ORIG":
                        LgCtContrOrig = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PERC_VARIACAO_LG":
                        PercVariacaoLg = LerCampoOpcional<decimal>(campo);
                        break;
                    case "ID_CONTRATO_BXF":
                        IdContratoBxf = LerCampoOpcional<string>(campo);
                        if(IdContratoBxf.TemConteudo)
                        {
                            IdContratoBxf = IdContratoBxf.LerConteudoOuPadrao().Trim();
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