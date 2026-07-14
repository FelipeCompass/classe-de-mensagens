using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela TIPO_ENCERRAMENTO da base de dados BLE.</summary>
    public class TOTipoEncerramento : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_ENCERRAMENTO da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("cod_encerramento")]
        [CampoTabela("COD_ENCERRAMENTO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodEncerramento { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_PROD_CRED da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("cod_prod_cred")]
        [CampoTabela("COD_PROD_CRED", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProdCred { get; set; }
        
        /// <summary>Campo DESCR_ENCERRAMENTO da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("descr_encerramento")]
        [CampoTabela("DESCR_ENCERRAMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrEncerramento { get; set; }
        
        /// <summary>Campo IND_EXIBIR_OPER da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("ind_exibir_oper")]
        [CampoTabela("IND_EXIBIR_OPER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExibirOper { get; set; }
        
        /// <summary>Campo IND_PESSOA da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("ind_pessoa")]
        [CampoTabela("IND_PESSOA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPessoa { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DT_DESATIVACAO da tabela TIPO_ENCERRAMENTO.</summary>
        [XmlAttribute("dt_desativacao")]
        [CampoTabela("DT_DESATIVACAO", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DtDesativacao { get; set; }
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
                    case "COD_ENCERRAMENTO":
                        CodEncerramento = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_PROD_CRED":
                        CodProdCred = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "DESCR_ENCERRAMENTO":
                        DescrEncerramento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIBIR_OPER":
                        IndExibirOper = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_PESSOA":
                        IndPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DT_DESATIVACAO":
                        DtDesativacao = LerCampoOpcional<DateTime>(campo);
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