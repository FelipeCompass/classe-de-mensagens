using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BTR_GRUPO da base de dados BLE.</summary>
    public class TOBtrGrupo : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_GRUPO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("cod_grupo")]
        [CampoTabela("COD_GRUPO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodGrupo { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CATEGORIA da tabela BTR_GRUPO.</summary>
        [XmlAttribute("categoria")]
        [CampoTabela("CATEGORIA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> Categoria { get; set; }
        
        /// <summary>Campo DATA_CRIACAO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("data_criacao")]
        [CampoTabela("DATA_CRIACAO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DataCriacao { get; set; }
        
        /// <summary>Campo DESC_GRUPO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("desc_grupo")]
        [CampoTabela("DESC_GRUPO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 128, Precisao = 128)]
        public CampoObrigatorio<string> DescGrupo { get; set; }
        
        /// <summary>Campo IND_EXCLUSAO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("ind_exclusao")]
        [CampoTabela("IND_EXCLUSAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExclusao { get; set; }
        
        /// <summary>Campo SIGLA_SISTEMA da tabela BTR_GRUPO.</summary>
        [XmlAttribute("sigla_sistema")]
        [CampoTabela("SIGLA_SISTEMA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SiglaSistema { get; set; }
        
        /// <summary>Campo TITULO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("titulo")]
        [CampoTabela("TITULO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoObrigatorio<string> Titulo { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo USU_ATUALIZACAO da tabela BTR_GRUPO.</summary>
        [XmlAttribute("usu_atualizacao")]
        [CampoTabela("USU_ATUALIZACAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> UsuAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_REFERENCIA da tabela BTR_GRUPO.</summary>
        [XmlAttribute("cod_referencia")]
        [CampoTabela("COD_REFERENCIA", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodReferencia { get; set; }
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
                    case "COD_GRUPO":
                        CodGrupo = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "CATEGORIA":
                        Categoria = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "DATA_CRIACAO":
                        DataCriacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "DESC_GRUPO":
                        DescGrupo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXCLUSAO":
                        IndExclusao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIGLA_SISTEMA":
                        SiglaSistema = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TITULO":
                        Titulo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "USU_ATUALIZACAO":
                        UsuAtualizacao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_REFERENCIA":
                        CodReferencia = LerCampoOpcional<short>(campo);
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