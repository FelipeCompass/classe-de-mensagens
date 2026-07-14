using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_ALT_LIMITE da base de dados BLE.</summary>
    public class TOHistAltLimite : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo AGE_CONTA_CORR da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("age_conta_corr")]
        [CampoTabela("AGE_CONTA_CORR", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgeContaCorr { get; set; }
        
        /// <summary>Campo COD_PROD_CRED da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo CTA_CONTA_CORR da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("cta_conta_corr")]
        [CampoTabela("CTA_CONTA_CORR", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> CtaContaCorr { get; set; }
        
        /// <summary>Campo DTHR_ALT_LIMITE da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("dthr_alt_limite")]
        [CampoTabela("DTHR_ALT_LIMITE", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrAltLimite { get; set; }
        
        /// <summary>Campo ESP_CONTA_CORR da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("esp_conta_corr")]
        [CampoTabela("ESP_CONTA_CORR", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> EspContaCorr { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_OPERADOR da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("cod_operador")]
        [CampoTabela("COD_OPERADOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodOperador { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcCliente { get; set; }
        
        /// <summary>Campo SIT_ALTERACAO da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("sit_alteracao")]
        [CampoTabela("SIT_ALTERACAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitAlteracao { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_EXTRA_CONT_ANT da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("cod_extra_cont_ant")]
        [CampoTabela("COD_EXTRA_CONT_ANT", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodExtraContAnt { get; set; }
        
        /// <summary>Campo COD_EXTRA_CONT_ATU da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("cod_extra_cont_atu")]
        [CampoTabela("COD_EXTRA_CONT_ATU", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodExtraContAtu { get; set; }
        
        /// <summary>Campo DTHR_NEGOCIACAO_LG da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("dthr_negociacao_lg")]
        [CampoTabela("DTHR_NEGOCIACAO_LG", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrNegociacaoLg { get; set; }
        
        /// <summary>Campo VLR_LIMITE_ANT da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("vlr_limite_ant")]
        [CampoTabela("VLR_LIMITE_ANT", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> VlrLimiteAnt { get; set; }
        
        /// <summary>Campo VLR_LIMITE_ATU da tabela HIST_ALT_LIMITE.</summary>
        [XmlAttribute("vlr_limite_atu")]
        [CampoTabela("VLR_LIMITE_ATU", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> VlrLimiteAtu { get; set; }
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
                    case "AGE_CONTA_CORR":
                        AgeContaCorr = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_PROD_CRED":
                        CodProdCred = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CTA_CONTA_CORR":
                        CtaContaCorr = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "DTHR_ALT_LIMITE":
                        DthrAltLimite = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "ESP_CONTA_CORR":
                        EspContaCorr = Convert.ToInt16(campo.Conteudo);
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
                    case "COD_OPERADOR":
                        CodOperador = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SIT_ALTERACAO":
                        SitAlteracao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_EXTRA_CONT_ANT":
                        CodExtraContAnt = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_EXTRA_CONT_ATU":
                        CodExtraContAtu = LerCampoOpcional<short>(campo);
                        break;
                    case "DTHR_NEGOCIACAO_LG":
                        DthrNegociacaoLg = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "VLR_LIMITE_ANT":
                        VlrLimiteAnt = LerCampoOpcional<decimal>(campo);
                        break;
                    case "VLR_LIMITE_ATU":
                        VlrLimiteAtu = LerCampoOpcional<decimal>(campo);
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