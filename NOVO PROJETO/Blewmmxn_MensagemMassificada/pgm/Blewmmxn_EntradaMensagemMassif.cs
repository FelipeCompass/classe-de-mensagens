using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using System;
using System.Globalization;

namespace Bergs.Ble.Blewmmxn
{
    /// <summary>Contrato entre nomes dos controles W e o TO.</summary>
    internal static class EntradaMensagemMassif
    {
        private static short? LerCodigo(string valor, string campo, out string erro)
        {
            erro = null;
            short numero;
            if (!Int16.TryParse(valor.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out numero) || numero < 0)
            {
                erro = campo + " deve estar entre 0 e 32767.";
                return null;
            }
            return numero;
        }

        internal static TOMensagemMassif Chave(Func<string, string> ler, out string erro)
        {
            erro = null;
            TOMensagemMassif to = new TOMensagemMassif();
            string codigo = ler("txtCodMsgMassif");
            if (!String.IsNullOrWhiteSpace(codigo))
            {
                short numero;
                if (!Int16.TryParse(codigo.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out numero) ||
                    numero < 0)
                {
                    erro = "Código da mensagem inválido.";
                    return null;
                }
                to.CodMsgMassif = numero;
            }
            string versao = ler("txtUltAtualizacao");
            if (!String.IsNullOrWhiteSpace(versao))
            {
                DateTime data;
                string[] formatos = {
                    "yyyy-MM-ddTHH:mm:ss.FFFFFFF", "yyyy-MM-dd HH:mm:ss.FFFFFFF",
                    "dd/MM/yyyy HH:mm:ss.FFFFFFF", "dd/MM/yyyy HH:mm:ss",
                    "yyyy-MM-dd-HH.mm.ss.FFFFFF"
                };
                if (!DateTime.TryParseExact(versao.Trim(), formatos, CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                {
                    erro = "Última atualização inválida. Reabra o registro.";
                    return null;
                }
                to.UltAtualizacao = data;
            }
            return to;
        }

        internal static TOMensagemMassif Filtro(Func<string, string> ler, out string erro)
        {
            // O timestamp de uma selecao anterior nao deve restringir a pesquisa.
            TOMensagemMassif to = Chave(nome => nome == "txtUltAtualizacao" ? null : ler(nome), out erro);
            if (to == null)
            {
                return null;
            }
            string descricao = ler("txtDescrMensagem");
            string bvk = ler("txtCodBvkMsg");
            if (!String.IsNullOrWhiteSpace(descricao))
            {
                to.DescrMensagem = descricao.Trim();
            }
            if (!String.IsNullOrWhiteSpace(bvk))
            {
                short? codigoLido = LerCodigo(bvk, "COD_BVK_MSG", out erro);
                if (!codigoLido.HasValue)
                {
                    return null;
                }
                to.CodBvkMsg = codigoLido.Value;
            }
            return to;
        }

        internal static TOMensagemMassif Cadastro(Func<string, string> ler, out string erro)
        {
            TOMensagemMassif to = Chave(ler, out erro);
            if (to == null)
            {
                return null;
            }
            string descricao = ler("txtDescrMensagem");
            string bvk = ler("txtCodBvkMsg");
            string sms = ler("txtCodBvkSms");
            string complemento = ler("txtComplemento");
            string principal = ler("txtIndPrincipal");
            if (descricao != null)
            {
                to.DescrMensagem = descricao.Trim();
            }
            if (!String.IsNullOrWhiteSpace(bvk))
            {
                short? codigoLido = LerCodigo(bvk, "COD_BVK_MSG", out erro);
                if (!codigoLido.HasValue)
                {
                    return null;
                }
                to.CodBvkMsg = codigoLido.Value;
            }
            if (!String.IsNullOrWhiteSpace(sms))
            {
                short? codigoLido = LerCodigo(sms, "COD_BVK_SMS", out erro);
                if (!codigoLido.HasValue)
                {
                    return null;
                }
                to.CodBvkSms = codigoLido.Value;
            }
            if (complemento != null)
            {
                to.Complemento = new CampoOpcional<string>(String.IsNullOrWhiteSpace(complemento) ? null : complemento.Trim());
            }
            if (principal != null)
            {
                if (principal != "S" && principal != "N")
                {
                    erro = "Indicador principal deve ser S ou N.";
                    return null;
                }
                to.IndPrincipal = principal;
            }
            // O operador nunca e obtido de um controle do navegador.
            return to;
        }
    }
}
