using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela DIVISAO_LIM_NEGOC da base de dados BLE.</summary>
    public class TODivisaoLimNegoc : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_NEGOCIACAO_LG da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("dthr_negociacao_lg")]
        [CampoTabela("DTHR_NEGOCIACAO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrNegociacaoLg { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PROD_CRED da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("tipo_prod_cred")]
        [CampoTabela("TIPO_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProdCred { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CLASSIFIC_RISCO da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_LG da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("cod_lg")]
        [CampoTabela("COD_LG", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodLg { get; set; }
        
        /// <summary>Campo LIMITE_CONTRATADO da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("limite_contratado")]
        [CampoTabela("LIMITE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteContratado { get; set; }
        
        /// <summary>Campo LIMITE_DEFERIDO da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("limite_deferido")]
        [CampoTabela("LIMITE_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteDeferido { get; set; }
        
        /// <summary>Campo LIMITE_DIVISAO_LG da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("limite_divisao_lg")]
        [CampoTabela("LIMITE_DIVISAO_LG", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteDivisaoLg { get; set; }
        
        /// <summary>Campo PERC_UTILIZ_DIV da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("perc_utiliz_div")]
        [CampoTabela("PERC_UTILIZ_DIV", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 7, Precisao = 7, Escala = 2)]
        public CampoObrigatorio<decimal> PercUtilizDiv { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo LG_CONTR_ORIGINAL da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("lg_contr_original")]
        [CampoTabela("LG_CONTR_ORIGINAL", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> LgContrOriginal { get; set; }
        
        /// <summary>Campo VLR_PMT_CONTRATO da tabela DIVISAO_LIM_NEGOC.</summary>
        [XmlAttribute("vlr_pmt_contrato")]
        [CampoTabela("VLR_PMT_CONTRATO", TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoOpcional<decimal> VlrPmtContrato { get; set; }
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
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_LG":
                        CodLg = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "LIMITE_CONTRATADO":
                        LimiteContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_DEFERIDO":
                        LimiteDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_DIVISAO_LG":
                        LimiteDivisaoLg = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "PERC_UTILIZ_DIV":
                        PercUtilizDiv = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "LG_CONTR_ORIGINAL":
                        LgContrOriginal = LerCampoOpcional<decimal>(campo);
                        break;
                    case "VLR_PMT_CONTRATO":
                        VlrPmtContrato = LerCampoOpcional<decimal>(campo);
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