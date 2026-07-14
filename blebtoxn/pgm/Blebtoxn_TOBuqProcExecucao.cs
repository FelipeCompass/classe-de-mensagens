using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BUQ_PROC_EXECUCAO da base de dados BLE.</summary>
    public class TOBuqProcExecucao : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PRODUTO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("cod_produto")]
        [CampoTabela("COD_PRODUTO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProduto { get; set; }
        
        /// <summary>Campo ID_PROC_EXECUCAO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("id_proc_execucao")]
        [CampoTabela("ID_PROC_EXECUCAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> IdProcExecucao { get; set; }
        
        /// <summary>Campo MNEM_PROCESSO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("mnem_processo")]
        [CampoTabela("MNEM_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<string> MnemProcesso { get; set; }
        
        /// <summary>Campo VERSAO_PROCESSO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("versao_processo")]
        [CampoTabela("VERSAO_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> VersaoProcesso { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_RESP_INCLUSAO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("cod_resp_inclusao")]
        [CampoTabela("COD_RESP_INCLUSAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodRespInclusao { get; set; }
        
        /// <summary>Campo DT_HR_INCLUSAO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("dt_hr_inclusao")]
        [CampoTabela("DT_HR_INCLUSAO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DtHrInclusao { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_RESP_CANC da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("cod_resp_canc")]
        [CampoTabela("COD_RESP_CANC", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> CodRespCanc { get; set; }
        
        /// <summary>Campo DADOS_CONTEX_PROC da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("dados_contex_proc")]
        [CampoTabela("DADOS_CONTEX_PROC", TipoParametro = DbType.String, Tamanho = 4000, Precisao = 255)]
        public CampoOpcional<string> DadosContexProc { get; set; }
        
        /// <summary>Campo DT_HR_CANCELAMENTO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("dt_hr_cancelamento")]
        [CampoTabela("DT_HR_CANCELAMENTO", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DtHrCancelamento { get; set; }
        
        /// <summary>Campo DT_HR_CONCLUSAO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("dt_hr_conclusao")]
        [CampoTabela("DT_HR_CONCLUSAO", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DtHrConclusao { get; set; }
        
        /// <summary>Campo ESTADO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("estado")]
        [CampoTabela("ESTADO", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> Estado { get; set; }
        
        /// <summary>Campo ID_LOCAL_EXECUCAO da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("id_local_execucao")]
        [CampoTabela("ID_LOCAL_EXECUCAO", TipoParametro = DbType.String, Tamanho = 14, Precisao = 14)]
        public CampoOpcional<string> IdLocalExecucao { get; set; }
        
        /// <summary>Campo REFERENCIA da tabela BUQ_PROC_EXECUCAO.</summary>
        [XmlAttribute("referencia")]
        [CampoTabela("REFERENCIA", TipoParametro = DbType.String, Tamanho = 100, Precisao = 100)]
        public CampoOpcional<string> Referencia { get; set; }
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
                    case "COD_PRODUTO":
                        CodProduto = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ID_PROC_EXECUCAO":
                        IdProcExecucao = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "MNEM_PROCESSO":
                        MnemProcesso = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "VERSAO_PROCESSO":
                        VersaoProcesso = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_RESP_INCLUSAO":
                        CodRespInclusao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "DT_HR_INCLUSAO":
                        DtHrInclusao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_RESP_CANC":
                        CodRespCanc = LerCampoOpcional<string>(campo);
                        if(CodRespCanc.TemConteudo)
                        {
                            CodRespCanc = CodRespCanc.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "DADOS_CONTEX_PROC":
                        DadosContexProc = LerCampoOpcional<string>(campo);
                        if(DadosContexProc.TemConteudo)
                        {
                            DadosContexProc = DadosContexProc.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "DT_HR_CANCELAMENTO":
                        DtHrCancelamento = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_HR_CONCLUSAO":
                        DtHrConclusao = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ESTADO":
                        Estado = LerCampoOpcional<string>(campo);
                        if(Estado.TemConteudo)
                        {
                            Estado = Estado.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ID_LOCAL_EXECUCAO":
                        IdLocalExecucao = LerCampoOpcional<string>(campo);
                        if(IdLocalExecucao.TemConteudo)
                        {
                            IdLocalExecucao = IdLocalExecucao.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "REFERENCIA":
                        Referencia = LerCampoOpcional<string>(campo);
                        if(Referencia.TemConteudo)
                        {
                            Referencia = Referencia.LerConteudoOuPadrao().Trim();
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