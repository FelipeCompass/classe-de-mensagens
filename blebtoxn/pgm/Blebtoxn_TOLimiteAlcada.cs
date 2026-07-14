using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela LIMITE_ALCADA da base de dados BLE.</summary>
    public class TOLimiteAlcada : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo CLASSIFIC_RISCO da tabela LIMITE_ALCADA.</summary>
        [XmlAttribute("classific_risco")]
        [CampoTabela("CLASSIFIC_RISCO", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> ClassificRisco { get; set; }
        
        /// <summary>Campo COD_ALCADA da tabela LIMITE_ALCADA.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcada { get; set; }
        
        /// <summary>Campo COD_CONTA_MAE da tabela LIMITE_ALCADA.</summary>
        [XmlAttribute("cod_conta_mae")]
        [CampoTabela("COD_CONTA_MAE", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 8, Precisao = 8)]
        public CampoObrigatorio<string> CodContaMae { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo LIMITE_FIM_ALCADA da tabela LIMITE_ALCADA.</summary>
        [XmlAttribute("limite_fim_alcada")]
        [CampoTabela("LIMITE_FIM_ALCADA", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteFimAlcada { get; set; }
        
        /// <summary>Campo LIMITE_INI_ALCADA da tabela LIMITE_ALCADA.</summary>
        [XmlAttribute("limite_ini_alcada")]
        [CampoTabela("LIMITE_INI_ALCADA", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 15, Precisao = 15, Escala = 2)]
        public CampoObrigatorio<decimal> LimiteIniAlcada { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela LIMITE_ALCADA.</summary>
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
                    case "CLASSIFIC_RISCO":
                        ClassificRisco = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_ALCADA":
                        CodAlcada = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "COD_CONTA_MAE":
                        CodContaMae = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "LIMITE_FIM_ALCADA":
                        LimiteFimAlcada = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "LIMITE_INI_ALCADA":
                        LimiteIniAlcada = Convert.ToDecimal(campo.Conteudo);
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