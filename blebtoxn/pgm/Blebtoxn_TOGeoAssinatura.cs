using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela GEO_ASSINATURA da base de dados BLE.</summary>
    public class TOGeoAssinatura : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo NUM_CLIENTE da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        
        /// <summary>Campo DTHR_NEGOCIACAO_LG da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("dthr_negociacao_lg")]
        [CampoTabela("DTHR_NEGOCIACAO_LG", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrNegociacaoLg { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo GEO_LOCAL_LAT_1 da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("geo_local_lat_1")]
        [CampoTabela("GEO_LOCAL_LAT_1", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLat1 { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LAT_2 da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("geo_local_lat_2")]
        [CampoTabela("GEO_LOCAL_LAT_2", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLat2 { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LONG_1 da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("geo_local_long_1")]
        [CampoTabela("GEO_LOCAL_LONG_1", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLong1 { get; set; }
        
        /// <summary>Campo GEO_LOCAL_LONG_2 da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("geo_local_long_2")]
        [CampoTabela("GEO_LOCAL_LONG_2", TipoParametro = DbType.Decimal, Tamanho = 8, Precisao = 8, Escala = 5)]
        public CampoOpcional<decimal> GeoLocalLong2 { get; set; }
        
        /// <summary>Campo CPF_2 da tabela GEO_ASSINATURA.</summary>
        [XmlAttribute("cpf_2")]
        [CampoTabela("CPF_2", TipoParametro = DbType.Decimal, Tamanho = 14, Precisao = 14)]
        public CampoOpcional<decimal> Cpf2 { get; set; }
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
                    case "NUM_CLIENTE":
                        NumCliente = Convert.ToInt32(campo.Conteudo);
                        break;
                    case "NUM2_CLIENTE":
                        Num2Cliente = Convert.ToInt16(campo.Conteudo);
                        break;
                    case "TIPO_PESSOA":
                        TipoPessoa = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    case "DTHR_NEGOCIACAO_LG":
                        DthrNegociacaoLg = Convert.ToDateTime(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    #endregion

                    #region Campos Opcionais
                    case "GEO_LOCAL_LAT_1":
                        GeoLocalLat1 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "GEO_LOCAL_LAT_2":
                        GeoLocalLat2 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "GEO_LOCAL_LONG_1":
                        GeoLocalLong1 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "GEO_LOCAL_LONG_2":
                        GeoLocalLong2 = LerCampoOpcional<decimal>(campo);
                        break;
                    case "CPF_2":
                        Cpf2 = LerCampoOpcional<decimal>(campo);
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