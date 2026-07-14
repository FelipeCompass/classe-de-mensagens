using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BTR_LOG_EVENTO da base de dados BLE.</summary>
    public class TOBtrLogEvento : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DATA_HORA_MENSAGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("data_hora_mensagem")]
        [CampoTabela("DATA_HORA_MENSAGEM", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DataHoraMensagem { get; set; }
        
        /// <summary>Campo PARTICAO_MES da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("particao_mes")]
        [CampoTabela("PARTICAO_MES", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ParticaoMes { get; set; }
        
        /// <summary>Campo SEQ da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("seq")]
        [CampoTabela("SEQ", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> Seq { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CLASSE_CONTEXTO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("classe_contexto")]
        [CampoTabela("CLASSE_CONTEXTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<string> ClasseContexto { get; set; }
        
        /// <summary>Campo COD_MENSAGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("cod_mensagem")]
        [CampoTabela("COD_MENSAGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoObrigatorio<string> CodMensagem { get; set; }
        
        /// <summary>Campo ID_BASE_DADOS da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("id_base_dados")]
        [CampoTabela("ID_BASE_DADOS", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> IdBaseDados { get; set; }
        
        /// <summary>Campo IND_BAIXA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("ind_baixa")]
        [CampoTabela("IND_BAIXA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndBaixa { get; set; }
        
        /// <summary>Campo MAQUINA_CLIENTE da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("maquina_cliente")]
        [CampoTabela("MAQUINA_CLIENTE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 40, Precisao = 40)]
        public CampoObrigatorio<string> MaquinaCliente { get; set; }
        
        /// <summary>Campo MAQUINA_ORIGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("maquina_origem")]
        [CampoTabela("MAQUINA_ORIGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoObrigatorio<string> MaquinaOrigem { get; set; }
        
        /// <summary>Campo NIVEL_MENSAGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("nivel_mensagem")]
        [CampoTabela("NIVEL_MENSAGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<string> NivelMensagem { get; set; }
        
        /// <summary>Campo PRODUTO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("produto")]
        [CampoTabela("PRODUTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 16, Precisao = 16)]
        public CampoObrigatorio<string> Produto { get; set; }
        
        /// <summary>Campo PROGRAMA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("programa")]
        [CampoTabela("PROGRAMA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> Programa { get; set; }
        
        /// <summary>Campo SIGLA_SISTEMA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("sigla_sistema")]
        [CampoTabela("SIGLA_SISTEMA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SiglaSistema { get; set; }
        
        /// <summary>Campo TIPO_EQUIPAMENTO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("tipo_equipamento")]
        [CampoTabela("TIPO_EQUIPAMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoEquipamento { get; set; }
        
        /// <summary>Campo TIPO_PROCESSO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("tipo_processo")]
        [CampoTabela("TIPO_PROCESSO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProcesso { get; set; }
        
        /// <summary>Campo USUARIO_BD da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("usuario_bd")]
        [CampoTabela("USUARIO_BD", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> UsuarioBd { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo CHAVE_GRUPO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("chave_grupo")]
        [CampoTabela("CHAVE_GRUPO", TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoOpcional<string> ChaveGrupo { get; set; }
        
        /// <summary>Campo CLASSE_SISTEMA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("classe_sistema")]
        [CampoTabela("CLASSE_SISTEMA", TipoParametro = DbType.String, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<string> ClasseSistema { get; set; }
        
        /// <summary>Campo COD_ERRO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("cod_erro")]
        [CampoTabela("COD_ERRO", TipoParametro = DbType.String, Tamanho = 5, Precisao = 5)]
        public CampoOpcional<string> CodErro { get; set; }
        
        /// <summary>Campo COD_GRUPO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("cod_grupo")]
        [CampoTabela("COD_GRUPO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodGrupo { get; set; }
        
        /// <summary>Campo COD_REFERENCIA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("cod_referencia")]
        [CampoTabela("COD_REFERENCIA", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodReferencia { get; set; }
        
        /// <summary>Campo COMPL_MENSAGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("compl_mensagem")]
        [CampoTabela("COMPL_MENSAGEM", TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoOpcional<string> ComplMensagem { get; set; }
        
        /// <summary>Campo ID_ENTRADA_REDE da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("id_entrada_rede")]
        [CampoTabela("ID_ENTRADA_REDE", TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoOpcional<string> IdEntradaRede { get; set; }
        
        /// <summary>Campo ID_PROCESSO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("id_processo")]
        [CampoTabela("ID_PROCESSO", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> IdProcesso { get; set; }
        
        /// <summary>Campo MNEMONICO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("mnemonico")]
        [CampoTabela("MNEMONICO", TipoParametro = DbType.String, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<string> Mnemonico { get; set; }
        
        /// <summary>Campo ORDEM_SERVICO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("ordem_servico")]
        [CampoTabela("ORDEM_SERVICO", TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<int> OrdemServico { get; set; }
        
        /// <summary>Campo PONTO_PROGRAMA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("ponto_programa")]
        [CampoTabela("PONTO_PROGRAMA", TipoParametro = DbType.String, Tamanho = 10, Precisao = 10)]
        public CampoOpcional<string> PontoPrograma { get; set; }
        
        /// <summary>Campo PROCESSO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("processo")]
        [CampoTabela("PROCESSO", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> Processo { get; set; }
        
        /// <summary>Campo PROGRAMA_ORIGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("programa_origem")]
        [CampoTabela("PROGRAMA_ORIGEM", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> ProgramaOrigem { get; set; }
        
        /// <summary>Campo REFERENCIA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("referencia")]
        [CampoTabela("REFERENCIA", TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoOpcional<string> Referencia { get; set; }
        
        /// <summary>Campo SISTEMA_ORIGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("sistema_origem")]
        [CampoTabela("SISTEMA_ORIGEM", TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoOpcional<string> SistemaOrigem { get; set; }
        
        /// <summary>Campo TRANSACAO da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("transacao")]
        [CampoTabela("TRANSACAO", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> Transacao { get; set; }
        
        /// <summary>Campo USUARIO_ORIGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("usuario_origem")]
        [CampoTabela("USUARIO_ORIGEM", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> UsuarioOrigem { get; set; }
        
        /// <summary>Campo VERSAO_ORIGEM da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("versao_origem")]
        [CampoTabela("VERSAO_ORIGEM", TipoParametro = DbType.String, Tamanho = 14, Precisao = 14)]
        public CampoOpcional<string> VersaoOrigem { get; set; }
        
        /// <summary>Campo VERSAO_PROGRAMA da tabela BTR_LOG_EVENTO.</summary>
        [XmlAttribute("versao_programa")]
        [CampoTabela("VERSAO_PROGRAMA", TipoParametro = DbType.String, Tamanho = 14, Precisao = 14)]
        public CampoOpcional<string> VersaoPrograma { get; set; }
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
                    case "DATA_HORA_MENSAGEM":
                        DataHoraMensagem = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "PARTICAO_MES":
                        ParticaoMes = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SEQ":
                        Seq = Convert.ToInt32(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "CLASSE_CONTEXTO":
                        ClasseContexto = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_MENSAGEM":
                        CodMensagem = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ID_BASE_DADOS":
                        IdBaseDados = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_BAIXA":
                        IndBaixa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "MAQUINA_CLIENTE":
                        MaquinaCliente = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "MAQUINA_ORIGEM":
                        MaquinaOrigem = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NIVEL_MENSAGEM":
                        NivelMensagem = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "PRODUTO":
                        Produto = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "PROGRAMA":
                        Programa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "SIGLA_SISTEMA":
                        SiglaSistema = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_EQUIPAMENTO":
                        TipoEquipamento = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROCESSO":
                        TipoProcesso = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "USUARIO_BD":
                        UsuarioBd = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "CHAVE_GRUPO":
                        ChaveGrupo = LerCampoOpcional<string>(campo);
                        if(ChaveGrupo.TemConteudo)
                        {
                            ChaveGrupo = ChaveGrupo.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CLASSE_SISTEMA":
                        ClasseSistema = LerCampoOpcional<string>(campo);
                        if(ClasseSistema.TemConteudo)
                        {
                            ClasseSistema = ClasseSistema.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_ERRO":
                        CodErro = LerCampoOpcional<string>(campo);
                        if(CodErro.TemConteudo)
                        {
                            CodErro = CodErro.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_GRUPO":
                        CodGrupo = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_REFERENCIA":
                        CodReferencia = LerCampoOpcional<short>(campo);
                        break;
                    case "COMPL_MENSAGEM":
                        ComplMensagem = LerCampoOpcional<string>(campo);
                        if(ComplMensagem.TemConteudo)
                        {
                            ComplMensagem = ComplMensagem.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ID_ENTRADA_REDE":
                        IdEntradaRede = LerCampoOpcional<string>(campo);
                        if(IdEntradaRede.TemConteudo)
                        {
                            IdEntradaRede = IdEntradaRede.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ID_PROCESSO":
                        IdProcesso = LerCampoOpcional<string>(campo);
                        if(IdProcesso.TemConteudo)
                        {
                            IdProcesso = IdProcesso.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "MNEMONICO":
                        Mnemonico = LerCampoOpcional<string>(campo);
                        if(Mnemonico.TemConteudo)
                        {
                            Mnemonico = Mnemonico.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "ORDEM_SERVICO":
                        OrdemServico = LerCampoOpcional<int>(campo);
                        break;
                    case "PONTO_PROGRAMA":
                        PontoPrograma = LerCampoOpcional<string>(campo);
                        if(PontoPrograma.TemConteudo)
                        {
                            PontoPrograma = PontoPrograma.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PROCESSO":
                        Processo = LerCampoOpcional<string>(campo);
                        if(Processo.TemConteudo)
                        {
                            Processo = Processo.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PROGRAMA_ORIGEM":
                        ProgramaOrigem = LerCampoOpcional<string>(campo);
                        if(ProgramaOrigem.TemConteudo)
                        {
                            ProgramaOrigem = ProgramaOrigem.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "REFERENCIA":
                        Referencia = LerCampoOpcional<string>(campo);
                        if(Referencia.TemConteudo)
                        {
                            Referencia = Referencia.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "SISTEMA_ORIGEM":
                        SistemaOrigem = LerCampoOpcional<string>(campo);
                        if(SistemaOrigem.TemConteudo)
                        {
                            SistemaOrigem = SistemaOrigem.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "TRANSACAO":
                        Transacao = LerCampoOpcional<string>(campo);
                        if(Transacao.TemConteudo)
                        {
                            Transacao = Transacao.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "USUARIO_ORIGEM":
                        UsuarioOrigem = LerCampoOpcional<string>(campo);
                        if(UsuarioOrigem.TemConteudo)
                        {
                            UsuarioOrigem = UsuarioOrigem.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "VERSAO_ORIGEM":
                        VersaoOrigem = LerCampoOpcional<string>(campo);
                        if(VersaoOrigem.TemConteudo)
                        {
                            VersaoOrigem = VersaoOrigem.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "VERSAO_PROGRAMA":
                        VersaoPrograma = LerCampoOpcional<string>(campo);
                        if(VersaoPrograma.TemConteudo)
                        {
                            VersaoPrograma = VersaoPrograma.LerConteudoOuPadrao().Trim();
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