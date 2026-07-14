using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela MENSAGEM da base de dados BLE.</summary>
    public class TOMensagem : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_MENSAGEM da tabela MENSAGEM.</summary>
        [XmlAttribute("cod_mensagem")]
        [CampoTabela("COD_MENSAGEM", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodMensagem { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DESCR_MENSAGEM da tabela MENSAGEM.</summary>
        [XmlAttribute("descr_mensagem")]
        [CampoTabela("DESCR_MENSAGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1000, Precisao = 255)]
        public CampoObrigatorio<string> DescrMensagem { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela MENSAGEM.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo COD_OPERADOR da tabela MENSAGEM.</summary>
        [XmlAttribute("cod_operador")]
        [CampoTabela("COD_OPERADOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodOperador { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DESCR_ARGUMENTO da tabela MENSAGEM.</summary>
        [XmlAttribute("descr_argumento")]
        [CampoTabela("DESCR_ARGUMENTO", TipoParametro = DbType.String, Tamanho = 300, Precisao = 255)]
        public CampoOpcional<string> DescrArgumento { get; set; }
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
                    case "COD_MENSAGEM":
                        CodMensagem = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DESCR_MENSAGEM":
                        DescrMensagem = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "COD_OPERADOR":
                        CodOperador = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DESCR_ARGUMENTO":
                        DescrArgumento = LerCampoOpcional<string>(campo);
                        if(DescrArgumento.TemConteudo)
                        {
                            DescrArgumento = DescrArgumento.LerConteudoOuPadrao().Trim();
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