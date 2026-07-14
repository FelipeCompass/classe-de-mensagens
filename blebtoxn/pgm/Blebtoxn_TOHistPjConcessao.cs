using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_PJ_CONCESSAO da base de dados BLE.</summary>
    public class TOHistPjConcessao : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo IND_AVALISTA da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("ind_avalista")]
        [CampoTabela("IND_AVALISTA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndAvalista { get; set; }
        
        /// <summary>Campo IND_CORPORATIVO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("ind_corporativo")]
        [CampoTabela("IND_CORPORATIVO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndCorporativo { get; set; }
        
        /// <summary>Campo IND_GARANTIA da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("ind_garantia")]
        [CampoTabela("IND_GARANTIA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndGarantia { get; set; }
        
        /// <summary>Campo LC_FIDE_ANTERIOR da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_anterior")]
        [CampoTabela("LC_FIDE_ANTERIOR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideAnterior { get; set; }
        
        /// <summary>Campo LC_FIDE_CALC_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_calc_lider")]
        [CampoTabela("LC_FIDE_CALC_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideCalcLider { get; set; }
        
        /// <summary>Campo LC_FIDE_CONTRATADO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_contratado")]
        [CampoTabela("LC_FIDE_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideContratado { get; set; }
        
        /// <summary>Campo LC_FIDE_CONT_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_cont_lider")]
        [CampoTabela("LC_FIDE_CONT_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideContLider { get; set; }
        
        /// <summary>Campo LC_FIDE_DEFERIDO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_deferido")]
        [CampoTabela("LC_FIDE_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideDeferido { get; set; }
        
        /// <summary>Campo LC_FIDE_RES_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_res_lider")]
        [CampoTabela("LC_FIDE_RES_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideResLider { get; set; }
        
        /// <summary>Campo LC_FIDE_SOLICITADO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_fide_solicitado")]
        [CampoTabela("LC_FIDE_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideSolicitado { get; set; }
        
        /// <summary>Campo LC_REAL_ANTERIOR da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_anterior")]
        [CampoTabela("LC_REAL_ANTERIOR", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealAnterior { get; set; }
        
        /// <summary>Campo LC_REAL_CALC_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_calc_lider")]
        [CampoTabela("LC_REAL_CALC_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealCalcLider { get; set; }
        
        /// <summary>Campo LC_REAL_CONTRATADO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_contratado")]
        [CampoTabela("LC_REAL_CONTRATADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealContratado { get; set; }
        
        /// <summary>Campo LC_REAL_CONT_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_cont_lider")]
        [CampoTabela("LC_REAL_CONT_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealContLider { get; set; }
        
        /// <summary>Campo LC_REAL_DEFERIDO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_deferido")]
        [CampoTabela("LC_REAL_DEFERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealDeferido { get; set; }
        
        /// <summary>Campo LC_REAL_RES_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_res_lider")]
        [CampoTabela("LC_REAL_RES_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealResLider { get; set; }
        
        /// <summary>Campo LC_REAL_SOLICITADO da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_real_solicitado")]
        [CampoTabela("LC_REAL_SOLICITADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealSolicitado { get; set; }
        
        /// <summary>Campo LC_TOT_CALC_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_tot_calc_lider")]
        [CampoTabela("LC_TOT_CALC_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotCalcLider { get; set; }
        
        /// <summary>Campo LC_TOT_CONT_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_tot_cont_lider")]
        [CampoTabela("LC_TOT_CONT_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotContLider { get; set; }
        
        /// <summary>Campo LC_TOT_RES_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("lc_tot_res_lider")]
        [CampoTabela("LC_TOT_RES_LIDER", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotResLider { get; set; }
        
        /// <summary>Campo NC_CLIENTE_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("nc_cliente_lider")]
        [CampoTabela("NC_CLIENTE_LIDER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcClienteLider { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("num2_cliente_lider")]
        [CampoTabela("NUM2_CLIENTE_LIDER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2ClienteLider { get; set; }
        
        /// <summary>Campo NUM_CLIENTE_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("num_cliente_lider")]
        [CampoTabela("NUM_CLIENTE_LIDER", Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumClienteLider { get; set; }
        
        /// <summary>Campo TIPO_PESSOA_LIDER da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("tipo_pessoa_lider")]
        [CampoTabela("TIPO_PESSOA_LIDER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoaLider { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DTHR_SOLIC_ANT da tabela HIST_PJ_CONCESSAO.</summary>
        [XmlAttribute("dthr_solic_ant")]
        [CampoTabela("DTHR_SOLIC_ANT", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DthrSolicAnt { get; set; }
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
                    case "DTHR_SOLICITACAO":
                        DthrSolicitacao = Convert.ToDateTime(campo.Conteudo);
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
                    case "IND_AVALISTA":
                        IndAvalista = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_CORPORATIVO":
                        IndCorporativo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_GARANTIA":
                        IndGarantia = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "LC_FIDE_ANTERIOR":
                        LcFideAnterior = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_CALC_LIDER":
                        LcFideCalcLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_CONTRATADO":
                        LcFideContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_CONT_LIDER":
                        LcFideContLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_DEFERIDO":
                        LcFideDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_RES_LIDER":
                        LcFideResLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_FIDE_SOLICITADO":
                        LcFideSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_ANTERIOR":
                        LcRealAnterior = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CALC_LIDER":
                        LcRealCalcLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CONTRATADO":
                        LcRealContratado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CONT_LIDER":
                        LcRealContLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_DEFERIDO":
                        LcRealDeferido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_RES_LIDER":
                        LcRealResLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_SOLICITADO":
                        LcRealSolicitado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOT_CALC_LIDER":
                        LcTotCalcLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOT_CONT_LIDER":
                        LcTotContLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOT_RES_LIDER":
                        LcTotResLider = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "NC_CLIENTE_LIDER":
                        NcClienteLider = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE_LIDER":
                        Num2ClienteLider = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE_LIDER":
                        NumClienteLider = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA_LIDER":
                        TipoPessoaLider = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DTHR_SOLIC_ANT":
                        DthrSolicAnt = LerCampoOpcional<DateTime>(campo);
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