using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PROCESSO_CALCULO da base de dados BLE.</summary>
    public class TOProcessoCalculo : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PROCESSO da tabela PROCESSO_CALCULO.</summary>
        [XmlAttribute("cod_processo")]
        [CampoTabela("COD_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProcesso { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DESCR_PROCESSO da tabela PROCESSO_CALCULO.</summary>
        [XmlAttribute("descr_processo")]
        [CampoTabela("DESCR_PROCESSO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrProcesso { get; set; }
        
        /// <summary>Campo TIPO_PROCESSO da tabela PROCESSO_CALCULO.</summary>
        [XmlAttribute("tipo_processo")]
        [CampoTabela("TIPO_PROCESSO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProcesso { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PROCESSO_CALCULO.</summary>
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
                    case "COD_PROCESSO":
                        CodProcesso = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DESCR_PROCESSO":
                        DescrProcesso = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROCESSO":
                        TipoProcesso = Convert.ToString(campo.Conteudo).Trim();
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