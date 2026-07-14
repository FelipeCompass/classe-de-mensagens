using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIMITE_LIDER da base de dados BLE.</summary>
    public class TOLimiteLider : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo NUM_CLIENTE_LIDER da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("num_cliente_lider")]
        [CampoTabela("NUM_CLIENTE_LIDER", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumClienteLider { get; set; }
        
        /// <summary>Campo TIPO_PESSOA_LIDER da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("tipo_pessoa_lider")]
        [CampoTabela("TIPO_PESSOA_LIDER", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoaLider { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_PERFIL_LIDER da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("cod_perfil_lider")]
        [CampoTabela("COD_PERFIL_LIDER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodPerfilLider { get; set; }
        
        /// <summary>Campo COD_RISCO_LIDER da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("cod_risco_lider")]
        [CampoTabela("COD_RISCO_LIDER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodRiscoLider { get; set; }
        
        /// <summary>Campo DTHR_CALC_ULT_LC da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("dthr_calc_ult_lc")]
        [CampoTabela("DTHR_CALC_ULT_LC", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrCalcUltLc { get; set; }
        
        /// <summary>Campo DT_VENCIMENTO_LC da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("dt_vencimento_lc")]
        [CampoTabela("DT_VENCIMENTO_LC", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<DateTime> DtVencimentoLc { get; set; }
        
        /// <summary>Campo LC_FIDE_CALCULADO da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("lc_fide_calculado")]
        [CampoTabela("LC_FIDE_CALCULADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcFideCalculado { get; set; }
        
        /// <summary>Campo LC_REAL_CALCULADO da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("lc_real_calculado")]
        [CampoTabela("LC_REAL_CALCULADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcRealCalculado { get; set; }
        
        /// <summary>Campo LC_TOTAL_CALCULADO da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("lc_total_calculado")]
        [CampoTabela("LC_TOTAL_CALCULADO", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LcTotalCalculado { get; set; }
        
        /// <summary>Campo NC_CLIENTE_LIDER da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("nc_cliente_lider")]
        [CampoTabela("NC_CLIENTE_LIDER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NcClienteLider { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE_LIDER da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("num2_cliente_lider")]
        [CampoTabela("NUM2_CLIENTE_LIDER", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2ClienteLider { get; set; }
        
        /// <summary>Campo SISTEMA_CALCULO da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("sistema_calculo")]
        [CampoTabela("SISTEMA_CALCULO", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 3, Precisao = 3)]
        public CampoObrigatorio<string> SistemaCalculo { get; set; }
        
        /// <summary>Campo TP_COMPARTILHA_LC da tabela LIMITE_LIDER.</summary>
        [XmlAttribute("tp_compartilha_lc")]
        [CampoTabela("TP_COMPARTILHA_LC", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TpCompartilhaLc { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIMITE_LIDER.</summary>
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
                    case "NUM_CLIENTE_LIDER":
                        NumClienteLider = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA_LIDER":
                        TipoPessoaLider = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_PERFIL_LIDER":
                        CodPerfilLider = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_RISCO_LIDER":
                        CodRiscoLider = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "DTHR_CALC_ULT_LC":
                        DthrCalcUltLc = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "DT_VENCIMENTO_LC":
                        DtVencimentoLc = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "LC_FIDE_CALCULADO":
                        LcFideCalculado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_REAL_CALCULADO":
                        LcRealCalculado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LC_TOTAL_CALCULADO":
                        LcTotalCalculado = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "NC_CLIENTE_LIDER":
                        NcClienteLider = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE_LIDER":
                        Num2ClienteLider = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "SISTEMA_CALCULO":
                        SistemaCalculo = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "TP_COMPARTILHA_LC":
                        TpCompartilhaLc = Convert.ToString(campo.Conteudo).Trim();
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