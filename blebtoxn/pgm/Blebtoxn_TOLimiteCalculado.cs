using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIMITE_CALCULADO da base de dados BLE.</summary>
    public class TOLimiteCalculado : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_CALCULO_LG da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("dthr_calculo_lg")]
        [CampoTabela("DTHR_CALCULO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrCalculoLg { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo AGENCIA_OPERADOR da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("agencia_operador")]
        [CampoTabela("AGENCIA_OPERADOR", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgenciaOperador { get; set; }
        
        /// <summary>Campo CLASSIFIC_RISCO da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo CLASSIF_RISCO_MIX da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("classif_risco_mix")]
        [CampoTabela("CLASSIF_RISCO_MIX", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassifRiscoMix { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_OPERADOR da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("cod_operador")]
        [CampoTabela("COD_OPERADOR", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoObrigatorio<string> CodOperador { get; set; }
        
        /// <summary>Campo COD_PROCESSO da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("cod_processo")]
        [CampoTabela("COD_PROCESSO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodProcesso { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfil { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL_MIX da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("cod_tp_perfil_mix")]
        [CampoTabela("COD_TP_PERFIL_MIX", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfilMix { get; set; }
        
        /// <summary>Campo LG_CT_CALC da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("lg_ct_calc")]
        [CampoTabela("LG_CT_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtCalc { get; set; }
        
        /// <summary>Campo LG_CT_MAX_CALC da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("lg_ct_max_calc")]
        [CampoTabela("LG_CT_MAX_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtMaxCalc { get; set; }
        
        /// <summary>Campo LG_CT_MIN_CALC da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("lg_ct_min_calc")]
        [CampoTabela("LG_CT_MIN_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtMinCalc { get; set; }
        
        /// <summary>Campo LIMITE_GLOBAL_CALC da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("limite_global_calc")]
        [CampoTabela("LIMITE_GLOBAL_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteGlobalCalc { get; set; }
        
        /// <summary>Campo LIMITE_MAX_CALC da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("limite_max_calc")]
        [CampoTabela("LIMITE_MAX_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteMaxCalc { get; set; }
        
        /// <summary>Campo LIMITE_MIN_CALC da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("limite_min_calc")]
        [CampoTabela("LIMITE_MIN_CALC", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteMinCalc { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela LIMITE_CALCULADO.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<decimal> NcCliente { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIMITE_CALCULADO.</summary>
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
                    case "DTHR_CALCULO_LG":
                        DthrCalculoLg = Convert.ToDateTime(campo.Conteudo);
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
                    case "AGENCIA_OPERADOR":
                        AgenciaOperador = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CLASSIF_RISCO_MIX":
                        ClassifRiscoMix = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_OPERADOR":
                        CodOperador = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_PROCESSO":
                        CodProcesso = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL_MIX":
                        CodTpPerfilMix = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_CALC":
                        LgCtCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_MAX_CALC":
                        LgCtMaxCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_MIN_CALC":
                        LgCtMinCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_GLOBAL_CALC":
                        LimiteGlobalCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_MAX_CALC":
                        LimiteMaxCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_MIN_CALC":
                        LimiteMinCalc = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToDecimal(campo.Conteudo);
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