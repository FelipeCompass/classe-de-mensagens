using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela TIPO_COMITE da base de dados BLE.</summary>
    public class TOTipoComite : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo TIPO_COMITE da tabela TIPO_COMITE.</summary>
        [XmlAttribute("tipo_comite")]
        [CampoTabela("TIPO_COMITE", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoComite { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DESCR_TIPO_COMITE da tabela TIPO_COMITE.</summary>
        [XmlAttribute("descr_tipo_comite")]
        [CampoTabela("DESCR_TIPO_COMITE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrTipoComite { get; set; }
        
        /// <summary>Campo IND_COMITE_UNICO da tabela TIPO_COMITE.</summary>
        [XmlAttribute("ind_comite_unico")]
        [CampoTabela("IND_COMITE_UNICO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndComiteUnico { get; set; }
        
        /// <summary>Campo NIVEL_ALCADA da tabela TIPO_COMITE.</summary>
        [XmlAttribute("nivel_alcada")]
        [CampoTabela("NIVEL_ALCADA", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NivelAlcada { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela TIPO_COMITE.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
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
                    case "TIPO_COMITE":
                        TipoComite = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DESCR_TIPO_COMITE":
                        DescrTipoComite = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_COMITE_UNICO":
                        IndComiteUnico = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NIVEL_ALCADA":
                        NivelAlcada = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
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