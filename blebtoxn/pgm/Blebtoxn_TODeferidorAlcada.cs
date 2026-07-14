using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela DEFERIDOR_ALCADA da base de dados BLE.</summary>
    public class TODeferidorAlcada : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_ALCADA da tabela DEFERIDOR_ALCADA.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcada { get; set; }
        
        /// <summary>Campo COD_DEFERIDOR da tabela DEFERIDOR_ALCADA.</summary>
        [XmlAttribute("cod_deferidor")]
        [CampoTabela("COD_DEFERIDOR", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodDeferidor { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo IND_AUSENCIA da tabela DEFERIDOR_ALCADA.</summary>
        [XmlAttribute("ind_ausencia")]
        [CampoTabela("IND_AUSENCIA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAusencia { get; set; }
        
        /// <summary>Campo IND_PESSOA da tabela DEFERIDOR_ALCADA.</summary>
        [XmlAttribute("ind_pessoa")]
        [CampoTabela("IND_PESSOA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPessoa { get; set; }
        
        /// <summary>Campo IND_VOTO_MINERVA da tabela DEFERIDOR_ALCADA.</summary>
        [XmlAttribute("ind_voto_minerva")]
        [CampoTabela("IND_VOTO_MINERVA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndVotoMinerva { get; set; }
        
        /// <summary>Campo QTDE_AVALIACOES da tabela DEFERIDOR_ALCADA.</summary>
        [XmlAttribute("qtde_avaliacoes")]
        [CampoTabela("QTDE_AVALIACOES", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> QtdeAvaliacoes { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela DEFERIDOR_ALCADA.</summary>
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
                    case "COD_ALCADA":
                        CodAlcada = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_DEFERIDOR":
                        CodDeferidor = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "IND_AUSENCIA":
                        IndAusencia = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_PESSOA":
                        IndPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_VOTO_MINERVA":
                        IndVotoMinerva = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "QTDE_AVALIACOES":
                        QtdeAvaliacoes = Convert.ToInt16(campo.Conteudo);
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