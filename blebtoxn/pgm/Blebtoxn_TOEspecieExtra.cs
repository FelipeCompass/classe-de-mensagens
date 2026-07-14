using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela ESPECIE_EXTRA da base de dados BLE.</summary>
    public class TOEspecieExtra : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo CLASSIFIC_RISCO da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        
        /// <summary>Campo COD_ESPECIE da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("cod_especie")]
        [CampoTabela("COD_ESPECIE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodEspecie { get; set; }
        
        /// <summary>Campo COD_TP_PERFIL da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("cod_tp_perfil")]
        [CampoTabela("COD_TP_PERFIL", Chave = true, Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5)]
        public CampoObrigatorio<decimal> CodTpPerfil { get; set; }
        
        /// <summary>Campo SEQ_ESPECIE da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("seq_especie")]
        [CampoTabela("SEQ_ESPECIE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> SeqEspecie { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo COD_EXTRACONTABIL da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("cod_extracontabil")]
        [CampoTabela("COD_EXTRACONTABIL", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodExtracontabil { get; set; }
        
        /// <summary>Campo IND_DEPOSITO_EMPRE da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("ind_deposito_empre")]
        [CampoTabela("IND_DEPOSITO_EMPRE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndDepositoEmpre { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo IND_ECT_DIGITAL da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("ind_ect_digital")]
        [CampoTabela("IND_ECT_DIGITAL", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndEctDigital { get; set; }
        
        /// <summary>Campo COD_ECT_DESTINO da tabela ESPECIE_EXTRA.</summary>
        [XmlAttribute("cod_ect_destino")]
        [CampoTabela("COD_ECT_DESTINO", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodEctDestino { get; set; }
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
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "COD_ESPECIE":
                        CodEspecie = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_TP_PERFIL":
                        CodTpPerfil = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "SEQ_ESPECIE":
                        SeqEspecie = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "COD_EXTRACONTABIL":
                        CodExtracontabil = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "IND_DEPOSITO_EMPRE":
                        IndDepositoEmpre = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "IND_ECT_DIGITAL":
                        IndEctDigital = LerCampoOpcional<string>(campo);
                        if(IndEctDigital.TemConteudo)
                        {
                            IndEctDigital = IndEctDigital.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "COD_ECT_DESTINO":
                        CodEctDestino = LerCampoOpcional<short>(campo);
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