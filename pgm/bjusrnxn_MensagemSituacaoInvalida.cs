/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/bju/geral/trunk/bjusrnxn_mensagens/pgm/bjusrnxn_MensagemSituacaoInvalida.cs $
* Revisao        - $Revision: 6860 $
*/
using System;
using System.Collections.Generic;
using System.Text;

namespace Bergs.Bju.Bjusrnxn
{
    /// <summary>
    /// 
    /// </summary>
    public class MensagemSituacaoInvalida :Pwx.Pwxoiexn.Mensagens.Mensagem
    {
        /// <summary>
        /// paraOperador
        /// </summary>
        private String paraOperador = String.Empty;
        /// <summary>
        /// paraUsuario
        /// </summary>
        private String paraUsuario = String.Empty;

        /// <summary>
        /// 
        /// </summary>
        public override String ParaUsuario
        {
            get
            {
                return this.paraUsuario;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override String ParaOperador
        {
            get
            {
                return this.paraOperador;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public MensagemSituacaoInvalida(String situacao, String metodo)
            : base("86")
        {
            String mensagem = "A situação '" + situacao + "' escolhida é inválida para o procedimento '" + metodo + "'.";
            this.paraOperador = mensagem;
            this.paraUsuario = mensagem;
        }

    }
}
