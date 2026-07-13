/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/bju/geral/trunk/bjusrnxn_mensagens/pgm/bjusrnxn_MensagemGenerica.cs $
* Revisao        - $Revision: 6857 $
*/
using System;
using System.Collections.Generic;
using System.Text;

namespace Bergs.Bju.Bjusrnxn
{
    /// <summary>
    /// 
    /// </summary>
    public class MensagemGenerica: Pwx.Pwxoiexn.Mensagens.Mensagem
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
        public MensagemGenerica(String identificador, String paraUsuario, String paraOperador)
            : base(identificador)
        {
            this.paraOperador = paraUsuario;
            this.paraUsuario = paraOperador;
        }

    }
}
