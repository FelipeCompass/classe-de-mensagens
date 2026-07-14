using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela CONTROLE_CLIENTE da base de dados BLE.</summary>
    public class TOControleCliente : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo NUM2_CLIENTE da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DTHR_PRI_CONCESSAO da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("dthr_pri_concessao")]
        [CampoTabela("DTHR_PRI_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrPriConcessao { get; set; }
        
        /// <summary>Campo IND_POSSUI_HIST da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("ind_possui_hist")]
        [CampoTabela("IND_POSSUI_HIST", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPossuiHist { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcCliente { get; set; }
        
        /// <summary>Campo TIPO_PRI_CONCESSAO da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("tipo_pri_concessao")]
        [CampoTabela("TIPO_PRI_CONCESSAO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPriConcessao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo C1M_APP da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("c1m_app")]
        [CampoTabela("C1M_APP", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> C1mApp { get; set; }
        
        /// <summary>Campo CARTAO_CREDITO_APP da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("cartao_credito_app")]
        [CampoTabela("CARTAO_CREDITO_APP", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> CartaoCreditoApp { get; set; }
        
        /// <summary>Campo LIMITE_CONTA_APP da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("limite_conta_app")]
        [CampoTabela("LIMITE_CONTA_APP", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> LimiteContaApp { get; set; }
        
        /// <summary>Campo PMT_APP da tabela CONTROLE_CLIENTE.</summary>
        [XmlAttribute("pmt_app")]
        [CampoTabela("PMT_APP", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> PmtApp { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela CONTROLE_CLIENTE.</summary>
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
                    case "DTHR_PRI_CONCESSAO":
                        DthrPriConcessao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "IND_POSSUI_HIST":
                        IndPossuiHist = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_PRI_CONCESSAO":
                        TipoPriConcessao = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "C1M_APP":
                        C1mApp = LerCampoOpcional<string>(campo);
                        if(C1mApp.TemConteudo)
                        {
                            C1mApp = C1mApp.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CARTAO_CREDITO_APP":
                        CartaoCreditoApp = LerCampoOpcional<string>(campo);
                        if(CartaoCreditoApp.TemConteudo)
                        {
                            CartaoCreditoApp = CartaoCreditoApp.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "LIMITE_CONTA_APP":
                        LimiteContaApp = LerCampoOpcional<string>(campo);
                        if(LimiteContaApp.TemConteudo)
                        {
                            LimiteContaApp = LimiteContaApp.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PMT_APP":
                        PmtApp = LerCampoOpcional<string>(campo);
                        if(PmtApp.TemConteudo)
                        {
                            PmtApp = PmtApp.LerConteudoOuPadrao().Trim();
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