using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela APP_PEDIDO_ENCERRA da base de dados BLE.</summary>
    public class TOAppPedidoEncerra : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_CLIENTE da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cod_cliente")]
        [CampoTabela("COD_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 14, Precisao = 14)]
        public CampoObrigatorio<decimal> CodCliente { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_STATUS da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cod_status")]
        [CampoTabela("COD_STATUS", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodStatus { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo CPF_SOLICITANTE da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cpf_solicitante")]
        [CampoTabela("CPF_SOLICITANTE", TipoParametro = DbType.Decimal, Tamanho = 14, Precisao = 14)]
        public CampoOpcional<decimal> CpfSolicitante { get; set; }
        
        /// <summary>Campo PRAZO_CONJUNTA da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("prazo_conjunta")]
        [CampoTabela("PRAZO_CONJUNTA", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> PrazoConjunta { get; set; }
        
        /// <summary>Campo CP01 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp01")]
        [CampoTabela("CP01", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp01 { get; set; }
        
        /// <summary>Campo CP010 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp010")]
        [CampoTabela("CP010", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp010 { get; set; }
        
        /// <summary>Campo CP02 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp02")]
        [CampoTabela("CP02", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp02 { get; set; }
        
        /// <summary>Campo CP03 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp03")]
        [CampoTabela("CP03", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp03 { get; set; }
        
        /// <summary>Campo CP04 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp04")]
        [CampoTabela("CP04", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp04 { get; set; }
        
        /// <summary>Campo CP05 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp05")]
        [CampoTabela("CP05", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp05 { get; set; }
        
        /// <summary>Campo CP06 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp06")]
        [CampoTabela("CP06", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp06 { get; set; }
        
        /// <summary>Campo CP07 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp07")]
        [CampoTabela("CP07", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp07 { get; set; }
        
        /// <summary>Campo CP08 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp08")]
        [CampoTabela("CP08", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp08 { get; set; }
        
        /// <summary>Campo CP09 da tabela APP_PEDIDO_ENCERRA.</summary>
        [XmlAttribute("cp09")]
        [CampoTabela("CP09", TipoParametro = DbType.String, Tamanho = 255, Precisao = 255)]
        public CampoOpcional<string> Cp09 { get; set; }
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
                    case "COD_CLIENTE":
                        CodCliente = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "DTHR_SOLICITACAO":
                        DthrSolicitacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_STATUS":
                        CodStatus = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "CPF_SOLICITANTE":
                        CpfSolicitante = LerCampoOpcional<decimal>(campo);
                        break;
                    case "PRAZO_CONJUNTA":
                        PrazoConjunta = LerCampoOpcional<DateTime>(campo);
                        break;
                    case "CP01":
                        Cp01 = LerCampoOpcional<string>(campo);
                        if(Cp01.TemConteudo)
                        {
                            Cp01 = Cp01.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP010":
                        Cp010 = LerCampoOpcional<string>(campo);
                        if(Cp010.TemConteudo)
                        {
                            Cp010 = Cp010.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP02":
                        Cp02 = LerCampoOpcional<string>(campo);
                        if(Cp02.TemConteudo)
                        {
                            Cp02 = Cp02.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP03":
                        Cp03 = LerCampoOpcional<string>(campo);
                        if(Cp03.TemConteudo)
                        {
                            Cp03 = Cp03.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP04":
                        Cp04 = LerCampoOpcional<string>(campo);
                        if(Cp04.TemConteudo)
                        {
                            Cp04 = Cp04.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP05":
                        Cp05 = LerCampoOpcional<string>(campo);
                        if(Cp05.TemConteudo)
                        {
                            Cp05 = Cp05.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP06":
                        Cp06 = LerCampoOpcional<string>(campo);
                        if(Cp06.TemConteudo)
                        {
                            Cp06 = Cp06.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP07":
                        Cp07 = LerCampoOpcional<string>(campo);
                        if(Cp07.TemConteudo)
                        {
                            Cp07 = Cp07.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP08":
                        Cp08 = LerCampoOpcional<string>(campo);
                        if(Cp08.TemConteudo)
                        {
                            Cp08 = Cp08.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "CP09":
                        Cp09 = LerCampoOpcional<string>(campo);
                        if(Cp09.TemConteudo)
                        {
                            Cp09 = Cp09.LerConteudoOuPadrao().Trim();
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