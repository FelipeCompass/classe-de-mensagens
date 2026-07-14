using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela APP_PARAMETROS da base de dados BLE.</summary>
    public class TOAppParametros : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo CODIGO da tabela APP_PARAMETROS.</summary>
        [XmlAttribute("codigo")]
        [CampoTabela("CODIGO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Codigo { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo NOME da tabela APP_PARAMETROS.</summary>
        [XmlAttribute("nome")]
        [CampoTabela("NOME", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> Nome { get; set; }
        
        /// <summary>Campo VALOR da tabela APP_PARAMETROS.</summary>
        [XmlAttribute("valor")]
        [CampoTabela("VALOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1500, Precisao = 255)]
        public CampoObrigatorio<string> Valor { get; set; }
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
                    case "CODIGO":
                        Codigo = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "NOME":
                        Nome = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "VALOR":
                        Valor = Convert.ToString(campo.Conteudo).Trim();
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