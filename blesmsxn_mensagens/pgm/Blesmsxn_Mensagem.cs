/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/trunk/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs $
* Revisao        - local
*/
using System;
using Bergs.Pwx.Pwxoiexn;

namespace Bergs.Ble.Blesmsxn.pgm
{
    /// <summary>
    /// Wrapper para mensagens dinamicas do componente.
    /// </summary>
    public class Mensagem : Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem
    {
        /// <summary>
        /// Texto da mensagem.
        /// </summary>
        private String mensagem;

        /// <summary>
        /// Identificador da mensagem.
        /// </summary>
        private String identificador = String.Empty;

        /// <summary>
        /// Codigo da identificacao da mensagem.
        /// </summary>
        public override string Identificador
        {
            get
            {
                if (!String.Empty.Equals(this.identificador.Trim()))
                {
                    return this.identificador;
                }

                return base.Identificador;
            }
        }

        /// <summary>
        /// Mensagem para o usuario.
        /// </summary>
        public override String ParaUsuario
        {
            get
            {
                return this.ParaOperador;
            }
        }

        /// <summary>
        /// Mensagem para o operador.
        /// </summary>
        public override String ParaOperador
        {
            get
            {
                return this.mensagem;
            }
        }

        /// <summary>
        /// Construtor para mensagens dinamicas.
        /// </summary>
        /// <param name="infra">Infra do componente.</param>
        /// <param name="codMensagem">Codigo da mensagem.</param>
        /// <param name="msgParametro">Parametros da mensagem.</param>
        public Mensagem(Infra infra, Int16 codMensagem, params String[] msgParametro)
        {
            this.RetornarMensagem(infra, codMensagem, msgParametro);
        }

        /// <summary>
        /// Construtor para mensagens dinamicas.
        /// </summary>
        /// <param name="infra">Infra do componente.</param>
        /// <param name="codMensagem">Codigo da mensagem.</param>
        /// <param name="msgParametro">Parametros da mensagem.</param>
        public Mensagem(Infra infra, String codMensagem, params String[] msgParametro)
        {
            Int16 iCodMensagem = 0;

            if (!String.IsNullOrEmpty(codMensagem))
            {
                iCodMensagem = Convert.ToInt16(codMensagem);
            }

            this.RetornarMensagem(infra, iCodMensagem, msgParametro);
        }

        /// <summary>
        /// Construtor para mensagens definidas manualmente.
        /// </summary>
        /// <param name="codMensagem">Codigo da mensagem.</param>
        /// <param name="descrMensagem">Descricao da mensagem.</param>
        public Mensagem(Int16 codMensagem, String descrMensagem)
        {
            this.identificador = codMensagem.ToString();
            this.mensagem = descrMensagem;
        }

        /// <summary>
        /// Recupera e formata a mensagem.
        /// </summary>
        /// <param name="infra">Infra do componente.</param>
        /// <param name="codMensagem">Codigo da mensagem.</param>
        /// <param name="msgParametro">Parametros da mensagem.</param>
        private void RetornarMensagem(Infra infra, Int16 codMensagem, params String[] msgParametro)
        {
            Bergs.Ble.Blesmsxn.Mensagens rnMensagem = infra.InstanciarRN<Bergs.Ble.Blesmsxn.Mensagens>();

            this.identificador = codMensagem.ToString();

            Retorno<String> retornoMensagem = rnMensagem.ObterMensagem(codMensagem);

            if (retornoMensagem.OK && !String.IsNullOrEmpty(retornoMensagem.Dados))
            {
                String descrMensagem = retornoMensagem.Dados;

                if (msgParametro != null && msgParametro.Length > 0)
                {
                    for (int i = 0; i < msgParametro.Length; i++)
                    {
                        descrMensagem = descrMensagem.Replace("{" + i + "}", msgParametro[i]);
                    }
                }

                this.mensagem = descrMensagem;
            }
            else
            {
                this.mensagem = "Mensagem nao definida.";
            }
        }
    }
}
