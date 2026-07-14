using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela DADOS_CONTEXTO da base de dados BLE.</summary>
    public class TODadosContexto : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_CLIENTE da tabela DADOS_CONTEXTO.</summary>
        [XmlAttribute("cod_cliente")]
        [CampoTabela("COD_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 11, Precisao = 11)]
        public CampoObrigatorio<decimal> CodCliente { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CONTEUDO da tabela DADOS_CONTEXTO.</summary>
        [XmlAttribute("conteudo")]
        [CampoTabela("CONTEUDO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 10000, Precisao = 255)]
        public CampoObrigatorio<string> Conteudo { get; set; }
        
        /// <summary>Campo INCLUIU_BUQ da tabela DADOS_CONTEXTO.</summary>
        [XmlAttribute("incluiu_buq")]
        [CampoTabela("INCLUIU_BUQ", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IncluiuBuq { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela DADOS_CONTEXTO.</summary>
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
                    case "COD_CLIENTE":
                        CodCliente = Convert.ToDecimal(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "CONTEUDO":
                        Conteudo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "INCLUIU_BUQ":
                        IncluiuBuq = Convert.ToString(campo.Conteudo).Trim();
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