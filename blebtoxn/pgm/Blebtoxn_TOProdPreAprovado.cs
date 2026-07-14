using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PROD_PRE_APROVADO da base de dados BLE.</summary>
    public class TOProdPreAprovado : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DT_CALCULO_LG_PRE da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("dt_calculo_lg_pre")]
        [CampoTabela("DT_CALCULO_LG_PRE", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<DateTime> DtCalculoLgPre { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_LG da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo LG_SUGERIDO_PROD da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("lg_sugerido_prod")]
        [CampoTabela("LG_SUGERIDO_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSugeridoProd { get; set; }
        
        /// <summary>Campo PERC_AMORTIZ_CALC da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("perc_amortiz_calc")]
        [CampoTabela("PERC_AMORTIZ_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercAmortizCalc { get; set; }
        
        /// <summary>Campo PERC_UTILIZ_CALC da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("perc_utiliz_calc")]
        [CampoTabela("PERC_UTILIZ_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercUtilizCalc { get; set; }
        
        /// <summary>Campo PRAZO_UTILIZ_CALC da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("prazo_utiliz_calc")]
        [CampoTabela("PRAZO_UTILIZ_CALC", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PrazoUtilizCalc { get; set; }
        
        /// <summary>Campo TAXA_UTILIZ_CALC da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("taxa_utiliz_calc")]
        [CampoTabela("TAXA_UTILIZ_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> TaxaUtilizCalc { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo UNID_PRAZO_CALC da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("unid_prazo_calc")]
        [CampoTabela("UNID_PRAZO_CALC", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> UnidPrazoCalc { get; set; }
        
        /// <summary>Campo VLR_SUGERIDO_PROD da tabela PROD_PRE_APROVADO.</summary>
        [XmlAttribute("vlr_sugerido_prod")]
        [CampoTabela("VLR_SUGERIDO_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrSugeridoProd { get; set; }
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
                    case "COD_PROD_CRED":
                        CodProdCred = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "DT_CALCULO_LG_PRE":
                        DtCalculoLgPre = Convert.ToDateTime(campo.Conteudo);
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
                    case "LG_SUGERIDO_PROD":
                        LgSugeridoProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_AMORTIZ_CALC":
                        PercAmortizCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_UTILIZ_CALC":
                        PercUtilizCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PRAZO_UTILIZ_CALC":
                        PrazoUtilizCalc = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TAXA_UTILIZ_CALC":
                        TaxaUtilizCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "UNID_PRAZO_CALC":
                        UnidPrazoCalc = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "VLR_SUGERIDO_PROD":
                        VlrSugeridoProd = Convert.ToDecimal(campo.Conteudo);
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