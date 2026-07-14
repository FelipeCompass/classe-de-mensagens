using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela ALCADA da base de dados BLE.</summary>
    public class TOAlcada : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_ALCADA da tabela ALCADA.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodAlcada { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DESCR_ALCADA da tabela ALCADA.</summary>
        [XmlAttribute("descr_alcada")]
        [CampoTabela("DESCR_ALCADA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 50, Precisao = 50)]
        public CampoObrigatorio<string> DescrAlcada { get; set; }
        
        /// <summary>Campo IND_EXIBE_DEFER da tabela ALCADA.</summary>
        [XmlAttribute("ind_exibe_defer")]
        [CampoTabela("IND_EXIBE_DEFER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExibeDefer { get; set; }
        
        /// <summary>Campo IND_EXIGE_PARECER da tabela ALCADA.</summary>
        [XmlAttribute("ind_exige_parecer")]
        [CampoTabela("IND_EXIGE_PARECER", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndExigeParecer { get; set; }
        
        /// <summary>Campo IND_PERMITE_TROCA da tabela ALCADA.</summary>
        [XmlAttribute("ind_permite_troca")]
        [CampoTabela("IND_PERMITE_TROCA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndPermiteTroca { get; set; }
        
        /// <summary>Campo NIVEL_ALCADA da tabela ALCADA.</summary>
        [XmlAttribute("nivel_alcada")]
        [CampoTabela("NIVEL_ALCADA", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> NivelAlcada { get; set; }
        
        /// <summary>Campo PERC_SOBRE_LGSUG da tabela ALCADA.</summary>
        [XmlAttribute("perc_sobre_lgsug")]
        [CampoTabela("PERC_SOBRE_LGSUG", Obrigatorio = true, TipoParametro = DbType.Decimal, Tamanho = 5, Precisao = 5, Escala = 2)]
        public CampoObrigatorio<decimal> PercSobreLgsug { get; set; }
        
        /// <summary>Campo QTDE_VOTO_ALCADA da tabela ALCADA.</summary>
        [XmlAttribute("qtde_voto_alcada")]
        [CampoTabela("QTDE_VOTO_ALCADA", Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> QtdeVotoAlcada { get; set; }
        
        /// <summary>Campo TIPO_COMITE da tabela ALCADA.</summary>
        [XmlAttribute("tipo_comite")]
        [CampoTabela("TIPO_COMITE", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoComite { get; set; }
        
        /// <summary>Campo ULT_ATUALIZACAO da tabela ALCADA.</summary>
        [XmlAttribute("ult_atualizacao")]
        [CampoTabela("ULT_ATUALIZACAO", Obrigatorio = true, UltAtualizacao = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> UltAtualizacao { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo IND_ESCOLHE_ASSIN da tabela ALCADA.</summary>
        [XmlAttribute("ind_escolhe_assin")]
        [CampoTabela("IND_ESCOLHE_ASSIN", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> IndEscolheAssin { get; set; }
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
                    case "COD_ALCADA":
                        CodAlcada = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DESCR_ALCADA":
                        DescrAlcada = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIBE_DEFER":
                        IndExibeDefer = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_EXIGE_PARECER":
                        IndExigeParecer = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "IND_PERMITE_TROCA":
                        IndPermiteTroca = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "NIVEL_ALCADA":
                        NivelAlcada = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "PERC_SOBRE_LGSUG":
                        PercSobreLgsug = Convert.ToDecimal(campo.Conteudo);
                        break;
                    case "QTDE_VOTO_ALCADA":
                        QtdeVotoAlcada = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_COMITE":
                        TipoComite = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "ULT_ATUALIZACAO":
                        UltAtualizacao = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "IND_ESCOLHE_ASSIN":
                        IndEscolheAssin = LerCampoOpcional<string>(campo);
                        if(IndEscolheAssin.TemConteudo)
                        {
                            IndEscolheAssin = IndEscolheAssin.LerConteudoOuPadrao().Trim();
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