using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela AVALISTA_PRODUTO da base de dados BLE.</summary>
    public class TOAvalistaProduto : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROD_CRED da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_AVALISTA da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("num2_avalista")]
        [CampoTabela("NUM2_AVALISTA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Avalista { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_AVALISTA da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("num_avalista")]
        [CampoTabela("NUM_AVALISTA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumAvalista { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo TIPO_PESS_AVALISTA da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("tipo_pess_avalista")]
        [CampoTabela("TIPO_PESS_AVALISTA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessAvalista { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo IND_AVAL_FIADOR da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("ind_aval_fiador")]
        [CampoTabela("IND_AVAL_FIADOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAvalFiador { get; set; }
        
        /// <summary>Campo NC_AVALISTA da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("nc_avalista")]
        [CampoTabela("NC_AVALISTA", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcAvalista { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo NC_CONJUGE da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("nc_conjuge")]
        [CampoTabela("NC_CONJUGE", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> NcConjuge { get; set; }
        
        /// <summary>Campo NUM_CONJUGE da tabela AVALISTA_PRODUTO.</summary>
        [XmlAttribute("num_conjuge")]
        [CampoTabela("NUM_CONJUGE", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> NumConjuge { get; set; }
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
                    case "NUM2_AVALISTA":
                        Num2Avalista = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE":
                        Num2Cliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_AVALISTA":
                        NumAvalista = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE":
                        NumCliente = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PESS_AVALISTA":
                        TipoPessAvalista = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "IND_AVAL_FIADOR":
                        IndAvalFiador = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NC_AVALISTA":
                        NcAvalista = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "NC_CONJUGE":
                        NcConjuge = LerCampoOpcional<short>(campo);
                        break;
                    case "NUM_CONJUGE":
                        NumConjuge = LerCampoOpcional<int>(campo);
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