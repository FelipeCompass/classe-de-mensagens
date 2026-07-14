using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela PARECER_ALT_LIMITE da base de dados BLE.</summary>
    public class TOParecerAltLimite : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo AGE_CONTA_CORR da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("age_conta_corr")]
        [CampoTabela("AGE_CONTA_CORR", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> AgeContaCorr { get; set; }
        
        /// <summary>Campo CTA_CONTA_CORR da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("cta_conta_corr")]
        [CampoTabela("CTA_CONTA_CORR", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> CtaContaCorr { get; set; }
        
        /// <summary>Campo DTHR_ALT_LIMITE da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("dthr_alt_limite")]
        [CampoTabela("DTHR_ALT_LIMITE", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrAltLimite { get; set; }
        
        /// <summary>Campo ESP_CONTA_CORR da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("esp_conta_corr")]
        [CampoTabela("ESP_CONTA_CORR", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> EspContaCorr { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo SEQ_PARECER da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("seq_parecer")]
        [CampoTabela("SEQ_PARECER", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> SeqParecer { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo TEXTO_PARECER da tabela PARECER_ALT_LIMITE.</summary>
        [XmlAttribute("texto_parecer")]
        [CampoTabela("TEXTO_PARECER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 254, Precisao = 254)]
        public CampoObrigatorio<string> TextoParecer { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela PARECER_ALT_LIMITE.</summary>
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
                    case "AGE_CONTA_CORR":
                        AgeContaCorr = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "CTA_CONTA_CORR":
                        CtaContaCorr = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "DTHR_ALT_LIMITE":
                        DthrAltLimite = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "ESP_CONTA_CORR":
                        EspContaCorr = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE":
                        Num2Cliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "NUM_CLIENTE":
                        NumCliente = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "SEQ_PARECER":
                        SeqParecer = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "TEXTO_PARECER":
                        TextoParecer = Convert.ToString(campo.Conteudo).Trim();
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