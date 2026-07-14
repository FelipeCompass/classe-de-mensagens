using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PRODUTO_LIM_CALC da base de dados BLE.</summary>
    public class TOProdutoLimCalc : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DTHR_CALCULO_LG da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("dthr_calculo_lg")]
        [CampoTabela("DTHR_CALCULO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrCalculoLg { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_LG da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo LIM_MAX_CALC_PROD da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("lim_max_calc_prod")]
        [CampoTabela("LIM_MAX_CALC_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimMaxCalcProd { get; set; }
        
        /// <summary>Campo LIM_MIN_CALC_PROD da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("lim_min_calc_prod")]
        [CampoTabela("LIM_MIN_CALC_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimMinCalcProd { get; set; }
        
        /// <summary>Campo LIM_PAD_CALC_PROD da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("lim_pad_calc_prod")]
        [CampoTabela("LIM_PAD_CALC_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimPadCalcProd { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo VLR_MAX_CALC_PROD da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("vlr_max_calc_prod")]
        [CampoTabela("VLR_MAX_CALC_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrMaxCalcProd { get; set; }
        
        /// <summary>Campo VLR_MIN_CALC_PROD da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("vlr_min_calc_prod")]
        [CampoTabela("VLR_MIN_CALC_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrMinCalcProd { get; set; }
        
        /// <summary>Campo VLR_PAD_CALC_PROD da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("vlr_pad_calc_prod")]
        [CampoTabela("VLR_PAD_CALC_PROD", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrPadCalcProd { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo PERC_AMORT_CALC da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("perc_amort_calc")]
        [CampoTabela("PERC_AMORT_CALC", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercAmortCalc { get; set; }
        
        /// <summary>Campo PRAZO_CALC da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("prazo_calc")]
        [CampoTabela("PRAZO_CALC", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> PrazoCalc { get; set; }
        
        /// <summary>Campo TAXA_CALC da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("taxa_calc")]
        [CampoTabela("TAXA_CALC", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> TaxaCalc { get; set; }
        
        /// <summary>Campo UNIDADE_PRAZO da tabela PRODUTO_LIM_CALC.</summary>
        [XmlAttribute("unidade_prazo")]
        [CampoTabela("UNIDADE_PRAZO", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> UnidadePrazo { get; set; }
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
                    case "DTHR_CALCULO_LG":
                        DthrCalculoLg = Convert.ToDateTime(campo.Conteudo);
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
                    case "LIM_MAX_CALC_PROD":
                        LimMaxCalcProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIM_MIN_CALC_PROD":
                        LimMinCalcProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIM_PAD_CALC_PROD":
                        LimPadCalcProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "VLR_MAX_CALC_PROD":
                        VlrMaxCalcProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_MIN_CALC_PROD":
                        VlrMinCalcProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_PAD_CALC_PROD":
                        VlrPadCalcProd = Convert.ToDecimal(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "PERC_AMORT_CALC":
                        PercAmortCalc = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PRAZO_CALC":
                        PrazoCalc = LerCampoOpcional<short>(campo);
                        break;
                    case "TAXA_CALC":
                        TaxaCalc = LerCampoOpcional<decimal>(campo);
                        break;
                    case "UNIDADE_PRAZO":
                        UnidadePrazo = LerCampoOpcional<string>(campo);
                        if(UnidadePrazo.TemConteudo)
                        {
                            UnidadePrazo = UnidadePrazo.LerConteudoOuPadrao().Trim();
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