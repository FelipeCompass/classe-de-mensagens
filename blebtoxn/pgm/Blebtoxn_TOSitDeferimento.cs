using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela SIT_DEFERIMENTO da base de dados BLE.</summary>
    public class TOSitDeferimento : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo SIT_DEFERIMENTO da tabela SIT_DEFERIMENTO.</summary>
        [XmlAttribute("sit_deferimento")]
        [CampoTabela("SIT_DEFERIMENTO", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitDeferimento { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DESCR_AGRUP_BI da tabela SIT_DEFERIMENTO.</summary>
        [XmlAttribute("descr_agrup_bi")]
        [CampoTabela("DESCR_AGRUP_BI", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrAgrupBi { get; set; }
        
        /// <summary>Campo DESCR_SIT_DEFER da tabela SIT_DEFERIMENTO.</summary>
        [XmlAttribute("descr_sit_defer")]
        [CampoTabela("DESCR_SIT_DEFER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrSitDefer { get; set; }
        
        /// <summary>Campo IND_ATIVO da tabela SIT_DEFERIMENTO.</summary>
        [XmlAttribute("ind_ativo")]
        [CampoTabela("IND_ATIVO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAtivo { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela SIT_DEFERIMENTO.</summary>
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
                    case "SIT_DEFERIMENTO":
                        SitDeferimento = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DESCR_AGRUP_BI":
                        DescrAgrupBi = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "DESCR_SIT_DEFER":
                        DescrSitDefer = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_ATIVO":
                        IndAtivo = Convert.ToString(campo.Conteudo).Trim();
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