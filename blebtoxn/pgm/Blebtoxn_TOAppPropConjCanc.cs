using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela APP_PROP_CONJ_CANC da base de dados BLE.</summary>
    public class TOAppPropConjCanc : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo ID_CONTRATO da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("id_contrato")]
        [CampoTabela("ID_CONTRATO", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> IdContrato { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_SOLICITANTE da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("cod_solicitante")]
        [CampoTabela("COD_SOLICITANTE", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 14, Precisao = 14)]
        public CampoObrigatorio<decimal> CodSolicitante { get; set; }
        
        /// <summary>Campo COD_OUTRO_TITULAR da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("cod_outro_titular")]
        [CampoTabela("COD_OUTRO_TITULAR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 14, Precisao = 14)]
        public CampoObrigatorio<decimal> CodOutroTitular { get; set; }
        
        /// <summary>Campo DATA_SOLICITACAO da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("data_solicitacao")]
        [CampoTabela("DATA_SOLICITACAO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DataSolicitacao { get; set; }
        
        /// <summary>Campo DATA_CANCELAMENTO da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("data_cancelamento")]
        [CampoTabela("DATA_CANCELAMENTO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DataCancelamento { get; set; }
        
        /// <summary>Campo COD_AGENCIA da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("cod_agencia")]
        [CampoTabela("COD_AGENCIA", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<decimal> CodAgencia { get; set; }
        
        /// <summary>Campo COD_ESPECIE da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("cod_especie")]
        [CampoTabela("COD_ESPECIE", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<decimal> CodEspecie { get; set; }
        
        /// <summary>Campo COD_CONTA da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("cod_conta")]
        [CampoTabela("COD_CONTA", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<decimal> CodConta { get; set; }
        
        /// <summary>Campo TIT_SOLICITANTE da tabela APP_PROP_CONJ_CANC.</summary>
        [XmlAttribute("tit_solicitante")]
        [CampoTabela("TIT_SOLICITANTE", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<decimal> TitSolicitante { get; set; }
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
                    case "ID_CONTRATO":
                        IdContrato = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_SOLICITANTE":
                        CodSolicitante = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_OUTRO_TITULAR":
                        CodOutroTitular = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "DATA_SOLICITACAO":
                        DataSolicitacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "DATA_CANCELAMENTO":
                        DataCancelamento = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "COD_AGENCIA":
                        CodAgencia = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_ESPECIE":
                        CodEspecie = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_CONTA":
                        CodConta = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "TIT_SOLICITANTE":
                        TitSolicitante = Convert.ToDecimal(campo.Conteudo);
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