using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela VOTO_DEFERIDOR da base de dados BLE.</summary>
    public class TOVotoDeferidor : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_ALCADA da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcada { get; set; }
        
        /// <summary>Campo COD_DEFERIDOR da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("cod_deferidor")]
        [CampoTabela("COD_DEFERIDOR", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodDeferidor { get; set; }
        
        /// <summary>Campo DTHR_NEGOCIACAO_LG da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("dthr_negociacao_lg")]
        [CampoTabela("DTHR_NEGOCIACAO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrNegociacaoLg { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DATA_VOTO da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("data_voto")]
        [CampoTabela("DATA_VOTO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<DateTime> DataVoto { get; set; }
        
        /// <summary>Campo IND_VOTO_MINERVA da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("ind_voto_minerva")]
        [CampoTabela("IND_VOTO_MINERVA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndVotoMinerva { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        
        /// <summary>Campo VOTO_DEFERIDOR da tabela VOTO_DEFERIDOR.</summary>
        [XmlAttribute("voto_deferidor")]
        [CampoTabela("VOTO_DEFERIDOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> VotoDeferidor { get; set; }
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
                    case "DTHR_NEGOCIACAO_LG":
                        DthrNegociacaoLg = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE":
                        Num2Cliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE":
                        NumCliente = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DATA_VOTO":
                        DataVoto = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "IND_VOTO_MINERVA":
                        IndVotoMinerva = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "VOTO_DEFERIDOR":
                        VotoDeferidor = Convert.ToString(campo.Conteudo).Trim();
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