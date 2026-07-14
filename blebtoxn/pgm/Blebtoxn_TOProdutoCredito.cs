using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PRODUTO_CREDITO da base de dados BLE.</summary>
    public class TOProdutoCredito : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_CONTA_BIB_BBH da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("cod_conta_bib_bbh")]
        [CampoTabela("COD_CONTA_BIB_BBH", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaBibBbh { get; set; }
        
        /// <summary>Campo COD_ESPECIE_BBH da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("cod_especie_bbh")]
        [CampoTabela("COD_ESPECIE_BBH", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 15, Precisao = 15)]
        public CampoObrigatorio<string> CodEspecieBbh { get; set; }
        
        /// <summary>Campo IMP_CONTR_PROPRIO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("imp_contr_proprio")]
        [CampoTabela("IMP_CONTR_PROPRIO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> ImpContrProprio { get; set; }
        
        /// <summary>Campo IND_DIVULGAR da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_divulgar")]
        [CampoTabela("IND_DIVULGAR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndDivulgar { get; set; }
        
        /// <summary>Campo IND_EXIGE_CAMPOS da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_exige_campos")]
        [CampoTabela("IND_EXIGE_CAMPOS", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExigeCampos { get; set; }
        
        /// <summary>Campo IND_EXIGE_CC da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_exige_cc")]
        [CampoTabela("IND_EXIGE_CC", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExigeCc { get; set; }
        
        /// <summary>Campo IND_EXIGE_PRAZO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_exige_prazo")]
        [CampoTabela("IND_EXIGE_PRAZO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExigePrazo { get; set; }
        
        /// <summary>Campo IND_EXIGE_TAXA da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_exige_taxa")]
        [CampoTabela("IND_EXIGE_TAXA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExigeTaxa { get; set; }
        
        /// <summary>Campo IND_OBRIGATORIO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_obrigatorio")]
        [CampoTabela("IND_OBRIGATORIO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndObrigatorio { get; set; }
        
        /// <summary>Campo IND_PERMITIR_ZERO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_permitir_zero")]
        [CampoTabela("IND_PERMITIR_ZERO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPermitirZero { get; set; }
        
        /// <summary>Campo IND_REC_CTA_CANAL da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ind_rec_cta_canal")]
        [CampoTabela("IND_REC_CTA_CANAL", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndRecCtaCanal { get; set; }
        
        /// <summary>Campo NOME_EXTRATO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("nome_extrato")]
        [CampoTabela("NOME_EXTRATO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 25, Precisao = 25)]
        public CampoObrigatorio<string> NomeExtrato { get; set; }
        
        /// <summary>Campo NUM_MAX_PARCELAS da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("num_max_parcelas")]
        [CampoTabela("NUM_MAX_PARCELAS", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NumMaxParcelas { get; set; }
        
        /// <summary>Campo ORDEM_PRIORIDADE da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ordem_prioridade")]
        [CampoTabela("ORDEM_PRIORIDADE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> OrdemPrioridade { get; set; }
        
        /// <summary>Campo PERC_AMORTIZACAO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("perc_amortizacao")]
        [CampoTabela("PERC_AMORTIZACAO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercAmortizacao { get; set; }
        
        /// <summary>Campo PERC_MAX_DISTR da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("perc_max_distr")]
        [CampoTabela("PERC_MAX_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercMaxDistr { get; set; }
        
        /// <summary>Campo PERC_MIN_DISTR da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("perc_min_distr")]
        [CampoTabela("PERC_MIN_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercMinDistr { get; set; }
        
        /// <summary>Campo PERC_PADRAO_DISTR da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("perc_padrao_distr")]
        [CampoTabela("PERC_PADRAO_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercPadraoDistr { get; set; }
        
        /// <summary>Campo PRAZO_PADRAO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("prazo_padrao")]
        [CampoTabela("PRAZO_PADRAO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PrazoPadrao { get; set; }
        
        /// <summary>Campo QTD_MICROFILME da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("qtd_microfilme")]
        [CampoTabela("QTD_MICROFILME", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> QtdMicrofilme { get; set; }
        
        /// <summary>Campo SIGLA_SISTEMA_ORIG da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("sigla_sistema_orig")]
        [CampoTabela("SIGLA_SISTEMA_ORIG", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SiglaSistemaOrig { get; set; }
        
        /// <summary>Campo TIPO_CALCULO_DISTR da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("tipo_calculo_distr")]
        [CampoTabela("TIPO_CALCULO_DISTR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoCalculoDistr { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo UNIDADE_PRAZO da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("unidade_prazo")]
        [CampoTabela("UNIDADE_PRAZO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> UnidadePrazo { get; set; }
        
        /// <summary>Campo VLR_TETO_MAX_LIM da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("vlr_teto_max_lim")]
        [CampoTabela("VLR_TETO_MAX_LIM", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrTetoMaxLim { get; set; }
        
        /// <summary>Campo VLR_TETO_MIN_LIM da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("vlr_teto_min_lim")]
        [CampoTabela("VLR_TETO_MIN_LIM", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrTetoMinLim { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DESCR_MICROFILME da tabela PRODUTO_CREDITO.</summary>
        [XmlAttribute("descr_microfilme")]
        [CampoTabela("DESCR_MICROFILME", TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoOpcional<string> DescrMicrofilme { get; set; }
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
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_CONTA_BIB_BBH":
                        CodContaBibBbh = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_ESPECIE_BBH":
                        CodEspecieBbh = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IMP_CONTR_PROPRIO":
                        ImpContrProprio = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_DIVULGAR":
                        IndDivulgar = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIGE_CAMPOS":
                        IndExigeCampos = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIGE_CC":
                        IndExigeCc = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIGE_PRAZO":
                        IndExigePrazo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIGE_TAXA":
                        IndExigeTaxa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_OBRIGATORIO":
                        IndObrigatorio = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_PERMITIR_ZERO":
                        IndPermitirZero = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_REC_CTA_CANAL":
                        IndRecCtaCanal = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NOME_EXTRATO":
                        NomeExtrato = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NUM_MAX_PARCELAS":
                        NumMaxParcelas = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ORDEM_PRIORIDADE":
                        OrdemPrioridade = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "PERC_AMORTIZACAO":
                        PercAmortizacao = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_MAX_DISTR":
                        PercMaxDistr = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_MIN_DISTR":
                        PercMinDistr = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_PADRAO_DISTR":
                        PercPadraoDistr = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PRAZO_PADRAO":
                        PrazoPadrao = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "QTD_MICROFILME":
                        QtdMicrofilme = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SIGLA_SISTEMA_ORIG":
                        SiglaSistemaOrig = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_CALCULO_DISTR":
                        TipoCalculoDistr = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROD_CRED":
                        TipoProdCred = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "UNIDADE_PRAZO":
                        UnidadePrazo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "VLR_TETO_MAX_LIM":
                        VlrTetoMaxLim = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_TETO_MIN_LIM":
                        VlrTetoMinLim = Convert.ToDecimal(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DESCR_MICROFILME":
                        DescrMicrofilme = LerCampoOpcional<string>(campo);
                        if(DescrMicrofilme.TemConteudo)
                        {
                            DescrMicrofilme = DescrMicrofilme.LerConteudoOuPadrao().Trim();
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