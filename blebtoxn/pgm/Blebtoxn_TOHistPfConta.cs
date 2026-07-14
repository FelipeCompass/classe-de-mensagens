using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_PF_CONTA da base de dados BLE.</summary>
    public class TOHistPfConta : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_CONTA_BIB da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("cod_conta_bib")]
        [CampoTabela("COD_CONTA_BIB", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaBib { get; set; }
        
        /// <summary>Campo COD_PROD_CRED da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo SEQ_CONTA_BIB da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("seq_conta_bib")]
        [CampoTabela("SEQ_CONTA_BIB", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> SeqContaBib { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo ACEITA_RENEGOCIAR da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("aceita_renegociar")]
        [CampoTabela("ACEITA_RENEGOCIAR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> AceitaRenegociar { get; set; }
        
        /// <summary>Campo LIMITE_CONTRATADO da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("limite_contratado")]
        [CampoTabela("LIMITE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteContratado { get; set; }
        
        /// <summary>Campo LIMITE_SOLICITADO da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("limite_solicitado")]
        [CampoTabela("LIMITE_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteSolicitado { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo AGE_CONTA_CORR da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("age_conta_corr")]
        [CampoTabela("AGE_CONTA_CORR", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> AgeContaCorr { get; set; }
        
        /// <summary>Campo COD_CONTRATO da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("cod_contrato")]
        [CampoTabela("COD_CONTRATO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodContrato { get; set; }
        
        /// <summary>Campo COD_EXTRACONTABIL da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("cod_extracontabil")]
        [CampoTabela("COD_EXTRACONTABIL", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodExtracontabil { get; set; }
        
        /// <summary>Campo COD_PACOTE_TARIFA da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("cod_pacote_tarifa")]
        [CampoTabela("COD_PACOTE_TARIFA", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CodPacoteTarifa { get; set; }
        
        /// <summary>Campo CTA_CONTA_CORR da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("cta_conta_corr")]
        [CampoTabela("CTA_CONTA_CORR", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CtaContaCorr { get; set; }
        
        /// <summary>Campo DATA_VENCIMENTO da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("data_vencimento")]
        [CampoTabela("DATA_VENCIMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DataVencimento { get; set; }
        
        /// <summary>Campo ESP_CONTA_CORR da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("esp_conta_corr")]
        [CampoTabela("ESP_CONTA_CORR", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EspContaCorr { get; set; }
        
        /// <summary>Campo NUM_UNICO_CONTRATO da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("num_unico_contrato")]
        [CampoTabela("NUM_UNICO_CONTRATO", TipoParametro = DbType.String, Tamanho = 22, Precisao = 22)]
        public CampoOpcional<string> NumUnicoContrato { get; set; }
        
        /// <summary>Campo PRAZO_SOLIC da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("prazo_solic")]
        [CampoTabela("PRAZO_SOLIC", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> PrazoSolic { get; set; }
        
        /// <summary>Campo TAXA_SOLIC da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("taxa_solic")]
        [CampoTabela("TAXA_SOLIC", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> TaxaSolic { get; set; }
        
        /// <summary>Campo UNID_PRAZO_SOLIC da tabela HIST_PF_CONTA.</summary>
        [XmlAttribute("unid_prazo_solic")]
        [CampoTabela("UNID_PRAZO_SOLIC", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> UnidPrazoSolic { get; set; }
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
                    case "COD_CONTA_BIB":
                        CodContaBib = Convert.ToString(campo.Conteudo).Trim();
                        break;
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
                    case "SEQ_CONTA_BIB":
                        SeqContaBib = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROD_CRED":
                        TipoProdCred = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "ACEITA_RENEGOCIAR":
                        AceitaRenegociar = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LIMITE_CONTRATADO":
                        LimiteContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_SOLICITADO":
                        LimiteSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "AGE_CONTA_CORR":
                        AgeContaCorr = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_CONTRATO":
                        CodContrato = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_EXTRACONTABIL":
                        CodExtracontabil = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_PACOTE_TARIFA":
                        CodPacoteTarifa = LerCampoOpcional<int>(campo);
                        break;
                    case "CTA_CONTA_CORR":
                        CtaContaCorr = LerCampoOpcional<int>(campo);
                        break;
                    case "DATA_VENCIMENTO":
                        DataVencimento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ESP_CONTA_CORR":
                        EspContaCorr = LerCampoOpcional<short>(campo);
                        break;
                    case "NUM_UNICO_CONTRATO":
                        NumUnicoContrato = LerCampoOpcional<string>(campo);
                        if(NumUnicoContrato.TemConteudo)
                        {
                            NumUnicoContrato = NumUnicoContrato.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PRAZO_SOLIC":
                        PrazoSolic = LerCampoOpcional<short>(campo);
                        break;
                    case "TAXA_SOLIC":
                        TaxaSolic = LerCampoOpcional<decimal>(campo);
                        break;
                    case "UNID_PRAZO_SOLIC":
                        UnidPrazoSolic = LerCampoOpcional<string>(campo);
                        if(UnidPrazoSolic.TemConteudo)
                        {
                            UnidPrazoSolic = UnidPrazoSolic.LerConteudoOuPadrao().Trim();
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