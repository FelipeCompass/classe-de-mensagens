/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/bju/geral/trunk/bjusrnxn_mensagens/pgm/bjusrnxn_GravaPonto.cs $
* Revisao        - $Revision: 7710 $
*/
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Relatorios;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Bergs.Pwx.Pwxoiexn.MM3;
using System.Runtime.InteropServices;

namespace Bergs.Bju.Bjusrnxn
{
    /// <summary>Classe GravaPonto.</summary>
    public class GravaPonto :AplicacaoRegraNegocio
    {
        #region Métodos

        /// <summary>GravarPonto via TT</summary>
        public GravaPonto()
        {

        }

        /// <summary>
        /// GravaLog
        /// </summary>
        /// <param name="arquivo"></param>
        /// <param name="mensagem"></param>
        /// <param name="limparArquivo"></param>
        /// <returns></returns>
        public Retorno<Int32> GravaLog(String arquivo, String mensagem, Boolean limparArquivo)
        {
            try
            {
                return GravaLog(arquivo, mensagem, limparArquivo, true);
            }
            catch (Exception ex)
            {
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem(ex.Message));
            }
        }
        /// <summary>
        /// Grava log em um arquivo dentro do data
        /// </summary>
        /// <param name="arquivo"></param>
        /// <param name="mensagem"></param>
        /// <param name="limparArquivo"></param>
        /// <param name="usarRestricao"></param>
        public Retorno<Int32> GravaLog(String arquivo, String mensagem, Boolean limparArquivo, Boolean usarRestricao)
        {
            Boolean gravaLog = false;

            try
            {
                if(!usarRestricao)
                {
                    gravaLog = true;
                }
                else
                {
                    #region Verifica se o usuário possui restrição HTT
                    foreach(Pwx.Pwxoiexn.Pha.RestricaoAcesso restricoes in this.Infra.Usuario.RestricoesAcesso)
                    {
                        if("HTT".Equals(restricoes.Tipo))
                        {
                            gravaLog = true;
                            break;
                        }
                    }
                    #endregion
                }

                #region Gravar Log
                if(gravaLog)
                {
                    try
                    {
                        String caminho = String.Empty;

                        if (this.Infra.Sessao.Ambiente == Ambientes.Estacao)
                        {
                            caminho = @"C:";
                        }
                        else
                        {
                            caminho = @"E:";
                            caminho += @"\Pxh";
                        }

                        caminho += @"\Soft\Bju\Log\";

                        //String caminho = this.Infra.Produto.DiretorioFisico + @"\\Log\\";

                        using(System.IO.StreamWriter escritor = new System.IO.StreamWriter(caminho + arquivo, true, System.Text.Encoding.GetEncoding("ISO-8859-1")))
                        {
                            escritor.WriteLine(mensagem);
                            if(limparArquivo)
                            {
                                escritor.Flush();
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        String caminho = @"C:";
                        caminho += @"\temp\";
                        using(System.IO.StreamWriter escritor = new System.IO.StreamWriter(caminho + arquivo, true, System.Text.Encoding.GetEncoding("ISO-8859-1")))
                        {
                            escritor.WriteLine(ex.ToString());
                            if(limparArquivo)
                            {
                                escritor.Flush();
                            }
                        }
                    }
                }
                #endregion

                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            catch(Exception ex)
            {
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem(ex.Message));
            }
                
        }
        #endregion
    }
}