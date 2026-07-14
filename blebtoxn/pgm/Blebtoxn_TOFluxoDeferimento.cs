using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela FLUXO_DEFERIMENTO da base de dados BLE.</summary>
    public class TOFluxoDeferimento : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo SEQ_ETAPA_DEFER da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("seq_etapa_defer")]
        [CampoTabela("SEQ_ETAPA_DEFER", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> SeqEtapaDefer { get; set; }
        
        /// <summary>Campo TIPO_COMITE_REAL da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_comite_real")]
        [CampoTabela("TIPO_COMITE_REAL", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoComiteReal { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo IND_EXECUTA_ETAPA da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("ind_executa_etapa")]
        [CampoTabela("IND_EXECUTA_ETAPA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExecutaEtapa { get; set; }
        
        /// <summary>Campo QTDE_VOTO_PARECER da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("qtde_voto_parecer")]
        [CampoTabela("QTDE_VOTO_PARECER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> QtdeVotoParecer { get; set; }
        
        /// <summary>Campo SIT_DEFERIMENTO da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("sit_deferimento")]
        [CampoTabela("SIT_DEFERIMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> SitDeferimento { get; set; }
        
        /// <summary>Campo TIPO_APURACAO da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_apuracao")]
        [CampoTabela("TIPO_APURACAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoApuracao { get; set; }
        
        /// <summary>Campo TIPO_COMITE_ETAPA da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_comite_etapa")]
        [CampoTabela("TIPO_COMITE_ETAPA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoComiteEtapa { get; set; }
        
        /// <summary>Campo TIPO_VOTACAO da tabela FLUXO_DEFERIMENTO.</summary>
        [XmlAttribute("tipo_votacao")]
        [CampoTabela("TIPO_VOTACAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoVotacao { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela FLUXO_DEFERIMENTO.</summary>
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
                    case "SEQ_ETAPA_DEFER":
                        SeqEtapaDefer = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_COMITE_REAL":
                        TipoComiteReal = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "IND_EXECUTA_ETAPA":
                        IndExecutaEtapa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "QTDE_VOTO_PARECER":
                        QtdeVotoParecer = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SIT_DEFERIMENTO":
                        SitDeferimento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_APURACAO":
                        TipoApuracao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_COMITE_ETAPA":
                        TipoComiteEtapa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_VOTACAO":
                        TipoVotacao = Convert.ToString(campo.Conteudo).Trim();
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