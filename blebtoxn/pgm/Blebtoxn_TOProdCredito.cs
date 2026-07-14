using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PROD_CREDITO da base de dados BLE.</summary>
    public class TOProdCredito : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo CLASSIFIC_RISCO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela PROD_CREDITO.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_PROD_CRED da tabela PROD_CREDITO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela PROD_CREDITO.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Chave = true, Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfil { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela PROD_CREDITO.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_LG da tabela PROD_CREDITO.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo IND_INFORMA_PRAZO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("ind_informa_prazo")]
        [CampoTabela("IND_INFORMA_PRAZO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndInformaPrazo { get; set; }
        
        /// <summary>Campo IND_OBRIGATORIO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("ind_obrigatorio")]
        [CampoTabela("IND_OBRIGATORIO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndObrigatorio { get; set; }
        
        /// <summary>Campo IND_PERMITIR_ZERO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("ind_permitir_zero")]
        [CampoTabela("IND_PERMITIR_ZERO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPermitirZero { get; set; }
        
        /// <summary>Campo ORDEM_PRIORIDADE da tabela PROD_CREDITO.</summary>
        [XmlAttribute("ordem_prioridade")]
        [CampoTabela("ORDEM_PRIORIDADE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> OrdemPrioridade { get; set; }
        
        /// <summary>Campo PERC_AMORTIZACAO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("perc_amortizacao")]
        [CampoTabela("PERC_AMORTIZACAO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercAmortizacao { get; set; }
        
        /// <summary>Campo PERC_MAX_DISTR da tabela PROD_CREDITO.</summary>
        [XmlAttribute("perc_max_distr")]
        [CampoTabela("PERC_MAX_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercMaxDistr { get; set; }
        
        /// <summary>Campo PERC_MIN_DISTR da tabela PROD_CREDITO.</summary>
        [XmlAttribute("perc_min_distr")]
        [CampoTabela("PERC_MIN_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercMinDistr { get; set; }
        
        /// <summary>Campo PERC_PADRAO_DISTR da tabela PROD_CREDITO.</summary>
        [XmlAttribute("perc_padrao_distr")]
        [CampoTabela("PERC_PADRAO_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercPadraoDistr { get; set; }
        
        /// <summary>Campo PERC_RESERVA_PJ da tabela PROD_CREDITO.</summary>
        [XmlAttribute("perc_reserva_pj")]
        [CampoTabela("PERC_RESERVA_PJ", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercReservaPj { get; set; }
        
        /// <summary>Campo PRAZO_PADRAO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("prazo_padrao")]
        [CampoTabela("PRAZO_PADRAO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PrazoPadrao { get; set; }
        
        /// <summary>Campo QTD_MICROFILME da tabela PROD_CREDITO.</summary>
        [XmlAttribute("qtd_microfilme")]
        [CampoTabela("QTD_MICROFILME", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> QtdMicrofilme { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo UNIDADE_PRAZO da tabela PROD_CREDITO.</summary>
        [XmlAttribute("unidade_prazo")]
        [CampoTabela("UNIDADE_PRAZO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> UnidadePrazo { get; set; }
        
        /// <summary>Campo VLR_TETO_MAX_LIM da tabela PROD_CREDITO.</summary>
        [XmlAttribute("vlr_teto_max_lim")]
        [CampoTabela("VLR_TETO_MAX_LIM", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrTetoMaxLim { get; set; }
        
        /// <summary>Campo VLR_TETO_MIN_LIM da tabela PROD_CREDITO.</summary>
        [XmlAttribute("vlr_teto_min_lim")]
        [CampoTabela("VLR_TETO_MIN_LIM", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrTetoMinLim { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DESCR_MICROFILME da tabela PROD_CREDITO.</summary>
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
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_PROD_CRED":
                        CodProdCred = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "TIPO_PROD_CRED":
                        TipoProdCred = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_LG":
                        CodLg = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "IND_INFORMA_PRAZO":
                        IndInformaPrazo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_OBRIGATORIO":
                        IndObrigatorio = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_PERMITIR_ZERO":
                        IndPermitirZero = Convert.ToString(campo.Conteudo).Trim();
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
                    case "PERC_RESERVA_PJ":
                        PercReservaPj = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PRAZO_PADRAO":
                        PrazoPadrao = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "QTD_MICROFILME":
                        QtdMicrofilme = Convert.ToInt16(campo.Conteudo);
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