using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PRODUTO_LIM_NEGOC da base de dados BLE.</summary>
    public class TOProdutoLimNegoc : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DTHR_NEGOCIACAO_LG da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("dthr_negociacao_lg")]
        [CampoTabela("DTHR_NEGOCIACAO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrNegociacaoLg { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_LG da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo IND_STATUS_BYA da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ind_status_bya")]
        [CampoTabela("IND_STATUS_BYA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndStatusBya { get; set; }
        
        /// <summary>Campo LIMITE_CONTRATADO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("limite_contratado")]
        [CampoTabela("LIMITE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteContratado { get; set; }
        
        /// <summary>Campo LIMITE_DEFERIDO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("limite_deferido")]
        [CampoTabela("LIMITE_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteDeferido { get; set; }
        
        /// <summary>Campo LIMITE_PROD_CRED da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("limite_prod_cred")]
        [CampoTabela("LIMITE_PROD_CRED", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteProdCred { get; set; }
        
        /// <summary>Campo PERC_UTILIZ_DISTR da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("perc_utiliz_distr")]
        [CampoTabela("PERC_UTILIZ_DISTR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercUtilizDistr { get; set; }
        
        /// <summary>Campo SIT_PRODUTO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("sit_produto")]
        [CampoTabela("SIT_PRODUTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitProduto { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo VLR_CONTRATADO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_contratado")]
        [CampoTabela("VLR_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrContratado { get; set; }
        
        /// <summary>Campo VLR_DEFERIDO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_deferido")]
        [CampoTabela("VLR_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrDeferido { get; set; }
        
        /// <summary>Campo VLR_NEGOCIADO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_negociado")]
        [CampoTabela("VLR_NEGOCIADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrNegociado { get; set; }
        
        /// <summary>Campo VLR_REGISTRADO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_registrado")]
        [CampoTabela("VLR_REGISTRADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrRegistrado { get; set; }
        
        /// <summary>Campo VLR_UTILIZADO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_utilizado")]
        [CampoTabela("VLR_UTILIZADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> VlrUtilizado { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_ENCERRAMENTO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_encerramento")]
        [CampoTabela("COD_ENCERRAMENTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodEncerramento { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ENC da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_operador_enc")]
        [CampoTabela("COD_OPERADOR_ENC", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorEnc { get; set; }
        
        /// <summary>Campo COD_PLANO_TARIFA da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_plano_tarifa")]
        [CampoTabela("COD_PLANO_TARIFA", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CodPlanoTarifa { get; set; }
        
        /// <summary>Campo DIA_VCTO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("dia_vcto")]
        [CampoTabela("DIA_VCTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> DiaVcto { get; set; }
        
        /// <summary>Campo DT_ENCERRAMENTO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("dt_encerramento")]
        [CampoTabela("DT_ENCERRAMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtEncerramento { get; set; }
        
        /// <summary>Campo ECT_PRODUTO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ect_produto")]
        [CampoTabela("ECT_PRODUTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EctProduto { get; set; }
        
        /// <summary>Campo ID_OPERACAO_BJU da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("id_operacao_bju")]
        [CampoTabela("ID_OPERACAO_BJU", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> IdOperacaoBju { get; set; }
        
        /// <summary>Campo IND_LIMITE_CANAL da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ind_limite_canal")]
        [CampoTabela("IND_LIMITE_CANAL", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndLimiteCanal { get; set; }
        
        /// <summary>Campo IND_VALOR_BPV da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ind_valor_bpv")]
        [CampoTabela("IND_VALOR_BPV", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndValorBpv { get; set; }
        
        /// <summary>Campo LG_CONTR_ORIGINAL da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("lg_contr_original")]
        [CampoTabela("LG_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgContrOriginal { get; set; }
        
        /// <summary>Campo PERC_AMORT_NEGOC da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("perc_amort_negoc")]
        [CampoTabela("PERC_AMORT_NEGOC", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercAmortNegoc { get; set; }
        
        /// <summary>Campo PRAZO_NEGOC da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("prazo_negoc")]
        [CampoTabela("PRAZO_NEGOC", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> PrazoNegoc { get; set; }
        
        /// <summary>Campo TAXA_NEGOC da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("taxa_negoc")]
        [CampoTabela("TAXA_NEGOC", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> TaxaNegoc { get; set; }
        
        /// <summary>Campo UNIDADE_NEGOC da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("unidade_negoc")]
        [CampoTabela("UNIDADE_NEGOC", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> UnidadeNegoc { get; set; }
        
        /// <summary>Campo VLR_CONTR_ORIGINAL da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_contr_original")]
        [CampoTabela("VLR_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> VlrContrOriginal { get; set; }
        
        /// <summary>Campo IND_AUTORIZA_BXF da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ind_autoriza_bxf")]
        [CampoTabela("IND_AUTORIZA_BXF", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndAutorizaBxf { get; set; }
        
        /// <summary>Campo IND_VALIDA_SALDO da tabela PRODUTO_LIM_NEGOC.</summary>
        [XmlAttribute("ind_valida_saldo")]
        [CampoTabela("IND_VALIDA_SALDO", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndValidaSaldo { get; set; }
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
                    case "TIPO_PROD_CRED":
                        TipoProdCred = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_LG":
                        CodLg = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "IND_STATUS_BYA":
                        IndStatusBya = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LIMITE_CONTRATADO":
                        LimiteContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_DEFERIDO":
                        LimiteDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_PROD_CRED":
                        LimiteProdCred = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_UTILIZ_DISTR":
                        PercUtilizDistr = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "SIT_PRODUTO":
                        SitProduto = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "VLR_CONTRATADO":
                        VlrContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_DEFERIDO":
                        VlrDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_NEGOCIADO":
                        VlrNegociado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_REGISTRADO":
                        VlrRegistrado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "VLR_UTILIZADO":
                        VlrUtilizado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_ENCERRAMENTO":
                        CodEncerramento = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_OPERADOR_ENC":
                        CodOperadorEnc = LerCampoOpcional<string>(campo);
                        if(CodOperadorEnc.TemConteudo)
                        {
                            CodOperadorEnc = CodOperadorEnc.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_PLANO_TARIFA":
                        CodPlanoTarifa = LerCampoOpcional<int>(campo);
                        break;
                    case "DIA_VCTO":
                        DiaVcto = LerCampoOpcional<short>(campo);
                        break;
                    case "DT_ENCERRAMENTO":
                        DtEncerramento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ECT_PRODUTO":
                        EctProduto = LerCampoOpcional<short>(campo);
                        break;
                    case "ID_OPERACAO_BJU":
                        IdOperacaoBju = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "IND_LIMITE_CANAL":
                        IndLimiteCanal = LerCampoOpcional<string>(campo);
                        if(IndLimiteCanal.TemConteudo)
                        {
                            IndLimiteCanal = IndLimiteCanal.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "IND_VALOR_BPV":
                        IndValorBpv = LerCampoOpcional<string>(campo);
                        if(IndValorBpv.TemConteudo)
                        {
                            IndValorBpv = IndValorBpv.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "LG_CONTR_ORIGINAL":
                        LgContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PERC_AMORT_NEGOC":
                        PercAmortNegoc = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PRAZO_NEGOC":
                        PrazoNegoc = LerCampoOpcional<short>(campo);
                        break;
                    case "TAXA_NEGOC":
                        TaxaNegoc = LerCampoOpcional<decimal>(campo);
                        break;
                    case "UNIDADE_NEGOC":
                        UnidadeNegoc = LerCampoOpcional<string>(campo);
                        if(UnidadeNegoc.TemConteudo)
                        {
                            UnidadeNegoc = UnidadeNegoc.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "VLR_CONTR_ORIGINAL":
                        VlrContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "IND_AUTORIZA_BXF":
                        IndAutorizaBxf = LerCampoOpcional<string>(campo);
                        if(IndAutorizaBxf.TemConteudo)
                        {
                            IndAutorizaBxf = IndAutorizaBxf.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "IND_VALIDA_SALDO":
                        IndValidaSaldo = LerCampoOpcional<string>(campo);
                        if(IndValidaSaldo.TemConteudo)
                        {
                            IndValidaSaldo = IndValidaSaldo.LerConteudoOuPadrao().Trim();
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