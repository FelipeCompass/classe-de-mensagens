using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_CONCESSAO da base de dados BLE.</summary>
    public class TOHistConcessao : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo AGE_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("age_concessao")]
        [CampoTabela("AGE_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgeConcessao { get; set; }
        
        /// <summary>Campo CLASSIF_RISCO_BRM da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("classif_risco_brm")]
        [CampoTabela("CLASSIF_RISCO_BRM", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassifRiscoBrm { get; set; }
        
        /// <summary>Campo CLASSIF_RISCO_MIX da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("classif_risco_mix")]
        [CampoTabela("CLASSIF_RISCO_MIX", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassifRiscoMix { get; set; }
        
        /// <summary>Campo COD_ALCADA_CALC da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_alcada_calc")]
        [CampoTabela("COD_ALCADA_CALC", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcadaCalc { get; set; }
        
        /// <summary>Campo COD_ALCADA_REAL da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_alcada_real")]
        [CampoTabela("COD_ALCADA_REAL", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcadaReal { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_PERFIL_BRM da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_perfil_brm")]
        [CampoTabela("COD_PERFIL_BRM", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodPerfilBrm { get; set; }
        
        /// <summary>Campo COD_PERFIL_MIX da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_perfil_mix")]
        [CampoTabela("COD_PERFIL_MIX", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodPerfilMix { get; set; }
        
        /// <summary>Campo CTA_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cta_concessao")]
        [CampoTabela("CTA_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> CtaConcessao { get; set; }
        
        /// <summary>Campo ESP_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("esp_concessao")]
        [CampoTabela("ESP_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> EspConcessao { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcCliente { get; set; }
        
        /// <summary>Campo NUM_UNICO_CRED da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("num_unico_cred")]
        [CampoTabela("NUM_UNICO_CRED", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 22, Precisao = 22)]
        public CampoObrigatorio<string> NumUnicoCred { get; set; }
        
        /// <summary>Campo SIT_DEFERIMENTO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("sit_deferimento")]
        [CampoTabela("SIT_DEFERIMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitDeferimento { get; set; }
        
        /// <summary>Campo SIT_PROPOSTA da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("sit_proposta")]
        [CampoTabela("SIT_PROPOSTA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitProposta { get; set; }
        
        /// <summary>Campo TIPO_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("tipo_concessao")]
        [CampoTabela("TIPO_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoConcessao { get; set; }
        
        /// <summary>Campo TIPO_ENQUADRAMENTO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("tipo_enquadramento")]
        [CampoTabela("TIPO_ENQUADRAMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoEnquadramento { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DT_ASSINATURA da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("dt_assinatura")]
        [CampoTabela("DT_ASSINATURA", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtAssinatura { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ASSIN da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_operador_assin")]
        [CampoTabela("COD_OPERADOR_ASSIN", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorAssin { get; set; }
        
        /// <summary>Campo AGE_ORIG_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("age_orig_concessao")]
        [CampoTabela("AGE_ORIG_CONCESSAO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> AgeOrigConcessao { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ENC da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_operador_enc")]
        [CampoTabela("COD_OPERADOR_ENC", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorEnc { get; set; }
        
        /// <summary>Campo COD_OPERADOR_REG da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_operador_reg")]
        [CampoTabela("COD_OPERADOR_REG", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorReg { get; set; }
        
        /// <summary>Campo COD_OPERADOR_SOL da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cod_operador_sol")]
        [CampoTabela("COD_OPERADOR_SOL", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorSol { get; set; }
        
        /// <summary>Campo CTA_ORIG_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("cta_orig_concessao")]
        [CampoTabela("CTA_ORIG_CONCESSAO", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CtaOrigConcessao { get; set; }
        
        /// <summary>Campo DT_DEFERIMENTO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("dt_deferimento")]
        [CampoTabela("DT_DEFERIMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtDeferimento { get; set; }
        
        /// <summary>Campo DT_ENCERRAMENTO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("dt_encerramento")]
        [CampoTabela("DT_ENCERRAMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtEncerramento { get; set; }
        
        /// <summary>Campo DT_REGISTRO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("dt_registro")]
        [CampoTabela("DT_REGISTRO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtRegistro { get; set; }
        
        /// <summary>Campo DT_ULT_IMPRESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("dt_ult_impressao")]
        [CampoTabela("DT_ULT_IMPRESSAO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtUltImpressao { get; set; }
        
        /// <summary>Campo ESP_ORIG_CONCESSAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("esp_orig_concessao")]
        [CampoTabela("ESP_ORIG_CONCESSAO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EspOrigConcessao { get; set; }
        
        /// <summary>Campo ID_DEFERIMENTO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("id_deferimento")]
        [CampoTabela("ID_DEFERIMENTO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15)]
        public CampoOpcional<decimal> IdDeferimento { get; set; }
        
        /// <summary>Campo SIGLA_SISTEMA_ORIG da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("sigla_sistema_orig")]
        [CampoTabela("SIGLA_SISTEMA_ORIG", TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoOpcional<string> SiglaSistemaOrig { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela HIST_CONCESSAO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> UltAtualizacao { get; set; }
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
                    case "AGE_CONCESSAO":
                        AgeConcessao = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIF_RISCO_BRM":
                        ClassifRiscoBrm = Convert.ToInt16(campo.Conteudo);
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
                    case "COD_PERFIL_BRM":
                        CodPerfilBrm = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_PERFIL_MIX":
                        CodPerfilMix = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "CTA_CONCESSAO":
                        CtaConcessao = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "ESP_CONCESSAO":
                        EspConcessao = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_UNICO_CRED":
                        NumUnicoCred = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIT_DEFERIMENTO":
                        SitDeferimento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIT_PROPOSTA":
                        SitProposta = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_CONCESSAO":
                        TipoConcessao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_ENQUADRAMENTO":
                        TipoEnquadramento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DT_ASSINATURA":
                        DtAssinatura = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "COD_OPERADOR_ASSIN":
                        CodOperadorAssin = LerCampoOpcional<string>(campo);
                        if(CodOperadorAssin.TemConteudo)
                        {
                            CodOperadorAssin = CodOperadorAssin.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "AGE_ORIG_CONCESSAO":
                        AgeOrigConcessao = LerCampoOpcional<short>(campo);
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
                    case "CTA_ORIG_CONCESSAO":
                        CtaOrigConcessao = LerCampoOpcional<int>(campo);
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
                    case "ESP_ORIG_CONCESSAO":
                        EspOrigConcessao = LerCampoOpcional<short>(campo);
                        break;
                    case "ID_DEFERIMENTO":
                        IdDeferimento = LerCampoOpcional<decimal>(campo);
                        break;
                    case "SIGLA_SISTEMA_ORIG":
                        SiglaSistemaOrig = LerCampoOpcional<string>(campo);
                        if(SiglaSistemaOrig.TemConteudo)
                        {
                            SiglaSistemaOrig = SiglaSistemaOrig.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = LerCampoOpcional<DateTime>(campo);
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