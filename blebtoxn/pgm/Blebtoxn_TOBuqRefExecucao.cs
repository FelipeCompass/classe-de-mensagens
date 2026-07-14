using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BUQ_REF_EXECUCAO da base de dados BLE.</summary>
    public class TOBuqRefExecucao : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PRODUTO da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("cod_produto")]
        [CampoTabela("COD_PRODUTO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProduto { get; set; }
        
        /// <summary>Campo COD_REFERENCIA da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("cod_referencia")]
        [CampoTabela("COD_REFERENCIA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodReferencia { get; set; }
        
        /// <summary>Campo ID_PROC_EXECUCAO da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("id_proc_execucao")]
        [CampoTabela("ID_PROC_EXECUCAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> IdProcExecucao { get; set; }
        
        /// <summary>Campo MNEM_PROCESSO da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("mnem_processo")]
        [CampoTabela("MNEM_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<string> MnemProcesso { get; set; }
        
        /// <summary>Campo VERSAO_PROCESSO da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("versao_processo")]
        [CampoTabela("VERSAO_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> VersaoProcesso { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CHAVE_REFERENCIA da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("chave_referencia")]
        [CampoTabela("CHAVE_REFERENCIA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> ChaveReferencia { get; set; }
        
        /// <summary>Campo ORDEM da tabela BUQ_REF_EXECUCAO.</summary>
        [XmlAttribute("ordem")]
        [CampoTabela("ORDEM", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Ordem { get; set; }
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
                    case "COD_PRODUTO":
                        CodProduto = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_REFERENCIA":
                        CodReferencia = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ID_PROC_EXECUCAO":
                        IdProcExecucao = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "MNEM_PROCESSO":
                        MnemProcesso = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "VERSAO_PROCESSO":
                        VersaoProcesso = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "CHAVE_REFERENCIA":
                        ChaveReferencia = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ORDEM":
                        Ordem = Convert.ToInt16(campo.Conteudo);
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