using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Blesmmxn
{
    /// <summary>Classe que possui as regras de negócio para o acesso da tabela MENSAGEM_MASSIF da base de dados BLE.</summary>
    public class MensagemMassificada : AplicacaoRegraNegocio
    {
        /// <summary>Inclui a mensagem e retorna o registro com o codigo efetivamente gravado para a tela.</summary>
        /// <param name="toMensagemMassif">Dados da mensagem a incluir.</param>
        /// <returns>Registro incluido ou falha da inclusao.</returns>
        public virtual Retorno<TOMensagemMassif> IncluirRetornandoRegistro(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                Retorno<int> inclusao = this.Incluir(toMensagemMassif);
                if (!inclusao.OK)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(inclusao.Mensagem);
                }
                return this.Infra.RetornarSucesso(toMensagemMassif, inclusao.Mensagem);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMensagemMassif>(ex);
            }
        }

        /// <summary>Consulta a sugestao para inclusao, sem reservar o codigo.</summary>
        public virtual Retorno<TOMensagemMassif> ConsultarCodigoDisponivel()
        {
            try
            {
                Bleqmmxn.MensagemMassif bd = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();
                Retorno<TOMensagemMassif> consulta = bd.ConsultarCodigoDisponivel();
                if (!consulta.OK)
                {
                    return consulta;
                }
                return this.Infra.RetornarSucesso(consulta.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMensagemMassif>(ex);
            }
        }

        // Adaptacao da S funcional para TOMensagemMassif e Bleqmmxn.MensagemMassif.
        // A principal unica e mantida em transacao com a Q. Auditoria BTR depende dos codigos oficiais.
        #region Métodos
        /// <summary>Altera registro da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Alterar(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<int> alteracaoMensagemMassif;

                Retorno<int> validacaoCadastro = ValidarCadastro(toMensagemMassif, false);
                if (!validacaoCadastro.OK)
                {
                    return validacaoCadastro;
                }

                #region Validação de regras de negócio
                toMensagemMassif.CodOperador = this.Infra.Usuario.Matricula;

                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    Retorno<int> bloqueio = bdMensagemMassif.BloquearManutencao();
                    if (!bloqueio.OK)
                    {
                        return bloqueio;
                    }

                    alteracaoMensagemMassif = bdMensagemMassif.Alterar(toMensagemMassif);
                    if (!alteracaoMensagemMassif.OK)
                    {
                        return alteracaoMensagemMassif;
                    }

                    Retorno<int> principal = AtualizarPrincipal(bdMensagemMassif, toMensagemMassif);
                    if (!principal.OK)
                    {
                        return principal;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(alteracaoMensagemMassif.Dados, new OperacaoRealizadaMensagem("Alteração"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Conta quantidade de registros da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<long> Contar(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<long>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<long> contagemMensagemMassif;

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                contagemMensagemMassif = bdMensagemMassif.Contar(toMensagemMassif);
                if (!contagemMensagemMassif.OK)
                {
                    return contagemMensagemMassif;
                }

                return this.Infra.RetornarSucesso(contagemMensagemMassif.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<long>(ex);
            }
        }

        /// <summary>Exclui registro da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Excluir(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<int> exclusaoMensagemMassif;

                #region Validação de campos
                if (!toMensagemMassif.CodMsgMassif.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
                }
                if (!toMensagemMassif.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    Retorno<int> bloqueio = bdMensagemMassif.BloquearManutencao();
                    if (!bloqueio.OK)
                    {
                        return bloqueio;
                    }

                    exclusaoMensagemMassif = bdMensagemMassif.Excluir(toMensagemMassif);
                    if (!exclusaoMensagemMassif.OK)
                    {
                        return exclusaoMensagemMassif;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(exclusaoMensagemMassif.Dados, new OperacaoRealizadaMensagem("Exclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Inclui registro na tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Incluir(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<int> inclusaoMensagemMassif;

                Retorno<int> validacaoCadastro = ValidarCadastro(toMensagemMassif, true);
                if (!validacaoCadastro.OK)
                {
                    return validacaoCadastro;
                }

                #region Validação de regras de negócio
                toMensagemMassif.CodOperador = this.Infra.Usuario.Matricula;

                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    Retorno<int> bloqueio = bdMensagemMassif.BloquearManutencao();
                    if (!bloqueio.OK)
                    {
                        return bloqueio;
                    }

                    // A Q calcula o codigo com NVL/MAX sob o bloqueio desta transacao.
                    inclusaoMensagemMassif = bdMensagemMassif.Incluir(toMensagemMassif);
                    if (!inclusaoMensagemMassif.OK)
                    {
                        return inclusaoMensagemMassif;
                    }

                    Retorno<int> principal = AtualizarPrincipal(bdMensagemMassif, toMensagemMassif);
                    if (!principal.OK)
                    {
                        return principal;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(inclusaoMensagemMassif.Dados, new OperacaoRealizadaMensagem("Inclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Lista registros da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOMensagemMassif>> Listar(TOMensagemMassif toMensagemMassif, TOPaginacao toPaginacao)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<List<TOMensagemMassif>>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<List<TOMensagemMassif>> listagemMensagemMassif;

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                listagemMensagemMassif = bdMensagemMassif.Listar(toMensagemMassif, toPaginacao);
                if (!listagemMensagemMassif.OK)
                {
                    return listagemMensagemMassif;
                }

                return this.Infra.RetornarSucesso(listagemMensagemMassif.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOMensagemMassif>>(ex);
            }
        }

        /// <summary>Obtém registro da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMensagemMassif> Obter(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<TOMensagemMassif> obtencaoMensagemMassif;

                #region Validação de campos
                if (!toMensagemMassif.CodMsgMassif.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
                }
                #endregion

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                obtencaoMensagemMassif = bdMensagemMassif.Obter(toMensagemMassif);
                if (!obtencaoMensagemMassif.OK)
                {
                    return obtencaoMensagemMassif;
                }

                return this.Infra.RetornarSucesso(obtencaoMensagemMassif.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMensagemMassif>(ex);
            }
        }

        private Retorno<int> ValidarCadastro(TOMensagemMassif entrada, bool incluir)
        {
            if (!incluir && !entrada.CodMsgMassif.FoiSetado)
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
            }
            if (!incluir && !entrada.UltAtualizacao.FoiSetado)
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
            }
            // Permite manutencao parcial na alteracao, mantendo obrigatorios quando enviados.
            if (incluir && !entrada.DescrMensagem.FoiSetado)
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("DESCR_MENSAGEM"));
            }
            if ((incluir || entrada.DescrMensagem.FoiSetado) &&
                String.IsNullOrWhiteSpace(entrada.DescrMensagem.ToString()))
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("DESCR_MENSAGEM"));
            }
            if (incluir && !entrada.CodBvkMsg.FoiSetado)
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_BVK_MSG"));
            }
            if (incluir && !entrada.CodBvkSms.FoiSetado)
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_BVK_SMS"));
            }
            if (incluir && !entrada.IndPrincipal.FoiSetado)
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("IND_PRINCIPAL"));
            }
            if (entrada.IndPrincipal.FoiSetado &&
                entrada.IndPrincipal.LerConteudoOuPadrao() != "S" && entrada.IndPrincipal.LerConteudoOuPadrao() != "N")
            {
                return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("IND_PRINCIPAL (S ou N)"));
            }
            if ((!incluir && entrada.CodMsgMassif.LerConteudoOuPadrao() < 0) ||
                (entrada.CodBvkMsg.FoiSetado && entrada.CodBvkMsg.LerConteudoOuPadrao() < 0) ||
                (entrada.CodBvkSms.FoiSetado && entrada.CodBvkSms.LerConteudoOuPadrao() < 0))
            {
                return this.Infra.TratarExcecao<int>(new ArgumentException("Os codigos devem estar entre 0 e 32767."));
            }
            if ((entrada.DescrMensagem.FoiSetado && entrada.DescrMensagem.ToString().Length > 100) ||
                (entrada.Complemento.TemConteudo && entrada.Complemento.ToString().Length > 50))
            {
                return this.Infra.TratarExcecao<int>(new ArgumentException("Descricao permite ate 100 caracteres e complemento ate 50."));
            }
            return this.Infra.RetornarSucesso(0, new OperacaoRealizadaMensagem());
        }

        private Retorno<int> AtualizarPrincipal(Bleqmmxn.MensagemMassif bd, TOMensagemMassif entrada)
        {
            if (!entrada.IndPrincipal.FoiSetado || entrada.IndPrincipal.LerConteudoOuPadrao() != "S")
            {
                return this.Infra.RetornarSucesso(0, new OperacaoRealizadaMensagem());
            }
            TOMensagemMassif filtro = new TOMensagemMassif();
            filtro.IndPrincipal = "S";
            Retorno<List<TOMensagemMassif>> principais = bd.Listar(filtro, null);
            if (!principais.OK)
            {
                return this.Infra.RetornarFalha<int>(principais.Mensagem);
            }
            int quantidade = 0;
            foreach (TOMensagemMassif outra in principais.Dados)
            {
                if (outra.CodMsgMassif.LerConteudoOuPadrao() == entrada.CodMsgMassif.LerConteudoOuPadrao())
                {
                    continue;
                }
                outra.IndPrincipal = "N";
                Retorno<int> retorno = bd.Alterar(outra);
                if (!retorno.OK)
                {
                    return retorno;
                }
                quantidade += retorno.Dados;
            }
            return this.Infra.RetornarSucesso(quantidade, new OperacaoRealizadaMensagem());
        }
        #endregion
    }
}
