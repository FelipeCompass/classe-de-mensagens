using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BUQ_PROC_EXEC_ATIV da base de dados BLE.</summary>
    public class TOBuqProcExecAtiv : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_PRODUTO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("cod_produto")]
        [CampoTabela("COD_PRODUTO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProduto { get; set; }
        
        /// <summary>Campo ID_PROC_EXECUCAO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("id_proc_execucao")]
        [CampoTabela("ID_PROC_EXECUCAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> IdProcExecucao { get; set; }
        
        /// <summary>Campo MNEM_ATIVIDADE da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("mnem_atividade")]
        [CampoTabela("MNEM_ATIVIDADE", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<string> MnemAtividade { get; set; }
        
        /// <summary>Campo MNEM_PROCESSO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("mnem_processo")]
        [CampoTabela("MNEM_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<string> MnemProcesso { get; set; }
        
        /// <summary>Campo NUM_ORD_ATIVIDADE da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("num_ord_atividade")]
        [CampoTabela("NUM_ORD_ATIVIDADE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NumOrdAtividade { get; set; }
        
        /// <summary>Campo SEQ_EXECUCAO_ATIV da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("seq_execucao_ativ")]
        [CampoTabela("SEQ_EXECUCAO_ATIV", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> SeqExecucaoAtiv { get; set; }
        
        /// <summary>Campo VERSAO_PROCESSO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("versao_processo")]
        [CampoTabela("VERSAO_PROCESSO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> VersaoProcesso { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo ULT_ATUALIZACAO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo CHAVE_COMPOSTA da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("chave_composta")]
        [CampoTabela("CHAVE_COMPOSTA", TipoParametro = DbType.String, Tamanho = 18, Precisao = 18)]
        public CampoOpcional<string> ChaveComposta { get; set; }
        
        /// <summary>Campo COD_RESPONSAVEL da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("cod_responsavel")]
        [CampoTabela("COD_RESPONSAVEL", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> CodResponsavel { get; set; }
        
        /// <summary>Campo DADOS_CONTEX_ATIV da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("dados_contex_ativ")]
        [CampoTabela("DADOS_CONTEX_ATIV", TipoParametro = DbType.String, Tamanho = 4000, Precisao = 255)]
        public CampoOpcional<string> DadosContexAtiv { get; set; }
        
        /// <summary>Campo DT_HR_FIM da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("dt_hr_fim")]
        [CampoTabela("DT_HR_FIM", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DtHrFim { get; set; }
        
        /// <summary>Campo DT_HR_INICIO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("dt_hr_inicio")]
        [CampoTabela("DT_HR_INICIO", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DtHrInicio { get; set; }
        
        /// <summary>Campo ESTADO da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("estado")]
        [CampoTabela("ESTADO", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> Estado { get; set; }
        
        /// <summary>Campo ID_NODO_ANTERIOR da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("id_nodo_anterior")]
        [CampoTabela("ID_NODO_ANTERIOR", TipoParametro = DbType.String, Tamanho = 40, Precisao = 40)]
        public CampoOpcional<string> IdNodoAnterior { get; set; }
        
        /// <summary>Campo MOTIVO_INSTANCIA da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("motivo_instancia")]
        [CampoTabela("MOTIVO_INSTANCIA", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> MotivoInstancia { get; set; }
        
        /// <summary>Campo SEQ_ATIV_ANTERIOR da tabela BUQ_PROC_EXEC_ATIV.</summary>
        [XmlAttribute("seq_ativ_anterior")]
        [CampoTabela("SEQ_ATIV_ANTERIOR", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> SeqAtivAnterior { get; set; }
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
                    case "MNEM_ATIVIDADE":
                        MnemAtividade = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "MNEM_PROCESSO":
                        MnemProcesso = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NUM_ORD_ATIVIDADE":
                        NumOrdAtividade = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SEQ_EXECUCAO_ATIV":
                        SeqExecucaoAtiv = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "VERSAO_PROCESSO":
                        VersaoProcesso = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "CHAVE_COMPOSTA":
                        ChaveComposta = LerCampoOpcional<string>(campo);
                        if(ChaveComposta.TemConteudo)
                        {
                            ChaveComposta = ChaveComposta.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_RESPONSAVEL":
                        CodResponsavel = LerCampoOpcional<string>(campo);
                        if(CodResponsavel.TemConteudo)
                        {
                            CodResponsavel = CodResponsavel.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "DADOS_CONTEX_ATIV":
                        DadosContexAtiv = LerCampoOpcional<string>(campo);
                        if(DadosContexAtiv.TemConteudo)
                        {
                            DadosContexAtiv = DadosContexAtiv.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "DT_HR_FIM":
                        DtHrFim = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "DT_HR_INICIO":
                        DtHrInicio = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "ESTADO":
                        Estado = LerCampoOpcional<string>(campo);
                        if(Estado.TemConteudo)
                        {
                            Estado = Estado.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ID_NODO_ANTERIOR":
                        IdNodoAnterior = LerCampoOpcional<string>(campo);
                        if(IdNodoAnterior.TemConteudo)
                        {
                            IdNodoAnterior = IdNodoAnterior.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "MOTIVO_INSTANCIA":
                        MotivoInstancia = LerCampoOpcional<string>(campo);
                        if(MotivoInstancia.TemConteudo)
                        {
                            MotivoInstancia = MotivoInstancia.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "SEQ_ATIV_ANTERIOR":
                        SeqAtivAnterior = LerCampoOpcional<int>(campo);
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