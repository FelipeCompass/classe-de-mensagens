/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/bju/geral/trunk/bjusrnxn_mensagens/pgm/bjusrnxn_MensagemInativo.cs $
* Revisao        - $Revision: 6859 $
*/
using System;
using System.Collections.Generic;
using System.Text;

namespace Bergs.Bju.Bjusrnxn
{
    /// <summary>
    /// 
    /// </summary>
    public class MensagemInativo :Pwx.Pwxoiexn.Mensagens.Mensagem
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
        public MensagemInativo(String campo)
            : base("87")
        {
            String mensagem = "O campo '" + campo + "' escolhido está inativo. Favor escolher outro, ou ativar o escolhido.";
            this.paraOperador = mensagem;
            this.paraUsuario = mensagem;
        }

    }
}
