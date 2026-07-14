using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PARAMETROS_EXT da base de dados BLE.</summary>
    public class TOParametrosExt : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo SISTEMA da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("sistema")]
        [CampoTabela("SISTEMA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> Sistema { get; set; }
        
        /// <summary>Campo SEQ_SISTEMA da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("seq_sistema")]
        [CampoTabela("SEQ_SISTEMA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> SeqSistema { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo GRAVA_LOG_HTT da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("grava_log_htt")]
        [CampoTabela("GRAVA_LOG_HTT", TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoOpcional<string> GravaLogHtt { get; set; }
        
        /// <summary>Campo PROGRAMA da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("programa")]
        [CampoTabela("PROGRAMA", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> Programa { get; set; }
        
        /// <summary>Campo EXTENSAO da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("extensao")]
        [CampoTabela("EXTENSAO", TipoParametro = DbType.String, Tamanho = 5, Precisao = 5)]
        public CampoOpcional<string> Extensao { get; set; }
        
        /// <summary>Campo METODO da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("metodo")]
        [CampoTabela("METODO", TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoOpcional<string> Metodo { get; set; }
        
        /// <summary>Campo IND_STATUS da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("ind_status")]
        [CampoTabela("IND_STATUS", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndStatus { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PARAMETROS_EXT.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> UltAtualizacao { get; set; }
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
                    case "SISTEMA":
                        Sistema = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SEQ_SISTEMA":
                        SeqSistema = Convert.ToInt32(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    #endregion

                    #region Campos Opcionais
                    case "GRAVA_LOG_HTT":
                        GravaLogHtt = LerCampoOpcional<string>(campo);
                        if(GravaLogHtt.TemConteudo)
                        {
                            GravaLogHtt = GravaLogHtt.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PROGRAMA":
                        Programa = LerCampoOpcional<string>(campo);
                        if(Programa.TemConteudo)
                        {
                            Programa = Programa.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "EXTENSAO":
                        Extensao = LerCampoOpcional<string>(campo);
                        if(Extensao.TemConteudo)
                        {
                            Extensao = Extensao.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "METODO":
                        Metodo = LerCampoOpcional<string>(campo);
                        if(Metodo.TemConteudo)
                        {
                            Metodo = Metodo.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "IND_STATUS":
                        IndStatus = LerCampoOpcional<string>(campo);
                        if(IndStatus.TemConteudo)
                        {
                            IndStatus = IndStatus.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = LerCampoOpcional<DateTime>(campo);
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