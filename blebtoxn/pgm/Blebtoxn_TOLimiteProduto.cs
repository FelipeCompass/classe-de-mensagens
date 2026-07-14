using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIMITE_PRODUTO da base de dados BLE.</summary>
    public class TOLimiteProduto : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_CONTA_BIB da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("cod_conta_bib")]
        [CampoTabela("COD_CONTA_BIB", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaBib { get; set; }
        
        /// <summary>Campo ID_CONTRATO_BJP da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("id_contrato_bjp")]
        [CampoTabela("ID_CONTRATO_BJP", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> IdContratoBjp { get; set; }
        
        /// <summary>Campo LC_FIDE_CONTRATADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("lc_fide_contratado")]
        [CampoTabela("LC_FIDE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideContratado { get; set; }
        
        /// <summary>Campo LC_FIDE_DEFERIDO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("lc_fide_deferido")]
        [CampoTabela("LC_FIDE_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideDeferido { get; set; }
        
        /// <summary>Campo LC_FIDE_SOLICITADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("lc_fide_solicitado")]
        [CampoTabela("LC_FIDE_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideSolicitado { get; set; }
        
        /// <summary>Campo PZ_CALCULADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("pz_calculado")]
        [CampoTabela("PZ_CALCULADO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PzCalculado { get; set; }
        
        /// <summary>Campo PZ_CONTRATADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("pz_contratado")]
        [CampoTabela("PZ_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PzContratado { get; set; }
        
        /// <summary>Campo PZ_DEFERIDO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("pz_deferido")]
        [CampoTabela("PZ_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PzDeferido { get; set; }
        
        /// <summary>Campo PZ_SOLICITADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("pz_solicitado")]
        [CampoTabela("PZ_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> PzSolicitado { get; set; }
        
        /// <summary>Campo SIT_PRODUTO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("sit_produto")]
        [CampoTabela("SIT_PRODUTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitProduto { get; set; }
        
        /// <summary>Campo TX_CALCULADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("tx_calculado")]
        [CampoTabela("TX_CALCULADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 10)]
        public CampoObrigatorio<decimal> TxCalculado { get; set; }
        
        /// <summary>Campo TX_CONTRATADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("tx_contratado")]
        [CampoTabela("TX_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 10)]
        public CampoObrigatorio<decimal> TxContratado { get; set; }
        
        /// <summary>Campo TX_DEFERIDO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("tx_deferido")]
        [CampoTabela("TX_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 10)]
        public CampoObrigatorio<decimal> TxDeferido { get; set; }
        
        /// <summary>Campo TX_SOLICITADO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("tx_solicitado")]
        [CampoTabela("TX_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 10)]
        public CampoObrigatorio<decimal> TxSolicitado { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_ENCERRAMENTO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("cod_encerramento")]
        [CampoTabela("COD_ENCERRAMENTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodEncerramento { get; set; }
        
        /// <summary>Campo COD_OPERADOR_ENC da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("cod_operador_enc")]
        [CampoTabela("COD_OPERADOR_ENC", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodOperadorEnc { get; set; }
        
        /// <summary>Campo COD_PLANO_TARIFA da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("cod_plano_tarifa")]
        [CampoTabela("COD_PLANO_TARIFA", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> CodPlanoTarifa { get; set; }
        
        /// <summary>Campo DTHR_SOLIC_TX da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("dthr_solic_tx")]
        [CampoTabela("DTHR_SOLIC_TX", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrSolicTx { get; set; }
        
        /// <summary>Campo DT_ENCERRAMENTO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("dt_encerramento")]
        [CampoTabela("DT_ENCERRAMENTO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtEncerramento { get; set; }
        
        /// <summary>Campo ECT_PRODUTO da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("ect_produto")]
        [CampoTabela("ECT_PRODUTO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> EctProduto { get; set; }
        
        /// <summary>Campo ID_OPERACAO_BJU da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("id_operacao_bju")]
        [CampoTabela("ID_OPERACAO_BJU", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> IdOperacaoBju { get; set; }
        
        /// <summary>Campo PERC_CDI da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("perc_cdi")]
        [CampoTabela("PERC_CDI", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> PercCdi { get; set; }
        
        /// <summary>Campo PERC_RESERVA da tabela LIMITE_PRODUTO.</summary>
        [XmlAttribute("perc_reserva")]
        [CampoTabela("PERC_RESERVA", TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoOpcional<decimal> PercReserva { get; set; }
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
                    case "COD_CONTA_BIB":
                        CodContaBib = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ID_CONTRATO_BJP":
                        IdContratoBjp = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LC_FIDE_CONTRATADO":
                        LcFideContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_DEFERIDO":
                        LcFideDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_SOLICITADO":
                        LcFideSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PZ_CALCULADO":
                        PzCalculado = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "PZ_CONTRATADO":
                        PzContratado = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "PZ_DEFERIDO":
                        PzDeferido = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "PZ_SOLICITADO":
                        PzSolicitado = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SIT_PRODUTO":
                        SitProduto = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TX_CALCULADO":
                        TxCalculado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "TX_CONTRATADO":
                        TxContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "TX_DEFERIDO":
                        TxDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "TX_SOLICITADO":
                        TxSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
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
                    case "DTHR_SOLIC_TX":
                        DthrSolicTx = LerCampoOpcional<DateTime>(campo);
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
                    case "PERC_CDI":
                        PercCdi = LerCampoOpcional<short>(campo);
                        break;
                    case "PERC_RESERVA":
                        PercReserva = LerCampoOpcional<decimal>(campo);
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