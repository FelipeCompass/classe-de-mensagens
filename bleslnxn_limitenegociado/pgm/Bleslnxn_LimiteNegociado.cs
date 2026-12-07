/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/bleslnxn_limitenegociado/pgm/Bleslnxn_LimiteNegociado.cs $
* Revisao        - $Revision: 15958 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blesmsxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.Relatorios;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Bergs.Ble.Bleslnxn
{
    /// <summary>Classe que possui as regras de negócio para o acesso da tabela LIMITE_NEGOCIADO da base de dados BLE.</summary>
    public class LimiteNegociado : AplicacaoRegraNegocio
    {
        #region Constantes
        /// <summary>(Pwxwcoxn_FileView.aspx) Ferramenta de abrir arquivos da infra.</summary>
        const String ABRIDOR_ARQUIVOS_INFRA = "/bergs/link/Pwxwcoxn_FileView.aspx?arquivo=";
        /// <summary>Propostas assinadas pelo cliente via app.</summary>
        const String OPERADOR_APP = "W00032";
        #endregion

        #region METODOS PUBLICOS

        #region METODOS BLE

        /// <summary>Altera registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> Alterar(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                #region CAMPOS OBRIGATORIOS
                //Valida que os campos que fazem parte da chave primí¡ria foram informados
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toLimiteNegociado.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Int32> alteracaoLimiteNegociado;

                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                #region Validar assinatura junto ao BJE
                if (toLimiteNegociado.AssinaturaDigital.TemConteudo)
                {
                    Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                    Retorno<TOBjeAssinaturaDigital> validacaoAssinatura = rnComunicacao.BjeValidarAssinaturaDigital(toLimiteNegociado.AssinaturaDigital.LerConteudoOuPadrao());
                    if (!validacaoAssinatura.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(validacaoAssinatura.Mensagem);
                    }

                    #region Complementa toLimiteNegociado
                    if (validacaoAssinatura.Dados.CodOperador.TemConteudo)
                    {
                        toLimiteNegociado.CodOperadorAssin = validacaoAssinatura.Dados.CodOperador;
                        toLimiteNegociado.CodOperadorReg = validacaoAssinatura.Dados.CodOperador;
                    }
                    else
                    {
                        toLimiteNegociado.CodOperadorAssin = this.Infra.Usuario.Matricula;
                        toLimiteNegociado.CodOperadorReg = this.Infra.Usuario.Matricula;
                    }
                    #endregion
                }
                #endregion

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    alteracaoLimiteNegociado = bdLimiteNegociado.Alterar(toLimiteNegociado);
                    if (!alteracaoLimiteNegociado.OK)
                    {
                        return alteracaoLimiteNegociado;
                    }
                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(alteracaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem("Alteração"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Conta quantidade de registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int64> Contar(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Int64> contagemLimiteNegociado;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                contagemLimiteNegociado = bdLimiteNegociado.Contar(toLimiteNegociado);
                if (!contagemLimiteNegociado.OK)
                {
                    return contagemLimiteNegociado;
                }

                return this.Infra.RetornarSucesso(contagemLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int64>(ex);
            }
        }

        /// <summary>Exclui registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> Excluir(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Int32> exclusaoLimiteNegociado;

                #region CAMPOS OBRIGATORIOS
                //Valida que os campos que fazem parte da chave primária foram informados
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                //Valida que o campo que mantém o controle de acessos concorrentes foi informado
                if (!toLimiteNegociado.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    exclusaoLimiteNegociado = bdLimiteNegociado.Excluir(toLimiteNegociado);
                    if (!exclusaoLimiteNegociado.OK)
                    {
                        return exclusaoLimiteNegociado;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(exclusaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem("Exclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Cancela proposta junto ao sistema BWA.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <param name="toClienteProcBya">Transfer Object de entrada referente à tabela CLIENTE_PROC_BYA do sistema BYA.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> CancelarProposta(Blebtoxn.TOLimiteNegociado toLimiteNegociado, TOClienteProcBya toClienteProcBya)
        {
            String sChaveLog = "Bleslnxn_Cancelar_Proposta";
            String versao = "UDS045-07/10/2024";
            String codCliente = String.Concat(toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0'), toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0'));
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String sLogHTT = String.Empty;
            try
            {
                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Int32> alteracaoLimiteNegociado;

                #region Campos Obrigatórios
                //Valida que os campos que fazem parte da chave primária foram informados
                if (!toLimiteNegociado.IdDeferimento.TemConteudo)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ID_DEFERIMENTO"));
                }
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                // campo de controle de acesso concorrente (nesse caso, utilizado apenas para o método BwaCancelarProposta)
                if (!toLimiteNegociado.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                String xmlDados = Conversor.Serializar<Blebtoxn.TOLimiteNegociado>(toLimiteNegociado);
                rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Inicio. Versao='" + versao + "'. Dados=" + xmlDados);

                #region Instancia classes envolvidas
                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                #endregion

                rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Chamada GravaBTR BLE-BWA01: ID_DEFERIMENTO=" +
                    toLimiteNegociado.IdDeferimento + ". Proposta cancelada pelo usuário " + this.Infra.Usuario.Matricula);
                rnGenericas.GravaBTR(codCliente, "BLE-BWA01", "ID_DEFERIMENTO", toLimiteNegociado.IdDeferimento + ". Proposta cancelada pelo usuário " + this.Infra.Usuario.Matricula);

                //Cria escopo transacional para garantir atomicidade
                // Caso seja realmente necessário utilizar atomicidade com MM3, irá haver perda de precisão em campos com tipo TIMESTAMP na base de dados. 
                // Isto ocorre devido à utilização do conector adodb no lugar do conector específico para .NET.
                // Certifique-se de utilizar tipo <c>String</c> ao invés de <c>DateTime</c> para campos deste tipo, como UltAtualizacao.  
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional(true)) // atomicidade com MM3
                {
                    #region BwaCancelarProposta (somente se a proposta ainda não está encerrada)
                    if (!toLimiteNegociado.DtEncerramento.TemConteudo)
                    {
                        #region Popula TOBwaProposta
                        TOBwaProposta toBwaProposta = new TOBwaProposta();
                        toBwaProposta.IdProposta = toLimiteNegociado.IdDeferimento;
                        #endregion

                        #region Chama método BwaCancelarProposta
                        xmlDados = Conversor.Serializar<TOBwaProposta>(toBwaProposta);
                        rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Chamada Blesrgxn.BwaCancelarProposta=" + xmlDados);
                        Retorno<Int32> retornoBwa = rnGenericas.BwaCancelarProposta(toBwaProposta);
                        if (!retornoBwa.OK)
                        {
                            rnGenericas.GravaBTR(codCliente, "BLE-BWA01", "ID_DEFERIMENTO", toLimiteNegociado.IdDeferimento + ". Falha ao cancelar proposta no BWA. Motivo: " + retornoBwa.Mensagem.ParaUsuario);
                            rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Falha ao cancelar proposta no BWA. Motivo: " + retornoBwa.Mensagem.ParaUsuario);
                            return retornoBwa;
                        }
                        #endregion

                        #region Limpa campo ULT_ATUALIZACAO para o próximo alterar, pois o mesmo foi alterado no método acima E está dentro do escopo transacional, garantindo SAC
                        toLimiteNegociado.UltAtualizacao = new CampoObrigatorio<DateTime>();
                        #endregion
                    }
                    #endregion

                    #region Chama método Alterar da camada Q (sem enviar ULT_ATUALIZACAO, que foi alterado no método BwaCancelarProposta)
                    alteracaoLimiteNegociado = bdLimiteNegociado.Alterar(toLimiteNegociado);
                    if (!alteracaoLimiteNegociado.OK)
                    {
                        return alteracaoLimiteNegociado;
                    }
                    #endregion

                    #region Chama método BYAS98VW.Encerra_Processo do sistema BYA
                    toClienteProcBya.TransacaoOrigem = "Bleslnxn";
                    toClienteProcBya.MetodoOrigem = "CancelarProposta";
                    Blesyaxn.InterfaceBYA rnInterfaceBYA = this.Infra.InstanciarRN<Blesyaxn.InterfaceBYA>();
                    xmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                    rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Chamada Blesyaxn.EncerrarProcesso=" + xmlDados);
                    Retorno<Int32> retornoEncerramentoProcesso = rnInterfaceBYA.EncerrarProcesso(toClienteProcBya);
                    if (!retornoEncerramentoProcesso.OK)
                    {
                        rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Falha Blesyaxn.EncerrarProcesso. Motivo=" + retornoEncerramentoProcesso.Mensagem.ParaUsuario);
                        return retornoEncerramentoProcesso;
                    }
                    #endregion

                    escopo.EfetivarTransacao();
                    rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Fim");
                    return this.Infra.RetornarSucesso(alteracaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem("Cancelamento de Proposta"));
                }
            }
            catch (Exception ex)
            {
                rnGenericas.GravaPonto(sChaveLog, sLogHTT + "Exception. InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace);
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Imprime a tela de lista em um arquivo CSV.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente àtabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<String> ExportarCSV(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                String sArquivo = String.Format("LimiteContratado_{0}_{1}", this.Infra.Usuario.Matricula, DateTime.Now.ToString("yyyyMMddhhmmss"));
                String sEndArquivo = this.Infra.CaminhoRepositorioSistema + sArquivo + ".CSV";
                String sEndArquivoFinal = String.Concat(ABRIDOR_ARQUIVOS_INFRA, sEndArquivo);

                Retorno<List<Blebtoxn.TOLimiteNegociado>> listagem = this.Listar(toLimiteNegociado, null);
                if (!listagem.OK)
                {
                    return this.Infra.RetornarFalha<String>(listagem.Mensagem);
                }

                Formatador formatador = new Formatador();
                StringBuilder sCSV = new StringBuilder();
                Decimal dLgCtSugerido, dLgCtContratado;
                Int64 iQtdComprometimentoCartao;

                // monta cabeçalho
                sCSV.Append("CPF;Nome;Data;Risco;LG Crédito Máximo;LG Crédito Sugerido;LG Crédito Contratado;LG Cartão Sugerido;LG Cartão Contratado;Origem;Operador;Confirmação da Assinatura;\n");
                String sAssinatura = String.Empty;
                foreach (Blebtoxn.TOLimiteNegociado toRegistro in listagem.Dados)
                {
                    // CPF
                    sCSV.Append(String.Format(formatador, "{0:cpf}", toRegistro.CodClienteFormatado.ToString()));
                    sCSV.Append(";");

                    // Nome Cliente
                    sCSV.Append(toRegistro.NomeCliente.ToString());
                    sCSV.Append(";");

                    // Dthr Negociação LG
                    sCSV.Append(toRegistro.DthrNegociacaoLg.LerConteudoOuPadrao().ToString("dd/MM/yyyy"));
                    sCSV.Append(";");

                    // Classificação Risco
                    sCSV.Append(toRegistro.ClassificRisco.ToString().PadLeft(2, '0'));
                    sCSV.Append(";");

                    // Limite Max Calc
                    sCSV.Append(String.Format("\"{0}\"", String.Format(formatador, "{0:N}", toRegistro.LimiteMaxCalc.LerConteudoOuPadrao())));
                    sCSV.Append(";");

                    // Limite Global Calc
                    sCSV.Append(String.Format("\"{0}\"", String.Format(formatador, "{0:N}", toRegistro.LimiteGlobalCalc.LerConteudoOuPadrao())));
                    sCSV.Append(";");

                    // Limite Contratado
                    if ((toRegistro.SitNegociacao == 01) ||
                        (toRegistro.SitNegociacao == 03) ||
                        (toRegistro.SitNegociacao == 04) ||
                        (toRegistro.SitNegociacao == 05) ||
                        (toRegistro.SitNegociacao == 07) ||
                        (toRegistro.SitNegociacao == 12) ||
                        (toRegistro.SitNegociacao == 13) ||
                        (toRegistro.SitNegociacao == 14))
                    {
                        sCSV.Append(String.Format("\"{0}\"", String.Format(formatador, "{0:N}", 0)));
                    }
                    else
                    {
                        sCSV.Append(String.Format("\"{0}\"", String.Format(formatador, "{0:N}", toRegistro.LimiteContratado.LerConteudoOuPadrao())));
                    }
                    sCSV.Append(";");

                    // calcula LgCtSugerido e LgCtContratado
                    dLgCtSugerido = 0;
                    dLgCtContratado = 0;
                    iQtdComprometimentoCartao = this.ContarComprometimentoCartao(toRegistro);
                    if (iQtdComprometimentoCartao > 0)
                    {
                        dLgCtSugerido = toRegistro.LgCtSugerido.LerConteudoOuPadrao();
                        if ((toRegistro.SitNegociacao == 01) ||
                            (toRegistro.SitNegociacao == 03) ||
                            (toRegistro.SitNegociacao == 04) ||
                            (toRegistro.SitNegociacao == 05) ||
                            (toRegistro.SitNegociacao == 07) ||
                            (toRegistro.SitNegociacao == 12) ||
                            (toRegistro.SitNegociacao == 13) ||
                            (toRegistro.SitNegociacao == 14))
                        {
                            dLgCtContratado = 0;
                        }
                        else
                        {
                            dLgCtContratado = toRegistro.LgCtContratado.LerConteudoOuPadrao();
                        }
                    }
                    sCSV.Append(String.Format("\"{0}\"", String.Format(formatador, "{0:N}", dLgCtSugerido)));
                    sCSV.Append(";");

                    sCSV.Append(String.Format("\"{0}\"", String.Format(formatador, "{0:N}", dLgCtContratado)));
                    sCSV.Append(";");

                    // Sigla Sistema Origem
                    sCSV.Append(toRegistro.SiglaSistemaOrig.ToString());
                    sCSV.Append(";");

                    // Operador
                    sCSV.Append(toRegistro.CodOperador.ToString());
                    sCSV.Append(";");

                    // Confirmação da Assinatura
                    sAssinatura = toRegistro.CodOperadorAssin.TemConteudo ? toRegistro.CodOperadorAssin.ToString() : String.Empty;
                    sAssinatura = (sAssinatura == OPERADOR_APP) ? "PELO CLIENTE" : sAssinatura;
                    sCSV.Append(sAssinatura);
                    sCSV.Append(";");

                    // nova linha
                    sCSV.Append("\n");
                }

                using (StreamWriter sWriter = new StreamWriter(sEndArquivo, false, Encoding.UTF8))
                {
                    sWriter.Write(sCSV.ToString());
                }

                return this.Infra.RetornarSucesso(sEndArquivoFinal, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                if (ex.HResult == -2146233088)
                {
                    //exception pitbull
                    return this.Infra.RetornarFalha<String>(new MensagensBLE(MensagensBLE.IdsRN.RestrinjaFiltroBYA));
                }
                else
                {
                    return this.Infra.TratarExcecao<String>(ex);
                }
            }
        }

        /// <summary>Gera relatório da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta e o nome do relatório gerado, ou as informações de erro.</returns>
        public virtual Retorno<String> Imprimir(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                Retorno<List<Blebtoxn.TOLimiteNegociado>> listagemLimiteNegociado;
                StringBuilder linha;

                //Lista registros da tabela
                listagemLimiteNegociado = this.Listar(toLimiteNegociado, null);
                if (!listagemLimiteNegociado.OK)
                {
                    return this.Infra.RetornarFalha<List<Blebtoxn.TOLimiteNegociado>, String>(listagemLimiteNegociado);
                }

                //Monta relatório com os dados da listagem
                using (RelatorioPadrao relatorio = new RelatorioPadrao(this.Infra))
                {
                    //Define colunas do relatório
                    relatorio.Colunas.Add(new Coluna("AGENCIA_OPERADOR", 2));
                    relatorio.Colunas.Add(new Coluna("AGE_CONCESSAO", 2));
                    relatorio.Colunas.Add(new Coluna("AGE_CONTA_CORR", 2));
                    relatorio.Colunas.Add(new Coluna("CLASSIFIC_RISCO", 2));
                    relatorio.Colunas.Add(new Coluna("CLASSIF_RISCO_MIX", 2));
                    relatorio.Colunas.Add(new Coluna("COD_ALCADA", 2));
                    relatorio.Colunas.Add(new Coluna("COD_CONTA_MAE", 8));
                    relatorio.Colunas.Add(new Coluna("COD_CONTRATO", 2));
                    relatorio.Colunas.Add(new Coluna("COD_OPERADOR", 6));
                    relatorio.Colunas.Add(new Coluna("COD_OPERADOR_ENC", 6));
                    relatorio.Colunas.Add(new Coluna("COD_OPERADOR_REG", 6));
                    relatorio.Colunas.Add(new Coluna("COD_TP_PERFIL", 5));
                    relatorio.Colunas.Add(new Coluna("COD_TP_PERFIL_MIX", 5));
                    relatorio.Colunas.Add(new Coluna("CTA_CONCESSAO", 4));
                    relatorio.Colunas.Add(new Coluna("CTA_CONTA_CORR", 4));
                    relatorio.Colunas.Add(new Coluna("DTHR_CALCULO_LG", 26));
                    relatorio.Colunas.Add(new Coluna("DTHR_NEGOCIACAO_LG", 26));
                    relatorio.Colunas.Add(new Coluna("DT_ASSINAT_ADESAO", 26));
                    relatorio.Colunas.Add(new Coluna("DT_DEFERIMENTO", 26));
                    relatorio.Colunas.Add(new Coluna("DT_DISTRIBUICAO", 26));
                    relatorio.Colunas.Add(new Coluna("DT_ENCERRAMENTO", 26));
                    relatorio.Colunas.Add(new Coluna("DT_ULT_IMPR_ADESAO", 26));
                    relatorio.Colunas.Add(new Coluna("ESP_CONCESSAO", 2));
                    relatorio.Colunas.Add(new Coluna("ESP_CONTA_CORR", 2));
                    relatorio.Colunas.Add(new Coluna("IND_CLI_ESPECIAL", 1));
                    relatorio.Colunas.Add(new Coluna("IND_CTR_VOLTA_BYA", 1));
                    relatorio.Colunas.Add(new Coluna("IND_POSSUI_STATUS", 1));
                    relatorio.Colunas.Add(new Coluna("LIMITE_CONTRATADO", 17));
                    relatorio.Colunas.Add(new Coluna("LIMITE_DEFERIDO", 17));
                    relatorio.Colunas.Add(new Coluna("LIMITE_GLOBAL_CALC", 17));
                    relatorio.Colunas.Add(new Coluna("LIMITE_MAX_CALC", 17));
                    relatorio.Colunas.Add(new Coluna("LIMITE_MIN_CALC", 17));
                    relatorio.Colunas.Add(new Coluna("LIM_GLOBAL_NEGOC", 17));
                    relatorio.Colunas.Add(new Coluna("NC_CLIENTE", 2));
                    relatorio.Colunas.Add(new Coluna("NUM2_CLIENTE", 2));
                    relatorio.Colunas.Add(new Coluna("NUMUNI_BLU_SEQ", 4));
                    relatorio.Colunas.Add(new Coluna("NUM_CLIENTE", 4));
                    relatorio.Colunas.Add(new Coluna("PERC_VARIACAO_LG", 9));
                    relatorio.Colunas.Add(new Coluna("SIGLA_SISTEMA_ORIG", 3));
                    relatorio.Colunas.Add(new Coluna("SIT_DEFERIMENTO", 1));
                    relatorio.Colunas.Add(new Coluna("SIT_NEGOCIACAO", 2));
                    relatorio.Colunas.Add(new Coluna("TIPO_CONCESSAO", 1));
                    relatorio.Colunas.Add(new Coluna("TIPO_ENQUADRAMENTO", 1));
                    relatorio.Colunas.Add(new Coluna("TIPO_PESSOA", 1));
                    relatorio.Colunas.Add(new Coluna("ULT_ATUALIZACAO", 26));

                    linha = new StringBuilder();
                    //Monta linhas do relatório
                    foreach (Blebtoxn.TOLimiteNegociado toSaida in listagemLimiteNegociado.Dados)
                    {
                        linha.Append(toSaida.AgenciaOperador.ToString().PadRight(relatorio.Colunas["AGENCIA_OPERADOR"].Tamanho));
                        linha.Append(toSaida.AgeContaCorr.ToString().PadRight(relatorio.Colunas["AGE_CONTA_CORR"].Tamanho));
                        linha.Append(toSaida.ClassificRisco.ToString().PadRight(relatorio.Colunas["CLASSIFIC_RISCO"].Tamanho));
                        linha.Append(toSaida.ClassifRiscoMix.ToString().PadRight(relatorio.Colunas["CLASSIF_RISCO_MIX"].Tamanho));
                        linha.Append(toSaida.CodAlcada.ToString().PadRight(relatorio.Colunas["COD_ALCADA"].Tamanho));
                        linha.Append(toSaida.CodContaMae.ToString().PadRight(relatorio.Colunas["COD_CONTA_MAE"].Tamanho));
                        linha.Append(toSaida.CodContrato.ToString().PadRight(relatorio.Colunas["COD_CONTRATO"].Tamanho));
                        linha.Append(toSaida.CodOperador.ToString().PadRight(relatorio.Colunas["COD_OPERADOR"].Tamanho));
                        linha.Append(toSaida.CodOperadorEnc.ToString().PadRight(relatorio.Colunas["COD_OPERADOR_ENC"].Tamanho));
                        linha.Append(toSaida.CodTpPerfil.ToString().PadRight(relatorio.Colunas["COD_TP_PERFIL"].Tamanho));
                        linha.Append(toSaida.CodTpPerfilMix.ToString().PadRight(relatorio.Colunas["COD_TP_PERFIL_MIX"].Tamanho));
                        linha.Append(toSaida.CtaContaCorr.ToString().PadRight(relatorio.Colunas["CTA_CONTA_CORR"].Tamanho));
                        linha.Append(toSaida.DthrCalculoLg.ToString().PadRight(relatorio.Colunas["DTHR_CALCULO_LG"].Tamanho));
                        linha.Append(toSaida.DthrNegociacaoLg.ToString().PadRight(relatorio.Colunas["DTHR_NEGOCIACAO_LG"].Tamanho));
                        linha.Append(toSaida.DtAssinatAdesao.ToString().PadRight(relatorio.Colunas["DT_ASSINAT_ADESAO"].Tamanho));
                        linha.Append(toSaida.DtDeferimento.ToString().PadRight(relatorio.Colunas["DT_DEFERIMENTO"].Tamanho));
                        linha.Append(toSaida.DtDistribuicao.ToString().PadRight(relatorio.Colunas["DT_DISTRIBUICAO"].Tamanho));
                        linha.Append(toSaida.DtEncerramento.ToString().PadRight(relatorio.Colunas["DT_ENCERRAMENTO"].Tamanho));
                        linha.Append(toSaida.DtUltImprAdesao.ToString().PadRight(relatorio.Colunas["DT_ULT_IMPR_ADESAO"].Tamanho));
                        linha.Append(toSaida.EspContaCorr.ToString().PadRight(relatorio.Colunas["ESP_CONTA_CORR"].Tamanho));
                        linha.Append(toSaida.IndCliEspecial.ToString().PadRight(relatorio.Colunas["IND_CLI_ESPECIAL"].Tamanho));
                        linha.Append(toSaida.IndCtrVoltaBya.ToString().PadRight(relatorio.Colunas["IND_CTR_VOLTA_BYA"].Tamanho));
                        linha.Append(toSaida.IndPossuiStatus.ToString().PadRight(relatorio.Colunas["IND_POSSUI_STATUS"].Tamanho));
                        linha.Append(toSaida.LimiteContratado.ToString().PadRight(relatorio.Colunas["LIMITE_CONTRATADO"].Tamanho));
                        linha.Append(toSaida.LimiteDeferido.ToString().PadRight(relatorio.Colunas["LIMITE_DEFERIDO"].Tamanho));
                        linha.Append(toSaida.LimiteGlobalCalc.ToString().PadRight(relatorio.Colunas["LIMITE_GLOBAL_CALC"].Tamanho));
                        linha.Append(toSaida.LimiteMaxCalc.ToString().PadRight(relatorio.Colunas["LIMITE_MAX_CALC"].Tamanho));
                        linha.Append(toSaida.LimiteMinCalc.ToString().PadRight(relatorio.Colunas["LIMITE_MIN_CALC"].Tamanho));
                        linha.Append(toSaida.LimGlobalNegoc.ToString().PadRight(relatorio.Colunas["LIM_GLOBAL_NEGOC"].Tamanho));
                        linha.Append(toSaida.NcCliente.ToString().PadRight(relatorio.Colunas["NC_CLIENTE"].Tamanho));
                        linha.Append(toSaida.Num2Cliente.ToString().PadRight(relatorio.Colunas["NUM2_CLIENTE"].Tamanho));
                        linha.Append(toSaida.NumuniBluSeq.ToString().PadRight(relatorio.Colunas["NUMUNI_BLU_SEQ"].Tamanho));
                        linha.Append(toSaida.NumCliente.ToString().PadRight(relatorio.Colunas["NUM_CLIENTE"].Tamanho));
                        linha.Append(toSaida.PercVariacaoLg.ToString().PadRight(relatorio.Colunas["PERC_VARIACAO_LG"].Tamanho));
                        linha.Append(toSaida.SiglaSistemaOrig.ToString().PadRight(relatorio.Colunas["SIGLA_SISTEMA_ORIG"].Tamanho));
                        linha.Append(toSaida.SitDeferimento.ToString().PadRight(relatorio.Colunas["SIT_DEFERIMENTO"].Tamanho));
                        linha.Append(toSaida.SitNegociacao.ToString().PadRight(relatorio.Colunas["SIT_NEGOCIACAO"].Tamanho));
                        linha.Append(toSaida.TipoConcessao.ToString().PadRight(relatorio.Colunas["TIPO_CONCESSAO"].Tamanho));
                        linha.Append(toSaida.TipoEnquadramento.ToString().PadRight(relatorio.Colunas["TIPO_ENQUADRAMENTO"].Tamanho));
                        linha.Append(toSaida.TipoPessoa.ToString().PadRight(relatorio.Colunas["TIPO_PESSOA"].Tamanho));
                        linha.Append(toSaida.UltAtualizacao.ToString().PadRight(relatorio.Colunas["ULT_ATUALIZACAO"].Tamanho));

                        relatorio.AdicionarLinha(linha.ToString());
                        linha.Length = 0;
                    }

                    return this.Infra.RetornarSucesso(relatorio.NomeArquivoVirtual, new OperacaoRealizadaMensagem());
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<String>(ex);
            }
        }

        /// <summary>Inclui registro na tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> Incluir(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Int32> inclusaoLimiteNegociado;

                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.AgenciaOperador.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("AGENCIA_OPERADOR"));
                }
                if (!toLimiteNegociado.AgeContaCorr.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("AGE_CONTA_CORR"));
                }
                if (!toLimiteNegociado.ClassificRisco.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("CLASSIFIC_RISCO"));
                }
                if (!toLimiteNegociado.ClassifRiscoMix.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("CLASSIF_RISCO_MIX"));
                }
                if (!toLimiteNegociado.CodAlcada.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_ALCADA"));
                }
                if (!toLimiteNegociado.CodContaMae.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_CONTA_MAE"));
                }
                if (!toLimiteNegociado.CodContrato.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_CONTRATO"));
                }
                if (!toLimiteNegociado.CodTpPerfil.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_TP_PERFIL"));
                }
                if (!toLimiteNegociado.CodTpPerfilMix.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_TP_PERFIL_MIX"));
                }
                if (!toLimiteNegociado.CtaContaCorr.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("CTA_CONTA_CORR"));
                }
                if (!toLimiteNegociado.DthrCalculoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_CALCULO_LG"));
                }
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toLimiteNegociado.DtUltImprAdesao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DT_ULT_IMPR_ADESAO"));
                }
                if (!toLimiteNegociado.EspContaCorr.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ESP_CONTA_CORR"));
                }
                if (!toLimiteNegociado.IndCliEspecial.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("IND_CLI_ESPECIAL"));
                }
                if (!toLimiteNegociado.IndCtrVoltaBya.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("IND_CTR_VOLTA_BYA"));
                }
                if (!toLimiteNegociado.IndPossuiStatus.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("IND_POSSUI_STATUS"));
                }
                if (!toLimiteNegociado.LimiteContratado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_CONTRATADO"));
                }
                if (!toLimiteNegociado.LimiteDeferido.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_DEFERIDO"));
                }
                if (!toLimiteNegociado.LimiteGlobalCalc.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_GLOBAL_CALC"));
                }
                if (!toLimiteNegociado.LimiteMaxCalc.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_MAX_CALC"));
                }
                if (!toLimiteNegociado.LimiteMinCalc.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_MIN_CALC"));
                }
                if (!toLimiteNegociado.LimGlobalNegoc.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIM_GLOBAL_NEGOC"));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NC_CLIENTE"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NumuniBluSeq.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUMUNI_BLU_SEQ"));
                }
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.SiglaSistemaOrig.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("SIGLA_SISTEMA_ORIG"));
                }
                if (!toLimiteNegociado.SitDeferimento.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("SIT_DEFERIMENTO"));
                }
                if (!toLimiteNegociado.SitNegociacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("SIT_NEGOCIACAO"));
                }
                if (!toLimiteNegociado.TipoConcessao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_CONCESSAO"));
                }
                if (!toLimiteNegociado.TipoEnquadramento.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_ENQUADRAMENTO"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                #endregion

                if (!toLimiteNegociado.CodOperador.FoiSetado)
                {
                    toLimiteNegociado.CodOperador = this.Infra.Usuario.Matricula;
                }

                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    inclusaoLimiteNegociado = bdLimiteNegociado.Incluir(toLimiteNegociado);
                    if (!inclusaoLimiteNegociado.OK)
                    {
                        return inclusaoLimiteNegociado;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(inclusaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem("Inclusí£o"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Lista registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<Blebtoxn.TOLimiteNegociado>> Listar(Blebtoxn.TOLimiteNegociado toLimiteNegociado, TOPaginacao toPaginacao)
        {
            try
            {
                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<List<Blebtoxn.TOLimiteNegociado>> listagemLimiteNegociado;

                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                listagemLimiteNegociado = bdLimiteNegociado.Listar(toLimiteNegociado, toPaginacao);
                if (!listagemLimiteNegociado.OK)
                {
                    return listagemLimiteNegociado;
                }

                #region Obtém ClienteProcBya (para saber se precisa colorir a escrita da linha em vermelho na tela)
                if (toLimiteNegociado.IndObterClienteProcBya.TemConteudo && toLimiteNegociado.IndObterClienteProcBya == Bergs.Ble.Blebtoxn.SimNao.Sim)
                {
                    Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                    Retorno<TOClienteProcBya> obtencaoClienteProcBya = null;
                    TOClienteProcBya toClienteProcBya = null;

                    foreach (Blebtoxn.TOLimiteNegociado toRegistro in listagemLimiteNegociado.Dados)
                    {
                        #region Popula TOClienteProcBya
                        toClienteProcBya = new TOClienteProcBya();
                        toClienteProcBya.NumCliente = toRegistro.NumCliente;
                        toClienteProcBya.Num2Cliente = toRegistro.Num2Cliente;
                        toClienteProcBya.NcCliente = toRegistro.NcCliente;
                        toClienteProcBya.TipoPessoa = toRegistro.TipoPessoa;
                        #endregion

                        #region Chama método Blesexxn.Comunicacao.ByaClienteProcessoObter 
                        obtencaoClienteProcBya = rnComunicacao.ByaClienteProcessoObter(toClienteProcBya);
                        if (!obtencaoClienteProcBya.OK)
                        {
                            toRegistro.ClienteProcBya = new CampoOpcional<TOClienteProcBya>();
                        }
                        else
                        {
                            toRegistro.ClienteProcBya = obtencaoClienteProcBya.Dados;
                        }
                        #endregion
                    }
                }
                #endregion

                return this.Infra.RetornarSucesso(listagemLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<Blebtoxn.TOLimiteNegociado>>(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Blebtoxn.TOLimiteNegociado> Obter(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                #endregion

                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Blebtoxn.TOLimiteNegociado> obtencaoLimiteNegociado;
                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                obtencaoLimiteNegociado = bdLimiteNegociado.Obter(toLimiteNegociado);
                if (!obtencaoLimiteNegociado.OK)
                {
                    return obtencaoLimiteNegociado;
                }
                return this.Infra.RetornarSucesso(obtencaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Blebtoxn.TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Blebtoxn.TOLimiteNegociado> ObterUltimaNegociacao(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                #endregion

                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Blebtoxn.TOLimiteNegociado> obtencaoLimiteNegociado;
                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                obtencaoLimiteNegociado = bdLimiteNegociado.ObterUltimaNegociacao(toLimiteNegociado);
                if (!obtencaoLimiteNegociado.OK)
                {
                    return obtencaoLimiteNegociado;
                }
                return this.Infra.RetornarSucesso(obtencaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Blebtoxn.TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Obtém proposta anterior da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Blebtoxn.TOLimiteNegociado> ObterNegociacaoAnterior(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                #endregion

                Retorno<Blebtoxn.TOLimiteNegociado> obtencaoLimiteNegociado = this.ObterUltimaNegociacao(toLimiteNegociado);
                if (!obtencaoLimiteNegociado.OK)
                {
                    return obtencaoLimiteNegociado;
                }

                return this.Infra.RetornarSucesso(obtencaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Blebtoxn.TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toControleCliente">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> DesmarcarContratacaoMobile(Blebtoxn.TOControleCliente toControleCliente)
        {
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String chaveLog = "Bleslnxn_Desmarcar_Contratacao_Mobile";
            String nomeRotina = "DesmarcarContratacaoMobile";
            String gravaPonto = String.Empty;
            try
            {
                #region CAMPOS OBRIGATORIOS
                gravaPonto = "10";
                if (!toControleCliente.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                gravaPonto = "20";
                if (!toControleCliente.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                gravaPonto = "30";
                if (!toControleCliente.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                gravaPonto = "40";
                if (!toControleCliente.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_PROD_CRED"));
                }
                #endregion

                String xmlDesmarcarContratacaoMobile = Conversor.Serializar<Blebtoxn.TOControleCliente>(toControleCliente);
                gravaPonto = "50";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Inicio=" + xmlDesmarcarContratacaoMobile, gravaPonto);

                Blebtoxn.TOControleCliente toEncerramento = new Blebtoxn.TOControleCliente();
                toEncerramento = Conversor.DeserializarParaTO<Blebtoxn.TOControleCliente>(xmlDesmarcarContratacaoMobile);
                Blesb9xn.ControleCliente rnControleCliente = this.Infra.InstanciarRN<Blesb9xn.ControleCliente>();

                Blebt0xn.TOControleCliente toDesmarcar = new Blebt0xn.TOControleCliente();
                gravaPonto = "60";
                if (toEncerramento.CodProdCred == 1)
                {
                    toDesmarcar.LimiteContaApp = Blebt0xn.SimNao.Nao;
                }
                gravaPonto = "70";
                if (toEncerramento.CodProdCred == 2)
                {
                    toDesmarcar.C1mApp = Blebt0xn.SimNao.Nao;
                }
                gravaPonto = "80";
                if (toEncerramento.CodProdCred == 3)
                {
                    toDesmarcar.CartaoCreditoApp = Blebt0xn.SimNao.Nao;
                }
                gravaPonto = "90";
                if (toEncerramento.CodProdCred == 31)
                {
                    toDesmarcar.PmtApp = Blebt0xn.SimNao.Nao;
                }
                gravaPonto = "100";
                toDesmarcar.NumCliente = toEncerramento.NumCliente;
                toDesmarcar.Num2Cliente = toEncerramento.Num2Cliente;
                toDesmarcar.NcCliente = toEncerramento.NcCliente;
                gravaPonto = "110";
                if (toEncerramento.TipoPessoa == TiposPessoa.Fisica)
                {
                    toDesmarcar.TipoPessoa = Blebt0xn.TipoPessoa.Fisica;
                }
                gravaPonto = "120";
                if (toEncerramento.TipoPessoa == TiposPessoa.Juridica)
                {
                    toDesmarcar.TipoPessoa = Blebt0xn.TipoPessoa.Juridica;
                }
                gravaPonto = "130";
                xmlDesmarcarContratacaoMobile = Conversor.Serializar<Blebt0xn.TOControleCliente>(toDesmarcar);

                gravaPonto = "140";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Chamada da rotina Blesb9xn.DesmarcarContratacaoMobile=" + xmlDesmarcarContratacaoMobile, gravaPonto);
                Retorno<Int32> retDesmarcar = rnControleCliente.DesmarcarContratacaoMobile(toDesmarcar);
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Retorno da rotina Blesb9xn.DesmarcarContratacaoMobile", gravaPonto);
                if (!retDesmarcar.OK)
                {
                    gravaPonto = "150";
                    return retDesmarcar;
                }
                gravaPonto = "160";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Fim", gravaPonto);
                return this.Infra.RetornarSucesso(retDesmarcar.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "CHEGOU EXCEÇÃO", gravaPonto);
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", gravaPonto);
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }
        #endregion

        #region METODOS BJP
        /// <summary>Metodo para Retornar parâmetros de envio para contrato BJP</summary>
        /// <param name="toBjpContrato">Transfer Object para chamada da rotina de impressí£o de contratos BJP.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<StringBuilder> BjpParametrosMixPF(TOBjpContrato toBjpContrato)
        {
            String sChaveLog = "Bleslnxn_Bjp_Parametros_Mix_PF";
            String sRotinaLog = "BjpParametrosMixPF";
            String sGravaPonto = String.Empty;
            String sLogHTT = String.Empty;
            String sXmlDados = String.Empty;
            String sGravaLogHTT = "NAO";
            String codCliente = String.Concat(toBjpContrato.NumCliente.ToString().PadLeft(9, '0'), toBjpContrato.NcCliente.ToString().PadLeft(2, '0'));
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VERIFICA ORIGEM CHAMADA
                String origemChamada = "NAO_INFORMADA";
                if (toBjpContrato.OrigemChamada.FoiSetado)
                {
                    if (toBjpContrato.OrigemChamada.TemConteudo)
                    {
                        origemChamada = toBjpContrato.OrigemChamada;
                    }
                }
                #endregion

                #region VERIFICA GRAVA_LOG_HTT
                if (toBjpContrato.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toBjpContrato.GravaLogHTT;
                    toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().GravaLogHTT = sGravaLogHTT;
                    if (sGravaLogHTT == "SIM")
                    {
                        sLogHTT = "«";
                    }
                }
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Inicio CodCliente='" + codCliente + "', GravaLogHTT='" + sGravaLogHTT + "'", "00");

                #region VARIÁVEIS DO TERMO MIX PF
                StringBuilder sbParametros = new StringBuilder(String.Empty);
                List<Blebtoxn.TOProdutoLimNegoc> produtos = toBjpContrato.ProdutosPF;
                String codigoLogEvento = "BLE-00230";
                Bleslnxn.LimiteNegociadoRotinas rnLimNegocRotinas = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociadoRotinas>();
                Blesm3xn.ChamadasMm3 rnChamadasMm3 = this.Infra.InstanciarRN<Blesm3xn.ChamadasMm3>();
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                String dthrNegociacaoLg = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CharDthrNegociacaoLg;
                Int16 codAlcada = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CodAlcada;
                Int16 sitNegociacao = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().SitNegociacao;
                Decimal codTpPerfilMix = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CodTpPerfilMix;
                Int16 classifRiscoMix = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().ClassifRiscoMix;
                String codContaMae = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CodContaMae;
                String tipoPessoa = toBjpContrato.TipoPessoa.Conteudo.ToString();
                String idPropostaBle = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().SiglaSistemaOrig +
                                                    toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().NumUnicoCredito;
                Decimal valorContratado = 0;
                Decimal valorSolicitado = 0;
                Retorno<DateTime> retConverter = null;
                Retorno<String> retBjpFormataValor = null;
                Retorno<Int32> retAlterarProdLimNegoc = null;

                #region VERIFICA DATA DO CONTRATO E VENCIMENTO
                DateTime dataContrato = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().DthrNegociacaoLg.LerConteudoOuPadrao();
                String dtInicioCalculo = dataContrato.ToString().Substring(0, 10);
                DateTime dataVencimento = dataContrato;
                #endregion

                #region CALCULA VENCIMENTO
                TOBluCalculaVencimento toBluCalculaVencimento = new TOBluCalculaVencimento();
                toBluCalculaVencimento.CodAgencia = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().AgeContaCorr);
                toBluCalculaVencimento.DtInicioCalculo = dtInicioCalculo;
                #endregion

                String ageContaCorr = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().AgeContaCorr).PadLeft(4, '0');
                String espContaCorr = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().EspContaCorr).PadLeft(2, '0');
                String ctaContaCorr = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CtaContaCorr).PadLeft(8, '0');

                String unidadeNegoc = String.Empty;
                String prazoNegoc = String.Empty;
                String vencimento = String.Empty;

                String nCodAge = ageContaCorr;
                String nCodEsp = espContaCorr;
                String nCodCta = ctaContaCorr;

                #region VERIFICAR SE HOUVE TRANSFERENCIA/FUSAO DE AGENCIAS
                String ageConcessao = String.Empty;
                String espConcessao = String.Empty;
                String ctaConcessao = String.Empty;
                if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().AgeConcessao.FoiSetado)
                {
                    if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().AgeConcessao.Conteudo != null)
                    {
                        ageConcessao = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().AgeConcessao).PadLeft(4, '0');
                    }
                }
                if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().EspConcessao.FoiSetado)
                {
                    if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().EspConcessao.Conteudo != null)
                    {
                        espConcessao = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().EspConcessao).PadLeft(2, '0');
                    }
                }
                if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().EspConcessao.FoiSetado)
                {
                    if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().EspConcessao.Conteudo != null)
                    {
                        ctaConcessao = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CtaConcessao).PadLeft(8, '0');
                    }
                }
                if (Convert.ToInt32(ageContaCorr) == 0)
                {
                    nCodAge = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().AgenciaOperador.ToString().PadLeft(4, '0');
                }
                if (ageConcessao != String.Empty)
                {
                    nCodAge = ageConcessao;
                }
                if (espConcessao != String.Empty)
                {
                    nCodEsp = espConcessao;
                }
                if (ctaConcessao != String.Empty)
                {
                    nCodCta = ctaConcessao;
                }
                String lCtaClt = String.Concat(nCodEsp.Substring(0, 2), ".", nCodCta.Substring(0, 6), ".", nCodCta.Substring(6, 1), "-", nCodCta.Substring(7, 1));
                #endregion

                #region VERIFICAR ECT_CONTRADO - BYA.CLIENTE_CAMPO
                String ectAtual = String.Empty;
                String indCorrentista = toBjpContrato.IndCorrentista;
                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Validar Chamada ByaClienteCampoObterEct('" + indCorrentista + "')", "10");
                if (indCorrentista == "SIM")
                {
                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada ByaClienteCampoObterEct", "14");
                    ectAtual = this.ByaClienteCampoObterEct(toBjpContrato.TOLimiteNegociado);
                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno ByaClienteCampoObterEct='" + ectAtual + "'", "18");
                    if (ectAtual == String.Empty)
                    {
                        String sRotina = "ByaClienteCampoObterEct";
                        String sCodRet = "90";
                        String sMsg = "Falha ao obter EXTRA CONTÁBIL atual.";
                        string[] oArgumentos = { sRotina, sCodRet, sMsg };
                        return this.Infra.RetornarFalha<StringBuilder>(new MensagensBLE(MensagensBLE.IdsRN.FalhaChamadaRotina, oArgumentos));
                    }
                }
                #endregion

                #region VARIAVEIS DOS PARAMETROS BJP
                String lmtChqes = "N";
                String lmtCreUm = "N";
                String lmtCrtCr = "N";
                String lmtCParc = "N";

                String vlrChqEs = String.Empty;
                String vlrChqEsSol = String.Empty;
                String vlrCreUm = String.Empty;
                String vlrCreUmSol = String.Empty;
                String vlrCrtCr = String.Empty;
                String vlrCrtCrSol = String.Empty;
                String vlrCParc = String.Empty;
                String vlrCParcSol = String.Empty;
                String vctChqes = String.Empty;
                String extCtBanriC = String.Empty;
                String indBanriC = "N";
                String vlrBanriC = String.Empty;
                String vctBanriC = DateTime.Today.ToString();
                Retorno<DateTime> retVencimento = rnLimNegocRotinas.BjpVencimentoProduto(dataVencimento, "A", "1");
                if (retVencimento.OK)
                {
                    vctBanriC = Convert.ToString(retVencimento.Dados).Substring(0, 10);
                }
                String vctCreUm = String.Empty;
                String vctCrtCr = String.Empty;
                String vctCParc = String.Empty;

                String diaCreUm = String.Empty;
                String diaCParc = String.Empty;

                String dtCtt = Convert.ToString(DateTime.Now).Substring(0, 10);
                if (toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().DtAssinatAdesao.FoiSetado)
                {
                    dtCtt = Convert.ToString(toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().DtAssinatAdesao.LerConteudoOuPadrao()).Substring(0, 10);
                }
                if (dtCtt == "01/01/0001" || dtCtt == "0001-01-01")
                {
                    dtCtt = Convert.ToString(DateTime.Now).Substring(0, 10);
                }
                #endregion

                #endregion

                #region LISTAR PRODUTOS - BLE.PRODUTO_LIM_NEGOC
                foreach (Blebtoxn.TOProdutoLimNegoc toProdutoLimNegoc in produtos)
                {
                    #region DADOS DO PRODUTO: CHEQUE ESPECIAL
                    if (toProdutoLimNegoc.CodProdCred.ToString() == "1" && toProdutoLimNegoc.SitProduto != "N" && toProdutoLimNegoc.SitProduto != "I")
                    {
                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "20");

                        #region VALOR CONTRATADO
                        valorContratado = toProdutoLimNegoc.VlrContratado;
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(valorContratado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrChqEs = Convert.ToString(valorContratado);
                        }
                        else
                        {
                            vlrChqEs = retBjpFormataValor.Dados;
                        }
                        #endregion

                        #region VALOR SOLICITADO
                        if (toBjpContrato.IndReimpressao == "R" || toBjpContrato.ExecutouValidarValores.TemConteudo && toBjpContrato.ExecutouValidarValores.LerConteudoOuPadrao() == "S")
                        {
                            sGravaPonto = "10";
                            valorSolicitado = toProdutoLimNegoc.VlrRegistrado;
                        }
                        else
                        {
                            if (toBjpContrato.IndReimpressao == "D")
                            {
                                sGravaPonto = "20";
                                valorSolicitado = toProdutoLimNegoc.VlrDeferido;
                            }
                            else
                            {
                                sGravaPonto = "30";
                                valorSolicitado = toProdutoLimNegoc.VlrNegociado;
                            }
                        }
                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Dados_BJP: IndReimpressao='" + toBjpContrato.IndReimpressao + "', valorSolicitado='" + valorSolicitado + "'", "30");
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(valorSolicitado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrChqEsSol = Convert.ToString(valorSolicitado);
                        }
                        else
                        {
                            vlrChqEsSol = retBjpFormataValor.Dados;
                        }
                        #endregion

                        #region VENCIMENTO
                        if (valorSolicitado > 0)
                        {
                            lmtChqes = "S";
                            indBanriC = "S";
                            extCtBanriC = Convert.ToString(toProdutoLimNegoc.EctProduto).PadLeft(2, '0');
                            vlrBanriC = Convert.ToString(valorContratado);
                            unidadeNegoc = toProdutoLimNegoc.UnidadeNegoc;
                            prazoNegoc = Convert.ToString(toProdutoLimNegoc.PrazoNegoc);

                            toBluCalculaVencimento.PrazoCalculo = prazoNegoc;
                            toBluCalculaVencimento.UnidadeCalculo = unidadeNegoc;
                            toBluCalculaVencimento.OrigemChamada = "BjpParametrosMixPF: Ponto 15";

                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.Rotina_BLUSVCK=" + Conversor.Serializar<TOBluCalculaVencimento>(toBluCalculaVencimento), "40");
                            Retorno<TOBluCalculaVencimento> retCalculaVcto = rnGenericas.Rotina_BLUSVCK(toBluCalculaVencimento);
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.Rotina_BLUSVCK=" + Conversor.Serializar<TOBluCalculaVencimento>(retCalculaVcto), "50");
                            if (!retCalculaVcto.OK)
                            {
                                retVencimento = rnLimNegocRotinas.BjpVencimentoProduto(dataVencimento, unidadeNegoc, prazoNegoc);
                                vctChqes = Convert.ToString(retVencimento.Dados).Substring(0, 10);
                            }
                            else
                            {
                                vencimento = String.Empty;
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(8, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(5, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(0, 4));
                                vctChqes = vencimento;
                            }
                        }
                        #endregion
                    }
                    #endregion

                    #region DADOS DO PRODUTO: C1M
                    if (toProdutoLimNegoc.CodProdCred.ToString() == "2" && toProdutoLimNegoc.SitProduto != "N" && toProdutoLimNegoc.SitProduto != "I")
                    {
                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "60");

                        #region VALOR CONTRATADO
                        valorContratado = toProdutoLimNegoc.VlrContratado;
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(valorContratado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrCreUm = Convert.ToString(valorContratado);
                        }
                        else
                        {
                            vlrCreUm = retBjpFormataValor.Dados;
                        }
                        #endregion

                        #region VALOR SOLICITADO
                        if (toBjpContrato.IndReimpressao == "R" || toBjpContrato.ExecutouValidarValores.TemConteudo && toBjpContrato.ExecutouValidarValores.LerConteudoOuPadrao() == "S")
                        {
                            valorSolicitado = toProdutoLimNegoc.VlrRegistrado;
                        }
                        else
                        {
                            if (toBjpContrato.IndReimpressao == "D")
                            {
                                valorSolicitado = toProdutoLimNegoc.VlrDeferido;
                            }
                            else
                            {
                                valorSolicitado = toProdutoLimNegoc.VlrNegociado;
                            }
                        }
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(valorSolicitado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrCreUmSol = Convert.ToString(valorSolicitado);
                        }
                        else
                        {
                            vlrCreUmSol = retBjpFormataValor.Dados;
                        }
                        #endregion

                        #region VENCIMENTO
                        if (valorSolicitado > 0)
                        {
                            lmtCreUm = "S";
                            unidadeNegoc = toProdutoLimNegoc.UnidadeNegoc;
                            prazoNegoc = Convert.ToString(toProdutoLimNegoc.PrazoNegoc);
                            toBluCalculaVencimento.PrazoCalculo = prazoNegoc;
                            toBluCalculaVencimento.UnidadeCalculo = unidadeNegoc;
                            toBluCalculaVencimento.OrigemChamada = "BjpParametrosMixPF: Ponto 50";

                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.Rotina_BLUSVCK=" + Conversor.Serializar<TOBluCalculaVencimento>(toBluCalculaVencimento), "70");
                            Retorno<TOBluCalculaVencimento> retCalculaVcto = rnGenericas.Rotina_BLUSVCK(toBluCalculaVencimento);
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.Rotina_BLUSVCK=" + Conversor.Serializar<TOBluCalculaVencimento>(retCalculaVcto), "80");
                            if (!retCalculaVcto.OK)
                            {
                                retVencimento = rnLimNegocRotinas.BjpVencimentoProduto(dataVencimento, unidadeNegoc, prazoNegoc);
                                vctCreUm = Convert.ToString(retVencimento.Dados).Substring(0, 10);
                            }
                            else
                            {
                                vencimento = String.Empty;
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(8, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(5, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(0, 4));
                                vctCreUm = vencimento;
                            }
                            if (toProdutoLimNegoc.DiaVcto == 0)
                            {
                                if (toBjpContrato.IndReimpressao == "S")
                                {
                                    #region BUSCA DIA VENCIMENTO BYA.HISTORICO_CAMPO
                                    TOByaHistoricoCliente toByaHistCliente = new TOByaHistoricoCliente();
                                    toByaHistCliente.NumCliente = toBjpContrato.NumCliente;
                                    toByaHistCliente.Num2Cliente = toBjpContrato.Num2Cliente;
                                    toByaHistCliente.NcCliente = toBjpContrato.NcCliente;
                                    toByaHistCliente.TipoPessoa = toBjpContrato.TipoPessoa;
                                    toByaHistCliente.CodProcesso = 10;
                                    toByaHistCliente.DthrInicioProc = toBjpContrato.DthrNegociacaoLg;

                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesexxn.ByaDthrInicioProcesso", "90");
                                    Retorno<TOByaHistoricoCliente> retHistoricoCliente = rnComunicacao.ByaDthrInicioProcesso(toByaHistCliente);
                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesexxn.ByaDthrInicioProcesso", "100");
                                    if (!retHistoricoCliente.OK)
                                    {
                                        diaCreUm = "00";
                                        String msgAuxiliar = "MSG=" + retHistoricoCliente.Mensagem.ParaOperador;
                                        msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDthrInicioProcesso";
                                        msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toByaHistCliente.NumCliente;
                                        msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toByaHistCliente.CodProcesso;
                                        msgAuxiliar = msgAuxiliar + "; DTHR_PROCESSO=" + toByaHistCliente.DthrInicioProc;
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, msgAuxiliar, "110");
                                        TOLogEvento toLogEvento = new TOLogEvento();
                                        toLogEvento.CodigoMensagem = codigoLogEvento;
                                        toLogEvento.ComplementoMensagem.Add(retHistoricoCliente.Mensagem.Identificador, msgAuxiliar);
                                        this.Infra.Auditoria.LogarEvento(toLogEvento);
                                    }
                                    else
                                    {
                                        TOByaHistoricoCampo toByaHistCampo = new TOByaHistoricoCampo();
                                        toByaHistCampo.NumCliente = toBjpContrato.NumCliente;
                                        toByaHistCampo.Num2Cliente = toBjpContrato.Num2Cliente;
                                        toByaHistCampo.TipoPessoa = toBjpContrato.TipoPessoa;
                                        toByaHistCampo.CodProcesso = 10;
                                        toByaHistCampo.CodProdCred = 2;
                                        toByaHistCampo.CodSeqCampo = 1;
                                        toByaHistCampo.DthrInicioProc = retHistoricoCliente.Dados.DthrInicioProc;

                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesexxn.ByaDiaVctoC1M", "120");
                                        Retorno<TOByaHistoricoCampo> retHistoricoCampo = rnComunicacao.ByaDiaVctoC1M(toByaHistCampo);
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesexxn.ByaDiaVctoC1M", "130");
                                        if (!retHistoricoCampo.OK)
                                        {
                                            diaCreUm = "00";
                                            String msgAuxiliar = "MSG=" + retHistoricoCampo.Mensagem.ParaOperador;
                                            msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDiaVctoC1M";
                                            msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toByaHistCampo.NumCliente;
                                            msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toByaHistCampo.CodProcesso;
                                            msgAuxiliar = msgAuxiliar + "; COD_PROD_CRED=" + toByaHistCampo.CodProdCred;
                                            msgAuxiliar = msgAuxiliar + "; COD_SEQ_CAMPO=" + toByaHistCampo.CodSeqCampo;
                                            msgAuxiliar = msgAuxiliar + "; DTHR_PROCESSO=" + toByaHistCampo.DthrInicioProc;
                                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, msgAuxiliar, "140");
                                            TOLogEvento toLogEvento = new TOLogEvento();
                                            toLogEvento.CodigoMensagem = codigoLogEvento;
                                            toLogEvento.ComplementoMensagem.Add(retHistoricoCampo.Mensagem.Identificador, msgAuxiliar);
                                            this.Infra.Auditoria.LogarEvento(toLogEvento);
                                        }
                                        else
                                        {
                                            diaCreUm = retHistoricoCampo.Dados.Conteudo.ToString().Trim().PadLeft(2, '0');

                                            #region Alterar DIA_VCTO na tabela BLE.PROD_LIM_NEGOC
                                            Blebtoxn.TOProdutoLimNegoc toAlterar = new Blebtoxn.TOProdutoLimNegoc();
                                            toAlterar.NumCliente = toProdutoLimNegoc.NumCliente;
                                            toAlterar.Num2Cliente = toProdutoLimNegoc.Num2Cliente;
                                            toAlterar.TipoPessoa = toProdutoLimNegoc.TipoPessoa;
                                            toAlterar.DthrNegociacaoLg = toBjpContrato.DthrNegociacaoLg;
                                            toAlterar.TipoProdCred = toProdutoLimNegoc.TipoProdCred;
                                            toAlterar.CodProdCred = toProdutoLimNegoc.CodProdCred;
                                            toAlterar.DiaVcto = Convert.ToInt16(diaCreUm);

                                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.ConverterDtHrStringToDateTime", "150");
                                            retConverter = rnGenericas.ConverterDtHrStringToDateTime(toProdutoLimNegoc.AuxUltAtualizacao);
                                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.ConverterDtHrStringToDateTime", "160");
                                            if (!retConverter.OK)
                                            {
                                                toAlterar.UltAtualizacao = toProdutoLimNegoc.DthrNegociacaoLg;
                                                TOLogEvento toLogEvento = new TOLogEvento();
                                                toLogEvento.CodigoMensagem = codigoLogEvento;
                                                toLogEvento.ComplementoMensagem.Add(retConverter.Mensagem.Identificador, retConverter.Mensagem.ParaOperador);
                                                this.Infra.Auditoria.LogarEvento(toLogEvento);
                                            }
                                            else
                                            {
                                                toAlterar.UltAtualizacao = retConverter.Dados;
                                            }
                                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesplxn.Alterar", "170");
                                            retAlterarProdLimNegoc = rnProdutoLimNegoc.Alterar(toAlterar);
                                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesplxn.Alterar", "180");
                                            if (!retAlterarProdLimNegoc.OK)
                                            {
                                                TOLogEvento toLogEvento = new TOLogEvento();
                                                toLogEvento.CodigoMensagem = codigoLogEvento;
                                                toLogEvento.ComplementoMensagem.Add(retAlterarProdLimNegoc.Mensagem.Identificador, retAlterarProdLimNegoc.Mensagem.ParaOperador);
                                                this.Infra.Auditoria.LogarEvento(toLogEvento);
                                                return this.Infra.RetornarFalha<StringBuilder>(retAlterarProdLimNegoc.Mensagem);
                                            }
                                            #endregion
                                        }
                                    }
                                    #endregion
                                }
                                else
                                {
                                    #region BUSCA DIA VENCIMENTO BYA.CLIENTE_CAMPO.OBTER
                                    TOClienteCampoBya toClienteCampoBya = new TOClienteCampoBya();
                                    toClienteCampoBya.NumCliente = toBjpContrato.NumCliente;
                                    toClienteCampoBya.Num2Cliente = toBjpContrato.Num2Cliente;
                                    toClienteCampoBya.TipoPessoa = toBjpContrato.TipoPessoa;
                                    toClienteCampoBya.CodProcesso = 10;
                                    toClienteCampoBya.CodProdCred = 2;
                                    toClienteCampoBya.CodSeqCampo = 1;

                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesexxn.ByaClienteCampoObter", "190");
                                    Retorno<TOClienteCampoBya> retObterClienteCampo = rnComunicacao.ByaClienteCampoObter(toClienteCampoBya);
                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesexxn.ByaClienteCampoObter", "200");
                                    if (!retObterClienteCampo.OK)
                                    {
                                        diaCreUm = "00";
                                        String msgAuxiliar = "MSG=" + retObterClienteCampo.Mensagem.ParaOperador;
                                        msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDiaVctoC1M";
                                        msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toClienteCampoBya.NumCliente;
                                        msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toClienteCampoBya.CodProcesso;
                                        msgAuxiliar = msgAuxiliar + "; COD_PROD_CRED=" + toClienteCampoBya.CodProdCred;
                                        msgAuxiliar = msgAuxiliar + "; COD_SEQ_CAMPO=" + toClienteCampoBya.CodSeqCampo;

                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, msgAuxiliar, "210");

                                        TOLogEvento toLogEvento = new TOLogEvento();
                                        toLogEvento.CodigoMensagem = codigoLogEvento;
                                        toLogEvento.ComplementoMensagem.Add(retObterClienteCampo.Mensagem.Identificador, msgAuxiliar);
                                        this.Infra.Auditoria.LogarEvento(toLogEvento);
                                    }
                                    else
                                    {
                                        diaCreUm = retObterClienteCampo.Dados.Conteudo.ToString().Trim().PadLeft(2, '0');

                                        #region Alterar DIA_VCTO na tabela BLE.PROD_LIM_NEGOC
                                        Blebtoxn.TOProdutoLimNegoc toAlterar = new Blebtoxn.TOProdutoLimNegoc();
                                        toAlterar.NumCliente = toProdutoLimNegoc.NumCliente;
                                        toAlterar.Num2Cliente = toProdutoLimNegoc.Num2Cliente;
                                        toAlterar.TipoPessoa = toProdutoLimNegoc.TipoPessoa;
                                        toAlterar.DthrNegociacaoLg = toBjpContrato.DthrNegociacaoLg;
                                        toAlterar.TipoProdCred = toProdutoLimNegoc.TipoProdCred;
                                        toAlterar.CodProdCred = toProdutoLimNegoc.CodProdCred;
                                        toAlterar.DiaVcto = Convert.ToInt16(diaCreUm);

                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.ConverterDtHrStringToDateTime", "220");
                                        retConverter = rnGenericas.ConverterDtHrStringToDateTime(toProdutoLimNegoc.AuxUltAtualizacao);
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.ConverterDtHrStringToDateTime", "230");
                                        if (!retConverter.OK)
                                        {
                                            toAlterar.UltAtualizacao = toProdutoLimNegoc.DthrNegociacaoLg;
                                            TOLogEvento toLogEvento = new TOLogEvento();
                                            toLogEvento.CodigoMensagem = codigoLogEvento;
                                            toLogEvento.ComplementoMensagem.Add(retConverter.Mensagem.Identificador, retConverter.Mensagem.ParaOperador);
                                            this.Infra.Auditoria.LogarEvento(toLogEvento);
                                        }
                                        else
                                        {
                                            toAlterar.UltAtualizacao = retConverter.Dados;
                                        }
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesplxn.Alterar", "240");
                                        retAlterarProdLimNegoc = rnProdutoLimNegoc.Alterar(toAlterar);
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesplxn.Alterar", "250");
                                        if (!retAlterarProdLimNegoc.OK)
                                        {
                                            TOLogEvento toLogEvento = new TOLogEvento();
                                            toLogEvento.CodigoMensagem = codigoLogEvento;
                                            toLogEvento.ComplementoMensagem.Add(retAlterarProdLimNegoc.Mensagem.Identificador, retAlterarProdLimNegoc.Mensagem.ParaOperador);
                                            this.Infra.Auditoria.LogarEvento(toLogEvento);
                                            return this.Infra.RetornarFalha<StringBuilder>(retAlterarProdLimNegoc.Mensagem);
                                        }
                                        #endregion
                                    }
                                    #endregion
                                }
                            }
                            else
                            {
                                diaCreUm = Convert.ToString(toProdutoLimNegoc.DiaVcto);
                            }
                        }
                        #endregion
                    }
                    #endregion

                    #region DADOS DO PRODUTO: CARTÃO DE CRÉDITO
                    if (toProdutoLimNegoc.CodProdCred.ToString() == "3" && toProdutoLimNegoc.SitProduto != "N" && toProdutoLimNegoc.SitProduto != "I")
                    {
                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "260");

                        #region VALOR CONTRATADO
                        valorContratado = toProdutoLimNegoc.VlrContratado;
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(valorContratado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrCrtCr = Convert.ToString(valorContratado);
                        }
                        else
                        {
                            vlrCrtCr = retBjpFormataValor.Dados;
                        }
                        #endregion

                        #region VALOR SOLICITADO
                        if (toBjpContrato.IndReimpressao == "R" || toBjpContrato.ExecutouValidarValores.TemConteudo && toBjpContrato.ExecutouValidarValores.LerConteudoOuPadrao() == "S")
                        {
                            valorSolicitado = toProdutoLimNegoc.VlrRegistrado;
                        }
                        else
                        {
                            if (toBjpContrato.IndReimpressao == "D")
                            {
                                valorSolicitado = toProdutoLimNegoc.VlrDeferido;
                            }
                            else
                            {
                                valorSolicitado = toProdutoLimNegoc.VlrNegociado;
                            }
                        }
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(valorSolicitado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrCrtCrSol = Convert.ToString(valorSolicitado);
                        }
                        else
                        {
                            vlrCrtCrSol = retBjpFormataValor.Dados;
                        }
                        #endregion

                        #region VENCIMENTO
                        if (valorSolicitado > 0)
                        {
                            lmtCrtCr = "S";
                            unidadeNegoc = toProdutoLimNegoc.UnidadeNegoc;
                            prazoNegoc = Convert.ToString(toProdutoLimNegoc.PrazoNegoc);
                            toBluCalculaVencimento.PrazoCalculo = prazoNegoc;
                            toBluCalculaVencimento.UnidadeCalculo = unidadeNegoc;
                            toBluCalculaVencimento.OrigemChamada = "BjpParametrosMixPF: Ponto 230";

                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.Rotina_BLUSVCK", "270");
                            Retorno<TOBluCalculaVencimento> retCalculaVcto = rnGenericas.Rotina_BLUSVCK(toBluCalculaVencimento);
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.Rotina_BLUSVCK", "280");
                            if (!retCalculaVcto.OK)
                            {
                                retVencimento = rnLimNegocRotinas.BjpVencimentoProduto(dataVencimento, unidadeNegoc, prazoNegoc);
                                vctCrtCr = Convert.ToString(retVencimento.Dados).Substring(0, 10);
                            }
                            else
                            {
                                vencimento = String.Empty;
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(8, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(5, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(0, 4));
                                vctCrtCr = vencimento;
                            }
                        }
                        #endregion
                    }
                    #endregion

                    #region DADOS DO PRODUTO: PARCELADOS
                    if (toProdutoLimNegoc.CodProdCred.ToString() == "31" && toProdutoLimNegoc.SitProduto != "N" && toProdutoLimNegoc.SitProduto != "I")
                    {
                        Retorno<TOBpvLimites> retornoBpv = null;
                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "290");

                        #region VALOR CONTRATADO PMT NO BPV [BLES99VW.VALOR_PMT_BPV]
                        Decimal limiteContratado = toProdutoLimNegoc.LimiteContratado;
                        retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(limiteContratado));
                        if (!retBjpFormataValor.OK)
                        {
                            vlrCParc = Convert.ToString(limiteContratado);
                        }
                        else
                        {
                            vlrCParc = retBjpFormataValor.Dados;
                        }
                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT +
                            "limiteContratado='" + limiteContratado + "', vlrCParc='" + vlrCParc + "' (" + toProdutoLimNegoc.CodProdCred + ")", "295");
                        #endregion

                        #region VALOR SOLICITADO PMT NO BPV [BLES99VW.VALOR_PMT_BPV]
                        Boolean buscarValorPmt = false;
                        Decimal limiteSolitado = 0;
                        Decimal parcelaSolitada = 0;
                        DateTime divLimNegocUltAtual = Convert.ToDateTime("0001-01-01");

                        #region LIMITE PMT - BLE.DIVISAO_LIM_NEGOC
                        Blesdlxn.DivisaoLimNegoc rnDivisaoLimNegoc = this.Infra.InstanciarRN<Blesdlxn.DivisaoLimNegoc>();
                        Blebtoxn.TODivisaoLimNegoc toDivisaoLimNegoc = new Blebtoxn.TODivisaoLimNegoc();
                        toDivisaoLimNegoc.NumCliente = toBjpContrato.NumCliente;
                        toDivisaoLimNegoc.Num2Cliente = toBjpContrato.Num2Cliente;
                        toDivisaoLimNegoc.TipoPessoa = tipoPessoa;
                        toDivisaoLimNegoc.DthrNegociacaoLg = toBjpContrato.DthrNegociacaoLg;
                        toDivisaoLimNegoc.TipoProdCred = "P";
                        #endregion

                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesdlxn.Obter", "300");
                        Retorno<Blebtoxn.TODivisaoLimNegoc> obterDivLimNegoc = rnDivisaoLimNegoc.Obter(toDivisaoLimNegoc);
                        if (!obterDivLimNegoc.OK)
                        {
                            buscarValorPmt = true;
                            vlrCParcSol = "0,00";
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Falha da rotina Blesdlxn.Obter. Msg=" + obterDivLimNegoc.Mensagem.ParaUsuario, "310");
                        }
                        else
                        {
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesdlxn.Obter", "320");
                            divLimNegocUltAtual = obterDivLimNegoc.Dados.UltAtualizacao;

                            if (toBjpContrato.IndReimpressao == "R" || toBjpContrato.ExecutouValidarValores.TemConteudo && toBjpContrato.ExecutouValidarValores.LerConteudoOuPadrao() == "S")
                            {
                                parcelaSolitada = toProdutoLimNegoc.VlrRegistrado;
                            }
                            else
                            {
                                if (toBjpContrato.IndReimpressao == "D")
                                {
                                    parcelaSolitada = toProdutoLimNegoc.VlrDeferido;
                                }
                                else
                                {
                                    parcelaSolitada = toProdutoLimNegoc.LimiteProdCred;
                                }
                            }
                        }
                        if (buscarValorPmt)
                        {
                            #region VALOR SOLICITADO PMT NO BPV [BLES99VW.VALOR_PMT_BPV]
                            TOBpvLimites toBpvSolicitado = new TOBpvLimites();
                            toBpvSolicitado.NumCliente = toBjpContrato.NumCliente;
                            toBpvSolicitado.Num2Cliente = toBjpContrato.Num2Cliente;
                            toBpvSolicitado.NcCliente = toBjpContrato.NcCliente;
                            toBpvSolicitado.TipoPessoa = toBjpContrato.TipoPessoa;
                            toBpvSolicitado.ClassificRisco = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().ClassificRisco;
                            toBpvSolicitado.ValorParcela = parcelaSolitada;
                            toBpvSolicitado.ClassifRiscoMix = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().ClassifRiscoMix;
                            toBpvSolicitado.CodTpPerfilMix = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CodTpPerfilMix;
                            toBpvSolicitado.CodTpPerfil = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CodTpPerfil;
                            toBpvSolicitado.CodContaMae = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().CodContaMae;
                            toBpvSolicitado.TipoConsulta = "C";

                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesm3xn.BpvLimitePmt", "330");
                            retornoBpv = rnChamadasMm3.BpvLimitePmt(toBpvSolicitado);
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesm3xn.BpvLimitePmt", "340");
                            if (!retornoBpv.OK)
                            {
                                String msgAuxiliar = "MSG=" + retornoBpv.Mensagem.ParaOperador;
                                msgAuxiliar = msgAuxiliar + "; METODO=blesm3xn.BpvLimitePmt";
                                msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toBpvSolicitado.NumCliente;
                                msgAuxiliar = msgAuxiliar + "; NC_CLIENTE=" + toBpvSolicitado.NcCliente;
                                msgAuxiliar = msgAuxiliar + "; CLASSIFIC_RISCO=" + toBpvSolicitado.ClassificRisco;
                                msgAuxiliar = msgAuxiliar + "; VALOR_PARCELA=" + toBpvSolicitado.ValorParcela;
                                msgAuxiliar = msgAuxiliar + "; CLASSIF_RISCO_MIX=" + toBpvSolicitado.ClassifRiscoMix;
                                msgAuxiliar = msgAuxiliar + "; COD_TP_PERFIL_MIX=" + toBpvSolicitado.CodTpPerfilMix;
                                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, msgAuxiliar, "350");
                                TOLogEvento toLogEvento = new TOLogEvento();
                                toLogEvento.CodigoMensagem = codigoLogEvento;
                                toLogEvento.ComplementoMensagem.Add(retornoBpv.Mensagem.Identificador, msgAuxiliar);
                                this.Infra.Auditoria.LogarEvento(toLogEvento);
                                return this.Infra.RetornarFalha<StringBuilder>(retornoBpv.Mensagem);
                            }
                            else
                            {
                                limiteSolitado = retornoBpv.Dados.ValorLimite;
                                String sValorSolicitado = limiteSolitado.ToString();
                                String[] oValor = sValorSolicitado.Split(',');
                                String vlrInteiro = oValor[0];
                                String vlrDecimal = "00";
                                if (oValor.Length > 1)
                                {
                                    vlrDecimal = oValor[1].PadRight(2, '0');
                                }
                                vlrCParcSol = String.Concat(vlrInteiro, ",", vlrDecimal);
                            }
                            #endregion
                        }
                        else
                        {
                            retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(parcelaSolitada));
                            if (!retBjpFormataValor.OK)
                            {
                                vlrCParcSol = Convert.ToString(parcelaSolitada);
                            }
                            else
                            {
                                vlrCParcSol = retBjpFormataValor.Dados;
                            }
                        }
                        if (Convert.ToDecimal(vlrCParcSol) > 0 && !buscarValorPmt)
                        {
                            #region PARCELA MAIOR QUE ZERO
                            retBjpFormataValor = rnLimNegocRotinas.BjpFormataValor(Convert.ToString(vlrCParcSol));
                            if (!retBjpFormataValor.OK)
                            {
                                vlrCParcSol = Convert.ToString(vlrCParcSol);
                            }
                            else
                            {
                                vlrCParcSol = retBjpFormataValor.Dados;
                            }
                            lmtCParc = "S";
                            unidadeNegoc = toProdutoLimNegoc.UnidadeNegoc;
                            prazoNegoc = Convert.ToString(toProdutoLimNegoc.PrazoNegoc);
                            toBluCalculaVencimento.PrazoCalculo = prazoNegoc;
                            toBluCalculaVencimento.UnidadeCalculo = unidadeNegoc;
                            toBluCalculaVencimento.OrigemChamada = "BjpParametrosMixPF: Ponto 300";

                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.Rotina_BLUSVCK", "360");
                            Retorno<TOBluCalculaVencimento> retCalculaVcto = rnGenericas.Rotina_BLUSVCK(toBluCalculaVencimento);
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.Rotina_BLUSVCK", "370");
                            if (!retCalculaVcto.OK)
                            {
                                retVencimento = rnLimNegocRotinas.BjpVencimentoProduto(dataVencimento, unidadeNegoc, prazoNegoc);
                                vctCParc = Convert.ToString(retVencimento.Dados).Substring(0, 10);
                            }
                            else
                            {
                                vencimento = String.Empty;
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(8, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(5, 2));
                                vencimento = String.Concat(vencimento, "/");
                                vencimento = String.Concat(vencimento, retCalculaVcto.Dados.DtCalculada.ToString().Substring(0, 4));
                                vctCParc = vencimento;
                            }

                            toDivisaoLimNegoc.VlrPmtContrato = limiteContratado;
                            toDivisaoLimNegoc.UltAtualizacao = divLimNegocUltAtual;
                            sXmlDados = Conversor.Serializar<TODivisaoLimNegoc>(toDivisaoLimNegoc);

                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesdlxn.Alterar=" + sXmlDados, "380");
                            Retorno<Int32> alterarDivLimNegoc = rnDivisaoLimNegoc.Alterar(toDivisaoLimNegoc);
                            rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesdlxn.Alterar", "390");
                            if (!alterarDivLimNegoc.OK)
                            {
                                String msgAuxiliar = "MSG=" + alterarDivLimNegoc.Mensagem.ParaOperador;
                                msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDiaVctoC1M";
                                msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toDivisaoLimNegoc.NumCliente;
                                msgAuxiliar = msgAuxiliar + "; DTHR_PROCESSO=" + toDivisaoLimNegoc.DthrNegociacaoLg;
                                msgAuxiliar = msgAuxiliar + "; TIPO_PROD_CRED=" + toDivisaoLimNegoc.TipoProdCred;

                                TOLogEvento toLogEvento = new TOLogEvento();
                                toLogEvento.CodigoMensagem = codigoLogEvento;
                                toLogEvento.ComplementoMensagem.Add(alterarDivLimNegoc.Mensagem.Identificador, msgAuxiliar);
                                this.Infra.Auditoria.LogarEvento(toLogEvento);
                            }
                            #endregion
                        }
                        #endregion

                        #region VENCIMENTO
                        if (toProdutoLimNegoc.DiaVcto == 0)
                        {
                            if (toBjpContrato.IndReimpressao.ToString() == "S")
                            {
                                #region BUSCA DIA VENCIMENTO BYA.HISTORICO_CAMPO
                                TOByaHistoricoCliente toByaHistCliente = new TOByaHistoricoCliente();
                                toByaHistCliente.NumCliente = toBjpContrato.NumCliente;
                                toByaHistCliente.Num2Cliente = toBjpContrato.Num2Cliente;
                                toByaHistCliente.NcCliente = toBjpContrato.NcCliente;
                                toByaHistCliente.TipoPessoa = toBjpContrato.TipoPessoa;
                                toByaHistCliente.CodProcesso = 10;
                                toByaHistCliente.DthrInicioProc = toBjpContrato.DthrNegociacaoLg;

                                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesexxn.ByaDthrInicioProcesso", "400");
                                Retorno<TOByaHistoricoCliente> retHistoricoCliente = rnComunicacao.ByaDthrInicioProcesso(toByaHistCliente);
                                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesexxn.ByaDthrInicioProcesso", "410");
                                if (!retHistoricoCliente.OK)
                                {
                                    diaCParc = "00";
                                    String msgAuxiliar = "MSG=" + retHistoricoCliente.Mensagem.ParaOperador;
                                    msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDthrInicioProcesso";
                                    msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toByaHistCliente.NumCliente;
                                    msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toByaHistCliente.CodProcesso;
                                    msgAuxiliar = msgAuxiliar + "; DTHR_PROCESSO=" + toByaHistCliente.DthrInicioProc;

                                    TOLogEvento toLogEvento = new TOLogEvento();
                                    toLogEvento.CodigoMensagem = codigoLogEvento;
                                    toLogEvento.ComplementoMensagem.Add(retHistoricoCliente.Mensagem.Identificador, msgAuxiliar);
                                }
                                else
                                {
                                    TOByaHistoricoCampo toByaHistCampo = new TOByaHistoricoCampo();
                                    toByaHistCampo.NumCliente = toBjpContrato.NumCliente;
                                    toByaHistCampo.Num2Cliente = toBjpContrato.Num2Cliente;
                                    toByaHistCampo.TipoPessoa = toBjpContrato.TipoPessoa;
                                    toByaHistCampo.CodProcesso = 10;
                                    toByaHistCampo.CodProdCred = 31;
                                    toByaHistCampo.CodSeqCampo = 1;
                                    toByaHistCampo.DthrInicioProc = retHistoricoCliente.Dados.DthrInicioProc;

                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesexxn.ByaDiaVctoC1M", "420");
                                    Retorno<TOByaHistoricoCampo> retHistoricoCampo = rnComunicacao.ByaDiaVctoC1M(toByaHistCampo);
                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesexxn.ByaDiaVctoC1M", "430");
                                    if (!retHistoricoCampo.OK)
                                    {
                                        diaCParc = "00";
                                        String msgAuxiliar = "MSG=" + retHistoricoCampo.Mensagem.ParaOperador;
                                        msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDiaVctoC1M";
                                        msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toByaHistCampo.NumCliente;
                                        msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toByaHistCampo.CodProcesso;
                                        msgAuxiliar = msgAuxiliar + "; COD_PROD_CRED=" + toByaHistCampo.CodProdCred;
                                        msgAuxiliar = msgAuxiliar + "; COD_SEQ_CAMPO=" + toByaHistCampo.CodSeqCampo;
                                        msgAuxiliar = msgAuxiliar + "; DTHR_PROCESSO=" + toByaHistCampo.DthrInicioProc;

                                        TOLogEvento toLogEvento = new TOLogEvento();
                                        toLogEvento.CodigoMensagem = codigoLogEvento;
                                        toLogEvento.ComplementoMensagem.Add(retHistoricoCampo.Mensagem.Identificador, msgAuxiliar);
                                        this.Infra.Auditoria.LogarEvento(toLogEvento);
                                    }
                                    else
                                    {
                                        diaCParc = retHistoricoCampo.Dados.Conteudo.ToString().Trim().PadLeft(2, '0');

                                        #region ALTERAR DIA_VCTO NA TABELA BLE.PROD_LIM_NEGOC
                                        Blebtoxn.TOProdutoLimNegoc toAlterar = new Blebtoxn.TOProdutoLimNegoc();
                                        toAlterar.NumCliente = toProdutoLimNegoc.NumCliente;
                                        toAlterar.Num2Cliente = toProdutoLimNegoc.Num2Cliente;
                                        toAlterar.TipoPessoa = toProdutoLimNegoc.TipoPessoa;
                                        toAlterar.DthrNegociacaoLg = toBjpContrato.DthrNegociacaoLg;
                                        toAlterar.TipoProdCred = toProdutoLimNegoc.TipoProdCred;
                                        toAlterar.CodProdCred = toProdutoLimNegoc.CodProdCred;
                                        toAlterar.DiaVcto = Convert.ToInt16(diaCParc);

                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.ConverterDtHrStringToDateTime", "440");
                                        retConverter = rnGenericas.ConverterDtHrStringToDateTime(toProdutoLimNegoc.AuxUltAtualizacao);
                                        if (!retConverter.OK)
                                        {
                                            toAlterar.UltAtualizacao = toProdutoLimNegoc.DthrNegociacaoLg;
                                            TOLogEvento toLogEvento = new TOLogEvento();
                                            toLogEvento.CodigoMensagem = codigoLogEvento;
                                            toLogEvento.ComplementoMensagem.Add(retConverter.Mensagem.Identificador, retConverter.Mensagem.ParaOperador);
                                            this.Infra.Auditoria.LogarEvento(toLogEvento);
                                        }
                                        else
                                        {
                                            toAlterar.UltAtualizacao = retConverter.Dados;
                                        }
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesplxn.Alterar", "450");
                                        retAlterarProdLimNegoc = rnProdutoLimNegoc.Alterar(toAlterar);
                                        rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesplxn.Alterar", "460");
                                        if (!retAlterarProdLimNegoc.OK)
                                        {
                                            TOLogEvento toLogEvento = new TOLogEvento();
                                            toLogEvento.CodigoMensagem = codigoLogEvento;
                                            toLogEvento.ComplementoMensagem.Add(retAlterarProdLimNegoc.Mensagem.Identificador, retAlterarProdLimNegoc.Mensagem.ParaOperador);
                                            this.Infra.Auditoria.LogarEvento(toLogEvento);
                                            return this.Infra.RetornarFalha<StringBuilder>(retAlterarProdLimNegoc.Mensagem);
                                        }
                                        #endregion

                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                #region BUSCA DIA VENCIMENTO BYA.CLIENTE_CAMPO.OBTER
                                TOClienteCampoBya toClienteCampoBya = new TOClienteCampoBya();
                                toClienteCampoBya.NumCliente = toBjpContrato.NumCliente;
                                toClienteCampoBya.Num2Cliente = toBjpContrato.Num2Cliente;
                                toClienteCampoBya.TipoPessoa = toBjpContrato.TipoPessoa;
                                toClienteCampoBya.CodProcesso = 10;
                                toClienteCampoBya.CodProdCred = 31;
                                toClienteCampoBya.CodSeqCampo = 1;

                                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesexxn.ByaClienteCampoObter", "470");
                                Retorno<TOClienteCampoBya> retObterClienteCampo = rnComunicacao.ByaClienteCampoObter(toClienteCampoBya);
                                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesexxn.ByaClienteCampoObter", "480");
                                if (!retObterClienteCampo.OK)
                                {
                                    diaCParc = "00";
                                    String msgAuxiliar = "MSG=" + retObterClienteCampo.Mensagem.ParaOperador;
                                    msgAuxiliar = msgAuxiliar + "; METODO=rnComunicacao.ByaDiaVctoC1M";
                                    msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toClienteCampoBya.NumCliente;
                                    msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toClienteCampoBya.CodProcesso;
                                    msgAuxiliar = msgAuxiliar + "; COD_PROD_CRED=" + toClienteCampoBya.CodProdCred;
                                    msgAuxiliar = msgAuxiliar + "; COD_SEQ_CAMPO=" + toClienteCampoBya.CodSeqCampo;

                                    TOLogEvento toLogEvento = new TOLogEvento();
                                    toLogEvento.CodigoMensagem = codigoLogEvento;
                                    toLogEvento.ComplementoMensagem.Add(retObterClienteCampo.Mensagem.Identificador, msgAuxiliar);
                                    this.Infra.Auditoria.LogarEvento(toLogEvento);
                                }
                                else
                                {
                                    diaCParc = retObterClienteCampo.Dados.Conteudo.ToString().Trim().PadLeft(2, '0');

                                    #region ALTERAR DIA_VCTO NA TABELA BLE.PROD_LIM_NEGOC
                                    Blebtoxn.TOProdutoLimNegoc toAlterar = new Blebtoxn.TOProdutoLimNegoc();
                                    toAlterar.NumCliente = toProdutoLimNegoc.NumCliente;
                                    toAlterar.Num2Cliente = toProdutoLimNegoc.Num2Cliente;
                                    toAlterar.TipoPessoa = toProdutoLimNegoc.TipoPessoa;
                                    toAlterar.DthrNegociacaoLg = toBjpContrato.DthrNegociacaoLg;
                                    toAlterar.TipoProdCred = toProdutoLimNegoc.TipoProdCred;
                                    toAlterar.CodProdCred = toProdutoLimNegoc.CodProdCred;
                                    toAlterar.DiaVcto = Convert.ToInt16(diaCParc);

                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesrgxn.ConverterDtHrStringToDateTime", "490");
                                    retConverter = rnGenericas.ConverterDtHrStringToDateTime(toProdutoLimNegoc.AuxUltAtualizacao);
                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesrgxn.ConverterDtHrStringToDateTime", "500");
                                    if (!retConverter.OK)
                                    {
                                        toAlterar.UltAtualizacao = toProdutoLimNegoc.DthrNegociacaoLg;
                                        TOLogEvento toLogEvento = new TOLogEvento();
                                        toLogEvento.CodigoMensagem = codigoLogEvento;
                                        toLogEvento.ComplementoMensagem.Add(retConverter.Mensagem.Identificador, retConverter.Mensagem.ParaOperador);
                                        this.Infra.Auditoria.LogarEvento(toLogEvento);
                                    }
                                    else
                                    {
                                        toAlterar.UltAtualizacao = retConverter.Dados;
                                    }

                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Chamada da rotina Blesplxn.Alterar", "510");
                                    retAlterarProdLimNegoc = rnProdutoLimNegoc.Alterar(toAlterar);
                                    rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Retorno da rotina Blesplxn.Alterar", "520");
                                    if (!retAlterarProdLimNegoc.OK)
                                    {
                                        TOLogEvento toLogEvento = new TOLogEvento();
                                        toLogEvento.CodigoMensagem = codigoLogEvento;
                                        toLogEvento.ComplementoMensagem.Add(retAlterarProdLimNegoc.Mensagem.Identificador, retAlterarProdLimNegoc.Mensagem.ParaOperador);
                                        this.Infra.Auditoria.LogarEvento(toLogEvento);
                                        return this.Infra.RetornarFalha<StringBuilder>(retAlterarProdLimNegoc.Mensagem);
                                    }
                                    #endregion
                                }
                                #endregion
                            }
                        }
                        else
                        {
                            diaCParc = Convert.ToString(toProdutoLimNegoc.DiaVcto);
                        }
                        #endregion
                    }
                    #endregion
                }
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Montagem dos parametros", "530");

                #region MONTAGEM DOS PARAMETROS

                #region ID_PROPOSTA_BLE
                sbParametros.Append("ID_PROPOSTA=");
                sbParametros.Append(idPropostaBle);
                sbParametros.Append(";");
                #endregion

                #region DADOS DO CLIENTE: TITULAR 1
                //Indica CPF do cliente
                sbParametros.Append("LCLCNPF=");
                sbParametros.Append(codCliente);
                sbParametros.Append(";");
                #endregion

                #region DADOS DO PRODUTO: CHEQUE ESPECIAL
                //Número da agência do cliente
                sbParametros.Append("LCTACLT=");
                sbParametros.Append(lCtaClt);
                sbParametros.Append(";");

                //Número da agência do cliente
                sbParametros.Append("NCODAGE=");
                sbParametros.Append(nCodAge);
                sbParametros.Append(";");

                //Especie da conta do cliente
                sbParametros.Append("NCODESP=");
                sbParametros.Append(nCodEsp);
                sbParametros.Append(";");

                //Conta corrente do cliente
                sbParametros.Append("NCODCTA=");
                sbParametros.Append(nCodCta);
                sbParametros.Append(";");

                //Indica se produto foi solicitado
                sbParametros.Append("LMTCHQES=");
                sbParametros.Append(lmtChqes);
                sbParametros.Append(";");

                //Limite contratado do produto
                sbParametros.Append("VLRCHQES=");
                sbParametros.Append(vlrChqEs);
                sbParametros.Append(";");

                //Limite solicitado do produto
                sbParametros.Append("VLRCHQESSOL=");
                sbParametros.Append(vlrChqEsSol);
                sbParametros.Append(";");

                //Vencimento do produto
                sbParametros.Append("VCTCHQES=");
                sbParametros.Append(vctChqes);
                sbParametros.Append(";");
                #endregion

                #region DADOS DO PRODUTO: BANRICOMPRAS
                //Indica se produto foi contratado
                sbParametros.Append("LMTBANRIC=");
                sbParametros.Append("S");
                sbParametros.Append(";");

                if (indBanriC == "N") //nao tem cheque solicitado na concessao
                {
                    sbParametros.Append("EXTCTBANRIC=");
                    sbParametros.Append("76");
                    sbParametros.Append(";");

                    sbParametros.Append("EXTCTBANRIC_ANT=");
                    sbParametros.Append(ectAtual);
                    sbParametros.Append(";");

                    sbParametros.Append("VLRBANRIC=");
                    sbParametros.Append("0");
                    sbParametros.Append(";");

                    sbParametros.Append("LMTBANRCOMPSOL=");
                    sbParametros.Append("0");
                    sbParametros.Append(";");
                }
                else
                {
                    sbParametros.Append("EXTCTBANRIC=");
                    sbParametros.Append(extCtBanriC);
                    sbParametros.Append(";");

                    sbParametros.Append("EXTCTBANRIC_ANT=");
                    sbParametros.Append(ectAtual);
                    sbParametros.Append(";");

                    sbParametros.Append("VLRBANRIC=");
                    sbParametros.Append(vlrBanriC);
                    sbParametros.Append(";");

                    sbParametros.Append("LMTBANRCOMPSOL=");
                    sbParametros.Append(vlrBanriC);
                    sbParametros.Append(";");
                }

                //Vencimento do produto
                sbParametros.Append("VCTBANRIC=");
                sbParametros.Append(vctBanriC);
                sbParametros.Append(";");
                #endregion

                #region DADOS DO PRODUTO: CREDITO 1M
                //Indica se produto foi contratado
                sbParametros.Append("LMTCREUM=");
                sbParametros.Append(lmtCreUm);
                sbParametros.Append(";");

                //Limite contratado do produto
                sbParametros.Append("VLRCREUM=");
                sbParametros.Append(vlrCreUm);
                sbParametros.Append(";");

                //Limite solicitado do produto
                sbParametros.Append("VLRCREUMSOL=");
                sbParametros.Append(vlrCreUmSol);
                sbParametros.Append(";");

                //Vencimento do produto
                sbParametros.Append("VCTCREUM=");
                sbParametros.Append(vctCreUm);
                sbParametros.Append(";");

                //Dia para vencimento das parcelas
                sbParametros.Append("DIACREUM=");
                sbParametros.Append(diaCreUm);
                sbParametros.Append(";");
                #endregion

                #region DADOS DO PRODUTO: CARTAO DE CREDITO
                //Indica se produto foi contratado
                sbParametros.Append("LMTCRTCR=");
                sbParametros.Append(lmtCrtCr);
                sbParametros.Append(";");

                //Limite contratado do produto
                sbParametros.Append("VLRCRTCR=");
                sbParametros.Append(vlrCrtCr);
                sbParametros.Append(";");

                //Limite solicitado do produto
                sbParametros.Append("VLRCRTCRSOL=");
                sbParametros.Append(vlrCrtCrSol);
                sbParametros.Append(";");

                //Vencimento do produto
                sbParametros.Append("VCTCRTCR=");
                sbParametros.Append(vctCrtCr);
                sbParametros.Append(";");
                #endregion

                #region DADOS DO PRODUTO: CREDITO PARCELADO
                //Indica se produto foi contratado
                sbParametros.Append("LMTCPARC=");
                sbParametros.Append(lmtCParc);
                sbParametros.Append(";");

                //Limite contratado do produto
                sbParametros.Append("VLRCPARC=");
                sbParametros.Append(vlrCParc);
                sbParametros.Append(";");

                //Limite solicitado do produto
                sbParametros.Append("VLRCPARCSOL=");
                sbParametros.Append(vlrCParcSol);
                sbParametros.Append(";");

                //Vencimento do produto
                sbParametros.Append("VCTCPARC=");
                sbParametros.Append(vctCParc);
                sbParametros.Append(";");

                //Dia para vencimento das parcelas
                sbParametros.Append("DIACPARC=");
                sbParametros.Append(diaCParc);
                sbParametros.Append(";");
                #endregion

                //Data do Contrato
                sbParametros.Append("DTCTT=");
                sbParametros.Append(dtCtt);
                sbParametros.Append(";");

                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "Fim montagem dos parametros", "540");
                return this.Infra.RetornarSucesso<StringBuilder>(sbParametros, new OperacaoRealizadaMensagem("Bjp Parametros Mix PF"));
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, sRotinaLog, sLogHTT + "EXCEPTION=" + ex.InnerException, String.Empty);
                return this.Infra.TratarExcecao<StringBuilder>(ex);
            }
        }

        /// <summary>Metodo para emitir o protocolo do contrato BJP.</summary>
        /// <param name="toBjpContrato">Transfer Object para chamada da rotina de impressao de contratos BJP.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<String> BjpEmitirProtocolo(TOBjpContrato toBjpContrato)
        {
            String sChaveLog = "Bleslnxn_Bjp_Emitir_Protocolo";
            String sNomeRotina = "BjpEmitirProtocolo";
            String sGravaPonto = String.Empty;
            String sLogHTT = String.Empty;
            String sGravaLogHTT = "NAO";
            String codCliente = String.Concat(toBjpContrato.NumCliente.ToString().PadLeft(9, '0'), toBjpContrato.NcCliente.ToString().PadLeft(2, '0'));
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toBjpContrato.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toBjpContrato.NcCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("Nc_CLIENTE"));
                }
                if (!toBjpContrato.IdPropostaBle.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("ID_PROPOSTA_BLE"));
                }
                if (!toBjpContrato.CodAgencia.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("COD_AGENCIA"));
                }
                if (!toBjpContrato.CodEspecie.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("COD_ESPECIE"));
                }
                if (!toBjpContrato.CodConta.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("COD_CONTA"));
                }
                if (!toBjpContrato.IdComunicaBvk.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("ID_COMUNICA_BVK"));
                }
                if (!toBjpContrato.CodMsgBvk.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("COD_MSG_BVK"));
                }
                if (!toBjpContrato.CodCanalBvk.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("COD_CANAL_BVK"));
                }
                if (!toBjpContrato.DthrComunicaBvk.FoiSetado)
                {
                    return this.Infra.RetornarFalha<string>(new CampoObrigatorioMensagem("DTHR_COMUNICACAO_BVK"));
                }
                #endregion

                #region VERIFICA GRAVA_LOG_HTT
                if (toBjpContrato.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toBjpContrato.GravaLogHTT;
                    toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao().GravaLogHTT = sGravaLogHTT;
                    if (sGravaLogHTT == "SIM")
                    {
                        sLogHTT = "«";
                    }
                }
                #endregion

                #region CHAMADA IMPRESSAO VIA BJP

                string idContratoBjp = String.Empty;
                string pontoPrograma = "45";

                toBjpContrato.MdlDoc = "COMUNICADO_REDUCAO";
                toBjpContrato.NomeArqCSS = string.Empty;
                toBjpContrato.DtRef = DateTime.Today.ToString("dd/MM/yyyy");
                toBjpContrato.Param = Util.UrlEncode(ParametrosProtocolo(toBjpContrato));
                toBjpContrato.TipoRetorno = "S";

                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                pontoPrograma = "50";
                string pontoChamada = "Blesexxn_Comunicao.BjpImprimirTermo=" + Conversor.Serializar<Blebtoxn.TOBjpContrato>(toBjpContrato);
                rnGenericas.GravaPonto(sNomeRotina, sLogHTT + "Chamada do metodo " + pontoChamada + " (Ponto " + pontoPrograma + ")");

                Retorno<String> retornoBJP = rnComunicacao.BjpImprimirTermo(toBjpContrato);
                rnGenericas.GravaPonto(sNomeRotina, sLogHTT + "Retorno do metodo " + pontoChamada + " (Ponto " + pontoPrograma + ")");
                if (!retornoBJP.OK)
                {
                    rnGenericas.GravaPonto(sNomeRotina, sLogHTT + "Erro na chamada Blesexxn_Comunicao.BjpImprimirTermo: CodRet='" + retornoBJP.Mensagem.Identificador.ToString() + "', MSG='" + retornoBJP.Mensagem.ParaUsuario.ToString() + "' " + pontoChamada + " (Ponto " + pontoPrograma + ")");

                    return this.Infra.RetornarFalha<String>(retornoBJP.Mensagem);
                }

                rnGenericas.GravaPonto(sNomeRotina, sLogHTT + "Retorno do metodo " + pontoChamada + "=" + retornoBJP.Dados + " (Ponto " + pontoPrograma + ")");
                string[] retornoBjp = retornoBJP.Dados.Split(';');
                toBjpContrato.TermoBjp = retornoBjp[0].ToString();
                if (retornoBjp.Length > 1)
                {
                    idContratoBjp = retornoBjp[0].ToString().Trim();
                }

                rnGenericas.GravaPonto(sNomeRotina, sLogHTT + "idContratoBjp='" + idContratoBjp + "' (Ponto " + pontoPrograma + ")");

                #endregion

                return this.Infra.RetornarSucesso<string>(idContratoBjp, new OperacaoRealizadaMensagem("Bjp Parametros Mix PF"));
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "EXCEPTION=" + ex.InnerException, String.Empty);
                return this.Infra.TratarExcecao<string>(ex);
            }
        }
        #endregion

        #region METODOS BWA
        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Blebtoxn.TOLimiteNegociado> BwaObterPropostaBle(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.IdDeferimento.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Blebtoxn.TOLimiteNegociado>(new CampoObrigatorioMensagem("ID_DEFERIMENTO"));
                }
                #endregion

                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<Blebtoxn.TOLimiteNegociado> obtencaoLimiteNegociado;

                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                obtencaoLimiteNegociado = bdLimiteNegociado.BwaObterPropostaBle(toLimiteNegociado);
                if (!obtencaoLimiteNegociado.OK)
                {
                    return obtencaoLimiteNegociado;
                }
                return this.Infra.RetornarSucesso(obtencaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Blebtoxn.TOLimiteNegociado>(ex);
            }
        }
        #endregion

        #endregion

        #region METODOS PRIVADOS
        /// <summary>Pesquisa dados referentes ao item detalhado.</summary>
        /// <param name="toLimiteNegociado">TO contendo as informações para busca</param>
        /// <returns>Informações obtidas na base de dados.</returns>
        private Int64 ContarComprometimentoCartao(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();

            Blebtoxn.TOProdutoLimNegoc toProdutoLimNegoc = new Blebtoxn.TOProdutoLimNegoc();
            toProdutoLimNegoc.NumCliente = toLimiteNegociado.NumCliente;
            toProdutoLimNegoc.Num2Cliente = toLimiteNegociado.Num2Cliente;
            toProdutoLimNegoc.TipoPessoa = Convert.ToChar(toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao()).ToString();
            toProdutoLimNegoc.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg;
            toProdutoLimNegoc.TipoProdCred = "M";
            toProdutoLimNegoc.CodLg = 2;

            Retorno<Int64> contagem = rnProdutoLimNegoc.Contar(toProdutoLimNegoc);
            if (!contagem.OK)
            {
                return 0;
            }

            return contagem.Dados;
        }

        /// <summary>Pesquisa dados referentes ao item detalhado.</summary>
        /// <param name="toLimiteNegociado">TO contendo as informações para busca</param>
        /// <returns>Informações obtidas na base de dados.</returns>
        private String ByaClienteCampoObterEct(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            String sChaveLog = "Bleslnxn_Bya_Cliente_Campo_Obter_Ect";
            String sRotina = "ByaClienteCampoObterEct";
            String sGravaLogHTT = "NAO";
            String sLogHTT = String.Empty;

            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();

            if (toLimiteNegociado.GravaLogHTT.FoiSetado)
            {
                sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
            }

            String sXmlDados = Conversor.Serializar<Blebtoxn.TOLimiteNegociado>(toLimiteNegociado);
            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Inicio=" + sXmlDados, "00");

            String ectAtual = String.Empty;

            Blebtoxn.TOClienteCampoBya toClienteCampoBya = new Blebtoxn.TOClienteCampoBya();
            toClienteCampoBya.NumCliente = toLimiteNegociado.NumCliente;
            toClienteCampoBya.Num2Cliente = toLimiteNegociado.Num2Cliente;
            toClienteCampoBya.TipoPessoa = toLimiteNegociado.TipoPessoa;
            toClienteCampoBya.CodProcesso = this.ByaClienteProcessoObter(toLimiteNegociado);
            toClienteCampoBya.CodProdCred = 1;
            toClienteCampoBya.CodSeqCampo = 5;
            sXmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toClienteCampoBya);

            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Chamada Blesexxn.ByaClienteCampoContar=" + sXmlDados, "10");
            Retorno<Int64> retContar = rnComunicacao.ByaClienteCampoContar(toClienteCampoBya);
            if (!retContar.OK)
            {
                return ectAtual;
            }
            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blesexxn.ByaClienteCampoContar=" + retContar.Dados, "20");

            if (retContar.Dados == 0)
            {
                TOByaValidaCC toValidaCC = new TOByaValidaCC();
                toValidaCC.NumCliente = toLimiteNegociado.NumCliente.ToString();
                toValidaCC.Num2Cliente = toLimiteNegociado.Num2Cliente.ToString();
                toValidaCC.NcCliente = toLimiteNegociado.NcCliente.ToString();
                toValidaCC.TipoPessoa = toLimiteNegociado.TipoPessoa;
                toValidaCC.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg.LerConteudoOuPadrao();
                toValidaCC.CodProcesso = toClienteCampoBya.CodProcesso;
                toValidaCC.CodProcessoCampo = toClienteCampoBya.CodProcesso;
                toValidaCC.IndValidacao = "O";
                toValidaCC.AgenciaOperador = toLimiteNegociado.AgenciaOperador.ToString();
                toValidaCC.GravaLogHTT = sGravaLogHTT;
                sXmlDados = Conversor.Serializar<Blebtoxn.TOByaValidaCC>(toValidaCC);

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Chamada Blesexxn.ByaValidaCC=" + sXmlDados, "30");
                Retorno<List<TOBvpValidaCC>> retValidaCC = rnComunicacao.ByaValidaCC(toValidaCC);
                if (!retValidaCC.OK)
                {
                    return ectAtual;
                }
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blesexxn.ByaValidaCC=" + sXmlDados, "40");
            }

            sXmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toClienteCampoBya);
            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Chamada Blesexxn.ByaClienteCampoObter=" + sXmlDados, "50");
            Retorno<Blebtoxn.TOClienteCampoBya> retObter = rnComunicacao.ByaClienteCampoObter(toClienteCampoBya);
            if (!retObter.OK)
            {
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Falha Blesexxn.ByaClienteCampoObter=" + retObter.Mensagem.ParaUsuario, "55");
                return ectAtual;
            }
            toClienteCampoBya = retObter.Dados;
            sXmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toClienteCampoBya);
            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blesexxn.ByaClienteCampoObter=" + sXmlDados, "60");
            ectAtual = toClienteCampoBya.Conteudo.ToString().Trim();

            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Fim. ectAtual='" + ectAtual + "'", "70");
            return ectAtual;
        }

        /// <summary>Pesquisa dados referentes ao item detalhado.</summary>
        /// <param name="toLimiteNegociado">TO contendo as informações para busca</param>
        /// <returns>Informações obtidas na base de dados.</returns>
        private Int16 ByaClienteProcessoObter(Blebtoxn.TOLimiteNegociado toLimiteNegociado)
        {
            String sChaveLog = "Bleslnxn_Bya_Cliente_Processo_Obter";
            String sRotina = "ByaClienteProcessoObter";
            String sGravaLogHTT = "NAO";
            String sLogHTT = String.Empty;

            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();

            if (toLimiteNegociado.GravaLogHTT.FoiSetado)
            {
                sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
            }

            String sXmlDados = Conversor.Serializar<Blebtoxn.TOLimiteNegociado>(toLimiteNegociado);
            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Inicio=" + sXmlDados, "00");

            Int16 codProcesso = 0;

            Blebtoxn.TOClienteProcBya toClienteProcBya = new Blebtoxn.TOClienteProcBya();
            toClienteProcBya.NumCliente = toLimiteNegociado.NumCliente;
            toClienteProcBya.Num2Cliente = toLimiteNegociado.Num2Cliente;
            toClienteProcBya.TipoPessoa = toLimiteNegociado.TipoPessoa;
            sXmlDados = Conversor.Serializar<Blebtoxn.TOClienteProcBya>(toClienteProcBya);

            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoContar=" + sXmlDados, "10");
            Retorno<Int64> retContar = rnComunicacao.ByaClienteProcessoContar(toClienteProcBya);
            if (!retContar.OK)
            {
                return codProcesso;
            }
            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoContar=" + retContar.Dados, "20");

            if (retContar.Dados == 1)
            {
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoObter=" + sXmlDados, "30");
                Retorno<Blebtoxn.TOClienteProcBya> retObter = rnComunicacao.ByaClienteProcessoObter(toClienteProcBya);
                if (!retObter.OK)
                {
                    return codProcesso;
                }
                toClienteProcBya = retObter.Dados;
                sXmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toClienteProcBya);
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoObter=" + sXmlDados, "40");
                codProcesso = toClienteProcBya.CodProcesso;
            }

            rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Fim. codProcesso='" + codProcesso + "'", "50");
            return codProcesso;
        }
        #endregion

        /// <summary>Rotina para gerar dados de impressão do BJP</summary>
        /// <param name="toBjpContrato">Dados do Protocolo da Assinatura</param>
        /// <returns>Retorna string de parâmetros para imprimir protocolo</returns>
        private string ParametrosProtocolo(TOBjpContrato toBjpContrato)
        {
            StringBuilder sbParametros = new StringBuilder(String.Empty);

            //BKVCLIENTEC14
            string sNumCliente = toBjpContrato.NumCliente.ToString().PadLeft(9, '0');
            string sNcCliente = toBjpContrato.NcCliente.ToString().PadLeft(2, '0');
            string sCodCliente = sNumCliente + sNcCliente;

            sbParametros.Append("BKVCLIENTEC14=");
            sbParametros.Append(sCodCliente);
            sbParametros.Append(";");

            //id proposta
            sbParametros.Append("ID_PROPOSTA=");
            sbParametros.Append(toBjpContrato.IdPropostaBle);
            sbParametros.Append(";");

            //agencia
            sbParametros.Append("BKVAGENCIAC04=");
            sbParametros.Append(toBjpContrato.CodAgencia.ToString().PadLeft(4, '0'));
            sbParametros.Append(";");

            // Especie
            sbParametros.Append("BKVESPECIEC02=");
            sbParametros.Append(toBjpContrato.CodEspecie.ToString().PadLeft(2, ' '));
            sbParametros.Append(";");

            // Conta
            sbParametros.Append("BKVCONTAC08=");
            sbParametros.Append(toBjpContrato.CodConta.ToString().PadLeft(8, '0'));
            sbParametros.Append(";");

            // ID
            sbParametros.Append("BKVIDC10=");
            sbParametros.Append(toBjpContrato.IdComunicaBvk.ToString().PadLeft(10, '0'));
            sbParametros.Append(";");

            // Cod. msg
            sbParametros.Append("BKVCODMSGC04=");
            sbParametros.Append(toBjpContrato.CodMsgBvk.ToString());
            sbParametros.Append(";");

            // Canal
            sbParametros.Append("BKVCANALC01=");
            sbParametros.Append(toBjpContrato.CodCanalBvk);
            sbParametros.Append(";");

            // data envio
            sbParametros.Append("BKVDATAENVIOC17=");
            sbParametros.Append(toBjpContrato.DthrComunicaBvk.ToString());
            sbParametros.Append(";");

            return sbParametros.ToString();
        }
    }
}
