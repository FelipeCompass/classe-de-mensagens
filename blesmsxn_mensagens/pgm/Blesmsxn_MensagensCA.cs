/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/trunk/blesmsxn_mensagens/pgm/Blesmsxn_MensagensCA.cs $
* Revisao        - $Revision: 8473 $
*/
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Text;
using Bergs.Ble.Blesmsxn.pgm;

namespace Bergs.Ble.Blesmsxn
{
    /// <summary>
    /// Classe de mensagens de erros BLE - Limites Crédito
    /// </summary>
    public class MensagensCA : Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem
    {
        #region ATRIBUTOS
        /// <summary>para usuario</summary>
        private readonly String paraUsuario;
        /// <summary>para operador</summary>
        private readonly String paraOperador;
        /// <summary>identificador</summary>
        private readonly String identificador;
        #endregion

        #region PROPRIEDADES
        /// <summary>Retorna a mensagem para o Operador</summary>
        public override string ParaOperador
        {
            get
            {
                return this.paraOperador;
            }
        }

        /// <summary>Retorna a mensagem para o Usuário</summary>
        public override string ParaUsuario
        {
            get
            {
                return this.paraUsuario;
            }
        }

        /// <summary>Retorna o Identificador</summary>
        public override string Identificador
        {
            get
            {
                return this.identificador;
            }
        }
        #endregion

        #region METODOS
        /// <summary>
        /// Construtor da classe de mensagens de erros BLE - Limites Crédito
        /// </summary>
        /// <param name="regraNegocio">Indica qual a mensagem no ENUM será utilizada</param>
        /// <param name="argumentos">Lista de argumentos com conteúdo a ser utilizado em determinadas mensagens
        /// ** Mensagens de Validação de Campo enviar:
        ///    Posição 0 -> Mensagem Usuário (Descrição do Campo na página, se a transação não possuir página atribuir o Nome do campo na tabela) 
        ///    Posição 1 -> Mensagem Operador (Nome do campo na tabela)</param>
        /// ** Mensagens que utilizam variáveis adicionar o conteúdo das mesmas na mesma ordem que devem ser mostradas na mensagem 
        public MensagensCA(IdsRN regraNegocio, params String[] argumentos)
        {
            switch (regraNegocio)
            {
                case IdsRN.FormatoInvalidoCodCliente:
                    this.identificador = "1";
                    this.paraUsuario = "Formato do COD_CLIENTE deve ter 14 dígitos.";
                    this.paraOperador = "Formato do COD_CLIENTE deve ter 14 dígitos.";
                    break;
                case IdsRN.SequenciaProcesso:
                    this.identificador = argumentos[0];
                    this.paraUsuario = argumentos[3] + " - CodRet=" + argumentos[2];
                    this.paraOperador = "Falha na Concessão de Limites. Rotina " + argumentos[1] + ". Msg=" + argumentos[3] + ", CodRet=" + argumentos[2];
                    break;
                case IdsRN.PerfilOrigemDiferentePerfilBrm:
                    this.identificador = argumentos[0];
                    this.paraUsuario = "Não é possível continuar a Concessão de Limites PF. Motivo: Perfil da Origem=" + argumentos[1] + " diferente do Perfil Calculado=" + argumentos[2];
                    this.paraOperador = "Não é possível continuar a Concessão de Limites PF. Motivo: Perfil da Origem=" + argumentos[1] + " diferente do Perfil Calculado=" + argumentos[2];
                    break;
                case IdsRN.SolicitadoInferiorUtilizado:
                    this.identificador = argumentos[0];
                    this.paraUsuario = "Não é possível continuar a Concessão de Limites PF. Motivo: Valor Solicitado " + argumentos[1] + " inferior ao Valor Utilizado " + argumentos[2] + " para o " + argumentos[3];
                    this.paraOperador = "Não é possível continuar a Concessão de Limites PF. Motivo: Valor Solicitado " + argumentos[1] + " inferior ao Valor Utilizado " + argumentos[2] + " para o " + argumentos[3];
                    break;
                case IdsRN.ProcessoPendente:
                    this.identificador = argumentos[0];
                    this.paraUsuario = "Não é possível continuar a Concessão de Limites PF. Motivo: Processo pendente para o cliente informado.";
                    this.paraOperador = "Não é possível continuar a Concessão de Limites PF. Motivo: Processo pendente para o cliente informado.";
                    break;
                default:
                    this.paraUsuario = "Código de Retorno Desconhecido!";
                    this.paraOperador = "Código de Retorno Desconhecido!";
                    this.identificador = String.Empty;
                    break;
            }
        }

        #region REGRAS MENSAGENS
        /// <summary>Códigos possíveis de mensagens</summary>
        public enum IdsRN
        {
            /// <summary>Formato do COD_CLIENTE deve ter 14 dígitos.</summary>
            FormatoInvalidoCodCliente = 1,

            /// <summary>argumentos[0]= identificador da mensagem[sequencia_proc]. Msg=Falha durante a chamada da rotina + argumentos[1]. CodRet=argumentos[2]. Msg=argumentos[3]</summary>
            SequenciaProcesso = 10,

            /// <summary>argumentos[0]= identificador da mensagem[sequencia_proc]. Msg=Não é possível continuar a Concessão de Limites PF. Motivo: Perfil da Origem + argumentos[1] + diferente do Perfil Calculado + argumentos[2]</summary>
            PerfilOrigemDiferentePerfilBrm = 20,

            /// <summary>argumentos[0]= identificador da mensagem[sequencia_proc]. Não é possível continuar a Concessão de Limites PF. Motivo: Valor Solicitado + argumentos[1] + inferior ao Valor Utilizado + argumentos[2] + para o + argumentos[3]</summary>
            SolicitadoInferiorUtilizado = 30,

            /// <summary>argumentos[0]= identificador da mensagem[sequencia_proc]. Não é possível continuar a Concessão de Limites PF. Motivo: Processo pendente para o cliente informado</summary>
            ProcessoPendente = 40
        }
        #endregion
        #endregion
    }
}
