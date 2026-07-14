using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using System;
using System.Data;
using System.Xml.Serialization;

namespace Bergs.Ble.Blebtoxn
{       
    /// <summary>Representa um registro da tabela HIST_VOTO da base de dados BLE.</summary>
    public class TOHistVoto : TOTabela
  {

        #region Propriedades
        
        #region Chaves Primárias
        /// <summary>Campo DTHR_PARECER da tabela HIST_VOTO.</summary>
        [XmlAttribute("dthr_parecer")]
        [CampoTabela("DTHR_PARECER", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrParecer { get; set; }
        
        /// <summary>Campo DTHR_SOLICITACAO da tabela HIST_VOTO.</summary>
        [XmlAttribute("dthr_solicitacao")]
        [CampoTabela("DTHR_SOLICITACAO", Chave = true, Obrigatorio = true, TipoParametro = DbType.DateTime, Tamanho = 10, Precisao = 10, Escala = 6)]
        public CampoObrigatorio<DateTime> DthrSolicitacao { get; set; }
        
        /// <summary>Campo NUM2_CLIENTE da tabela HIST_VOTO.</summary>
        [XmlAttribute("num2_cliente")]
        [CampoTabela("NUM2_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoObrigatorio<short> Num2Cliente { get; set; }
        
        /// <summary>Campo NUM_CLIENTE da tabela HIST_VOTO.</summary>
        [XmlAttribute("num_cliente")]
        [CampoTabela("NUM_CLIENTE", Chave = true, Obrigatorio = true, TipoParametro = DbType.Int32, Tamanho = 4, Precisao = 4)]
        public CampoObrigatorio<int> NumCliente { get; set; }
        
        /// <summary>Campo TIPO_PESSOA da tabela HIST_VOTO.</summary>
        [XmlAttribute("tipo_pessoa")]
        [CampoTabela("TIPO_PESSOA", Chave = true, Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> TipoPessoa { get; set; }
        #endregion
        
        #region Campos Obrigatórios
        /// <summary>Campo IND_VOTO_MINERVA da tabela HIST_VOTO.</summary>
        [XmlAttribute("ind_voto_minerva")]
        [CampoTabela("IND_VOTO_MINERVA", Obrigatorio = true, TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoObrigatorio<string> IndVotoMinerva { get; set; }
        #endregion
        
        #region Campos Opcionais
        /// <summary>Campo COD_ALCADA da tabela HIST_VOTO.</summary>
        [XmlAttribute("cod_alcada")]
        [CampoTabela("COD_ALCADA", TipoParametro = DbType.Int16, Tamanho = 2, Precisao = 2)]
        public CampoOpcional<short> CodAlcada { get; set; }
        
        /// <summary>Campo COD_DEFERIDOR da tabela HIST_VOTO.</summary>
        [XmlAttribute("cod_deferidor")]
        [CampoTabela("COD_DEFERIDOR", TipoParametro = DbType.String, Tamanho = 6, Precisao = 6)]
        public CampoOpcional<string> CodDeferidor { get; set; }
        
        /// <summary>Campo TIPO_VOTO da tabela HIST_VOTO.</summary>
        [XmlAttribute("tipo_voto")]
        [CampoTabela("TIPO_VOTO", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> TipoVoto { get; set; }
        
        /// <summary>Campo VOTO_DEFERIDOR da tabela HIST_VOTO.</summary>
        [XmlAttribute("voto_deferidor")]
        [CampoTabela("VOTO_DEFERIDOR", TipoParametro = DbType.String, Tamanho = 1, Precisao = 1)]
        public CampoOpcional<string> VotoDeferidor { get; set; }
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
                    case "DTHR_PARECER":
                        DthrParecer = Convert.ToDateTime(campo.Conteudo);
                        break;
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
                    case "IND_VOTO_MINERVA":
                        IndVotoMinerva = Convert.ToString(campo.Conteudo).Trim();
                        break;
                    #endregion

                    #region Campos Opcionais
                    case "COD_ALCADA":
                        CodAlcada = LerCampoOpcional<short>(campo);
                        break;
                    case "COD_DEFERIDOR":
                        CodDeferidor = LerCampoOpcional<string>(campo);
                        if(CodDeferidor.TemConteudo)
                        {
                            CodDeferidor = CodDeferidor.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "TIPO_VOTO":
                        TipoVoto = LerCampoOpcional<string>(campo);
                        if(TipoVoto.TemConteudo)
                        {
                            TipoVoto = TipoVoto.LerConteudoOuPadrao().Trim();
                        }
                        break;
                    case "VOTO_DEFERIDOR":
                        VotoDeferidor = LerCampoOpcional<string>(campo);
                        if(VotoDeferidor.TemConteudo)
                        {
                            VotoDeferidor = VotoDeferidor.LerConteudoOuPadrao().Trim();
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