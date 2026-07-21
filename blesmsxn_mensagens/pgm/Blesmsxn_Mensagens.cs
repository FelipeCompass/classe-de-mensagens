/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - local
* Revisao        - local
*/
using System;
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleqsmxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;

namespace Bergs.Ble.Blesmsxn
{
    /// <summary>
    /// RN de mensagens do componente S.
    /// </summary>
    public class Mensagens : AplicacaoRegraNegocio
    {
        /// <summary>
        /// Obtem a descricao de uma mensagem pelo codigo.
        /// </summary>
        /// <param name="codMensagem">Codigo da mensagem.</param>
        /// <returns>Descricao da mensagem.</returns>
        public Retorno<String> ObterMensagem(Int16 codMensagem)
        {
            try
            {
                TOMensagem toMensagem = new TOMensagem();
                toMensagem.CodMensagem = codMensagem;

                Bergs.Ble.Bleqsmxn.Mensagem adMensagem = new Bergs.Ble.Bleqsmxn.Mensagem();
                Retorno<TOMensagem> retornoMensagem = adMensagem.Obter(toMensagem);

                if (retornoMensagem.OK && retornoMensagem.Dados != null && retornoMensagem.Dados.DescrMensagem.TemConteudo)
                {
                    return this.Infra.RetornarSucesso<String>(retornoMensagem.Dados.DescrMensagem.LerConteudoOuPadrao(), new OperacaoRealizadaMensagem());
                }

                return this.Infra.RetornarSucesso<String>(String.Empty, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<String>(ex);
            }
        }
    }
}
