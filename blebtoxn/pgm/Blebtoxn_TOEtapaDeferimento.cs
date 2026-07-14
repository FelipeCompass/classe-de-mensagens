using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela ETAPA_DEFERIMENTO da base de dados BLE.</summary>
    public class TOEtapaDeferimento : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_ALCADA da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcada { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo SEQ_ETAPA_DEFER da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("seq_etapa_defer")]
        [CampoTabela("SEQ_ETAPA_DEFER", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> SeqEtapaDefer { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DATA_INICIO_ETAPA da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("data_inicio_etapa")]
        [CampoTabela("DATA_INICIO_ETAPA", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<DateTime> DataInicioEtapa { get; set; }
        
        /// <summary>Campo TIPO_COMITE_REAL da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_comite_real")]
        [CampoTabela("TIPO_COMITE_REAL", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoComiteReal { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DATA_FIM_ETAPA da tabela ETAPA_DEFERIMENTO.</summary>
        [XmlAttribute("data_fim_etapa")]
        [CampoTabela("DATA_FIM_ETAPA", TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<DateTime> DataFimEtapa { get; set; }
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
                    case "DTHR_SOLICITACAO":
                        DthrSolicitacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE":
                        Num2Cliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE":
                        NumCliente = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "SEQ_ETAPA_DEFER":
                        SeqEtapaDefer = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DATA_INICIO_ETAPA":
                        DataInicioEtapa = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "TIPO_COMITE_REAL":
                        TipoComiteReal = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DATA_FIM_ETAPA":
                        DataFimEtapa = LerCampoOpcional<DateTime>(campo);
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