using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BTR_OCORRENCIA da base de dados BLE.</summary>
    public class TOBtrOcorrencia : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DATA_HORA_OCOR da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("data_hora_ocor")]
        [CampoTabela("DATA_HORA_OCOR", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DataHoraOcor { get; set; }
        
        /// <summary>Campo PARTICAO_MES da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("particao_mes")]
        [CampoTabela("PARTICAO_MES", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ParticaoMes { get; set; }
        
        /// <summary>Campo SEQ da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("seq")]
        [CampoTabela("SEQ", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> Seq { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo CHAVE_GRUPO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("chave_grupo")]
        [CampoTabela("CHAVE_GRUPO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoObrigatorio<string> ChaveGrupo { get; set; }
        
        /// <summary>Campo COD_GRUPO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("cod_grupo")]
        [CampoTabela("COD_GRUPO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodGrupo { get; set; }
        
        /// <summary>Campo COD_OCORRENCIA da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("cod_ocorrencia")]
        [CampoTabela("COD_OCORRENCIA", Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> CodOcorrencia { get; set; }
        
        /// <summary>Campo ID_BASE_DADOS da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("id_base_dados")]
        [CampoTabela("ID_BASE_DADOS", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> IdBaseDados { get; set; }
        
        /// <summary>Campo MAQUINA_CLIENTE da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("maquina_cliente")]
        [CampoTabela("MAQUINA_CLIENTE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 40, Precisao = 40)]
        public CampoObrigatorio<string> MaquinaCliente { get; set; }
        
        /// <summary>Campo MAQUINA_ORIGEM da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("maquina_origem")]
        [CampoTabela("MAQUINA_ORIGEM", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoObrigatorio<string> MaquinaOrigem { get; set; }
        
        /// <summary>Campo PERFIL_ACESSO_USU da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("perfil_acesso_usu")]
        [CampoTabela("PERFIL_ACESSO_USU", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> PerfilAcessoUsu { get; set; }
        
        /// <summary>Campo PRODUTO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("produto")]
        [CampoTabela("PRODUTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 16, Precisao = 16)]
        public CampoObrigatorio<string> Produto { get; set; }
        
        /// <summary>Campo PROGRAMA da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("programa")]
        [CampoTabela("PROGRAMA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> Programa { get; set; }
        
        /// <summary>Campo SIGLA_SISTEMA da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("sigla_sistema")]
        [CampoTabela("SIGLA_SISTEMA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SiglaSistema { get; set; }
        
        /// <summary>Campo TIPO_EQUIPAMENTO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("tipo_equipamento")]
        [CampoTabela("TIPO_EQUIPAMENTO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoEquipamento { get; set; }
        
        /// <summary>Campo TIPO_OPERACAO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("tipo_operacao")]
        [CampoTabela("TIPO_OPERACAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoOperacao { get; set; }
        
        /// <summary>Campo TIPO_PROCESSO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("tipo_processo")]
        [CampoTabela("TIPO_PROCESSO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoProcesso { get; set; }
        
        /// <summary>Campo USUARIO_BD da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("usuario_bd")]
        [CampoTabela("USUARIO_BD", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> UsuarioBd { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_REFERENCIA da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("cod_referencia")]
        [CampoTabela("COD_REFERENCIA", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodReferencia { get; set; }
        
        /// <summary>Campo CONTEUDO_ANTERIOR da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("conteudo_anterior")]
        [CampoTabela("CONTEUDO_ANTERIOR", TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoOpcional<string> ConteudoAnterior { get; set; }
        
        /// <summary>Campo CONTEUDO_ATUAL da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("conteudo_atual")]
        [CampoTabela("CONTEUDO_ATUAL", TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoOpcional<string> ConteudoAtual { get; set; }
        
        /// <summary>Campo ID_ENTRADA_REDE da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("id_entrada_rede")]
        [CampoTabela("ID_ENTRADA_REDE", TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoOpcional<string> IdEntradaRede { get; set; }
        
        /// <summary>Campo ID_PROCESSO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("id_processo")]
        [CampoTabela("ID_PROCESSO", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> IdProcesso { get; set; }
        
        /// <summary>Campo MNEMONICO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("mnemonico")]
        [CampoTabela("MNEMONICO", TipoParametro = DbType.String, Tamanho = 4, Precisao = 4)]
        public CampoOpcional<string> Mnemonico { get; set; }
        
        /// <summary>Campo NIVEL_ACESSO_USU da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("nivel_acesso_usu")]
        [CampoTabela("NIVEL_ACESSO_USU", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> NivelAcessoUsu { get; set; }
        
        /// <summary>Campo PROCESSO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("processo")]
        [CampoTabela("PROCESSO", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> Processo { get; set; }
        
        /// <summary>Campo PROGRAMA_ORIGEM da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("programa_origem")]
        [CampoTabela("PROGRAMA_ORIGEM", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> ProgramaOrigem { get; set; }
        
        /// <summary>Campo REFERENCIA da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("referencia")]
        [CampoTabela("REFERENCIA", TipoParametro = DbType.String, Tamanho = 30, Precisao = 30)]
        public CampoOpcional<string> Referencia { get; set; }
        
        /// <summary>Campo TRANSACAO da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("transacao")]
        [CampoTabela("TRANSACAO", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> Transacao { get; set; }
        
        /// <summary>Campo USUARIO_ORIGEM da tabela BTR_OCORRENCIA.</summary>
        [XmlAttribute("usuario_origem")]
        [CampoTabela("USUARIO_ORIGEM", TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoOpcional<string> UsuarioOrigem { get; set; }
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
                    case "DATA_HORA_OCOR":
                        DataHoraOcor = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "PARTICAO_MES":
                        ParticaoMes = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SEQ":
                        Seq = Convert.ToInt32(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "CHAVE_GRUPO":
                        ChaveGrupo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_GRUPO":
                        CodGrupo = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_OCORRENCIA":
                        CodOcorrencia = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "ID_BASE_DADOS":
                        IdBaseDados = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "MAQUINA_CLIENTE":
                        MaquinaCliente = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "MAQUINA_ORIGEM":
                        MaquinaOrigem = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "PERFIL_ACESSO_USU":
                        PerfilAcessoUsu = Convert.ToString(campo.Conteudo).Trim();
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
                    case "TIPO_OPERACAO":
                        TipoOperacao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TIPO_PROCESSO":
                        TipoProcesso = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "USUARIO_BD":
                        UsuarioBd = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_REFERENCIA":
                        CodReferencia = LerCampoOpcional<short>(campo);
                        break;
                    case "CONTEUDO_ANTERIOR":
                        ConteudoAnterior = LerCampoOpcional<string>(campo);
                        if(ConteudoAnterior.TemConteudo)
                        {
                            ConteudoAnterior = ConteudoAnterior.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CONTEUDO_ATUAL":
                        ConteudoAtual = LerCampoOpcional<string>(campo);
                        if(ConteudoAtual.TemConteudo)
                        {
                            ConteudoAtual = ConteudoAtual.LerConteudoOuPadrao().Trim();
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
                    case "NIVEL_ACESSO_USU":
                        NivelAcessoUsu = LerCampoOpcional<string>(campo);
                        if(NivelAcessoUsu.TemConteudo)
                        {
                            NivelAcessoUsu = NivelAcessoUsu.LerConteudoOuPadrao().Trim();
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