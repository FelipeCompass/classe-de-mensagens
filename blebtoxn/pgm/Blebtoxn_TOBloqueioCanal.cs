using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela BLOQUEIO_CANAL da base de dados BLE.</summary>
    public class TOBloqueioCanal : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo COD_CANAL da tabela BLOQUEIO_CANAL.</summary>
        [XmlAttribute("cod_canal")]
        [CampoTabela("COD_CANAL", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> CodCanal { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo DTHR_FIM da tabela BLOQUEIO_CANAL.</summary>
        [XmlAttribute("dthr_fim")]
        [CampoTabela("DTHR_FIM", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrFim { get; set; }
        
        /// <summary>Campo DTHR_INICIO da tabela BLOQUEIO_CANAL.</summary>
        [XmlAttribute("dthr_inicio")]
        [CampoTabela("DTHR_INICIO", Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrInicio { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo ALFA da tabela BLOQUEIO_CANAL.</summary>
        [XmlAttribute("alfa")]
        [CampoTabela("ALFA", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> Alfa { get; set; }
        
        /// <summary>Campo BETA da tabela BLOQUEIO_CANAL.</summary>
        [XmlAttribute("beta")]
        [CampoTabela("BETA", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> Beta { get; set; }
        
        /// <summary>Campo PRODUCAO da tabela BLOQUEIO_CANAL.</summary>
        [XmlAttribute("producao")]
        [CampoTabela("PRODUCAO", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> Producao { get; set; }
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
                    case "COD_CANAL":
                        CodCanal = Convert.ToInt16(campo.Conteudo);
                        break;                        
                    #endregion

                    #region Campos Obrigatórios
                    case "DTHR_FIM":
                        DthrFim = Convert.ToDateTime(campo.Conteudo);
                        break;
                    case "DTHR_INICIO":
                        DthrInicio = Convert.ToDateTime(campo.Conteudo);
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "ALFA":
                        Alfa = LerCampoOpcional<string>(campo);
                        if(Alfa.TemConteudo)
                        {
                            Alfa = Alfa.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "BETA":
                        Beta = LerCampoOpcional<string>(campo);
                        if(Beta.TemConteudo)
                        {
                            Beta = Beta.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "PRODUCAO":
                        Producao = LerCampoOpcional<string>(campo);
                        if(Producao.TemConteudo)
                        {
                            Producao = Producao.LerConteudoOuPadrao().Trim();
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