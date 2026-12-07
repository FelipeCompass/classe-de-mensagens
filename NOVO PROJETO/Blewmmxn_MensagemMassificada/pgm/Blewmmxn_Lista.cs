using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blesmmxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.IN;
using Bergs.Pwx.Pwxoiexn.IN.Controles;
using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Xml;

namespace Bergs.Ble.Blewmmxn
{
    /// <summary>Classe responsável pela tela de Lista da transação.</summary>
    [WebService(Namespace = "Bergs.Ble.Blewmmxn")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class Lista : AplicacaoTelaLista
    {
        #region Métodos
        /// <summary>Construtor.</summary>
        public Lista() : base(20) { }

        /// <summary>Exclui o item detalhado.</summary>
        /// <returns>Status da operação.</returns>
        [WebMethod()]
        public XmlDocument Excluir()
        {
            try
            {
                string erroEntrada;
                TOMensagemMassif toMensagemMassif = EntradaMensagemMassif.Chave(nome => this.LerValorCliente(nome), out erroEntrada);
                if (toMensagemMassif == null)
                {
                    return this.Infra.TratarExcecao(new ArgumentException(erroEntrada));
                }
                Blesmmxn.MensagemMassificada rnMensagemMassif = this.Infra.InstanciarRN<Blesmmxn.MensagemMassificada>();

                Retorno<Int32> exclusaoMensagemMassif = rnMensagemMassif.Excluir(toMensagemMassif);

                return this.Infra.Retornar(exclusaoMensagemMassif);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Pesquisa dados referentes ao filtro aplicado.</summary>
        /// <param name="pagina">Pagina inicial.</param>
        /// <returns>Lista dos dados obtidos.</returns>
        protected override XmlDocument Listar(Int32 pagina)
        {
            try
            {
                Retorno<Int64> contagemMensagemMassif;
                Retorno<List<TOMensagemMassif>> listagemMensagemMassif;
                MensagemMassificada rnMensagemMassif;
                TOPaginacao toPaginacao;
                string erroEntrada;
                TOMensagemMassif toMensagemMassif = this.PopularTOMensagemMassif(out erroEntrada);
                if (toMensagemMassif == null)
                {
                    return this.Infra.TratarExcecao(new ArgumentException(erroEntrada));
                }

                rnMensagemMassif = this.Infra.InstanciarRN<MensagemMassificada>();

                contagemMensagemMassif = rnMensagemMassif.Contar(toMensagemMassif);
                if (!(contagemMensagemMassif.OK && contagemMensagemMassif.Dados > 0))
                {
                    return this.Infra.Retornar(contagemMensagemMassif);
                }

                this.CalcularPaginacao(contagemMensagemMassif.Dados);
                toPaginacao = new TOPaginacao(this.Pagina, this.RegistrosPorPagina);

                listagemMensagemMassif = rnMensagemMassif.Listar(toMensagemMassif, toPaginacao);
                if (listagemMensagemMassif.OK)
                {
                    Bergs.Pwx.Pwxoiexn.IN.Controles.Lista lista = this.PopularLista(listagemMensagemMassif.Dados);
                    return this.Infra.Retornar(listagemMensagemMassif, lista);
                }
                else
                {
                    return this.Infra.Retornar(listagemMensagemMassif);
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Carrega a lista na tela com as informações obtidas na base de dados.</summary>
        /// <param name="dados">Dados da lista.</param>
        private Bergs.Pwx.Pwxoiexn.IN.Controles.Lista PopularLista(List<TOMensagemMassif> dados)
        {
            Bergs.Pwx.Pwxoiexn.IN.Controles.Lista lista = new Bergs.Pwx.Pwxoiexn.IN.Controles.Lista();
            foreach (TOMensagemMassif item in dados)
            {
                Linha linha = new Linha();
                string argumentos = "'" + item.CodMsgMassif.LerConteudoOuPadrao().ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + "','" + item.UltAtualizacao.LerConteudoOuPadrao().ToString("yyyy-MM-ddTHH:mm:ss.ffffff", System.Globalization.CultureInfo.InvariantCulture) + "'";
                string alterar = "oLista.clicarCelulaLista('Alterar'," + argumentos + ");";
                string[] valores = {
                    item.CodMsgMassif.ToString(),
                    item.DescrMensagem.LerConteudoOuPadrao(),
                    item.CodBvkMsg.ToString(),
                    item.CodBvkSms.ToString(),
                    item.IndPrincipal.LerConteudoOuPadrao() == "S" ? "Sim" : "Não"
                };
                foreach (string valor in valores)
                {
                    Celula celula = new Celula(valor);
                    celula.Atributos.Add("onclick", alterar);
                    linha.Celulas.Add(celula);
                }
                Celula excluir = new Celula(null);
                excluir.Atributos.Add("onclick", "oLista.clicarCelulaLista('Excluir'," + argumentos + ");");
                linha.Celulas.Add(excluir);
                lista.Linhas.Add(linha);
            }
            return lista;
        }

        private TOMensagemMassif PopularTOMensagemMassif(out string erroEntrada)
        {
            return EntradaMensagemMassif.Filtro(nome => this.LerValorCliente(nome), out erroEntrada);
        }
        #endregion
    }
}
