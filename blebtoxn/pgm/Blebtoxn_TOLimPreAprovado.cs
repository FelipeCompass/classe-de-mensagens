using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIM_PRE_APROVADO da base de dados BLE.</summary>
    public class TOLimPreAprovado : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DT_CALCULO_LG_PRE da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("dt_calculo_lg_pre")]
        [CampoTabela("DT_CALCULO_LG_PRE", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<DateTime> DtCalculoLgPre { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo AGENCIA_CADASTRO da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("agencia_cadastro")]
        [CampoTabela("AGENCIA_CADASTRO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgenciaCadastro { get; set; }
        
        /// <summary>Campo CLASSIFIC_RISCO da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo CLASSIF_RISCO_MIX da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("classif_risco_mix")]
        [CampoTabela("CLASSIF_RISCO_MIX", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassifRiscoMix { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfil { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL_MIX da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("cod_tp_perfil_mix")]
        [CampoTabela("COD_TP_PERFIL_MIX", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfilMix { get; set; }
        
        /// <summary>Campo LG_CT_SUGERIDO da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("lg_ct_sugerido")]
        [CampoTabela("LG_CT_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgCtSugerido { get; set; }
        
        /// <summary>Campo LG_SUGERIDO da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("lg_sugerido")]
        [CampoTabela("LG_SUGERIDO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LgSugerido { get; set; }
        
        /// <summary>Campo NC_CLIENTE da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("nc_cliente")]
        [CampoTabela("NC_CLIENTE", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcCliente { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo DT_HR_CALC_RISCO da tabela LIM_PRE_APROVADO.</summary>
        [XmlAttribute("dt_hr_calc_risco")]
        [CampoTabela("DT_HR_CALC_RISCO", TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoOpcional<DateTime> DtHrCalcRisco { get; set; }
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
                    case "DT_CALCULO_LG_PRE":
                        DtCalculoLgPre = Convert.ToDateTime(campo.Conteudo);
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
                    case "AGENCIA_CADASTRO":
                        AgenciaCadastro = Convert.ToInt16(campo.Conteudo);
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
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL_MIX":
                        CodTpPerfilMix = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_CT_SUGERIDO":
                        LgCtSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LG_SUGERIDO":
                        LgSugerido = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "NC_CLIENTE":
                        NcCliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "DT_HR_CALC_RISCO":
                        DtHrCalcRisco = LerCampoOpcional<DateTime>(campo);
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