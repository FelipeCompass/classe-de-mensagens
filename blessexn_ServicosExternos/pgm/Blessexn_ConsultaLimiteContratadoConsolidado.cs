/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - local
* Revisao        - local
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleslnxn;
using Bergs.Ble.Blesrgxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Comunicacao;
using Bergs.Pwx.Pwxoiexn.MM3;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Bergs.Ble.Blessexn
{
    /// <summary>Consulta e consolida os limites contratados dos produtos elegiveis ao seguro.</summary>
    public class ConsultaLimiteContratadoConsolidado : AplicacaoRegraNegocio
    {
        private const Int16 COD_PRODUTO_CHEQUE_ESPECIAL = 1;
        private const Int16 COD_PRODUTO_CREDITO_UM_MINUTO = 2;
        private const Int16 COD_PRODUTO_CARTAO_CREDITO = 3;
        private const Bergs.Ble.Blebtoxn.TiposPessoa TIPO_PESSOA_FISICA =
            Bergs.Ble.Blebtoxn.TiposPessoa.Fisica;
        private const String CHAVE_LOG = "Blessexn_Consulta_Limite_Contratado_Consolidado";
        private const String ROTINA = "ConsultarLimiteContratadoConsolidado";

        /// <summary>Consulta os limites contratados e retorna o total consolidado.</summary>
        /// <param name="entrada">CPF, agencia, especie e conta do cliente.</param>
        /// <returns>Valores individuais e total consolidado.</returns>
        public virtual Retorno<TOConsultaLimiteContratadoConsolidado> Consultar(
            TOConsultaLimiteContratadoConsolidado entrada)
        {
            String etapa = "ValidarCamposObrigatorios";
            String correlacao = Guid.NewGuid().ToString("N");
            TOConsultaLimiteContratadoConsolidado resultado = this.CriarResultado(entrada);

            try
            {
                Retorno<TOConsultaLimiteContratadoConsolidado> retValidacao =
                    this.ValidarCamposObrigatorios(entrada);
                if (!retValidacao.OK)
                {
                    return retValidacao;
                }

                etapa = "PrepararConsultaCliente";
                TOLimiteNegociado consulta = this.PrepararConsultaCliente(entrada);

                etapa = "ObterPropostaAtiva";
                Retorno<TOLimiteNegociado> retProposta = this.ObterPropostaAtiva(consulta);
                if (!retProposta.OK)
                {
                    this.GravarDiagnostico(
                        correlacao,
                        etapa,
                        "Falha ao consultar a proposta ativa: " + retProposta.Mensagem);
                    return this.Infra.RetornarFalha<TOConsultaLimiteContratadoConsolidado>(retProposta.Mensagem);
                }

                List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>();
                TOLimiteNegociado proposta = retProposta.Dados;
                if (this.TemPropostaAtiva(proposta))
                {
                    etapa = "ListarProdutosContratados";
                    Retorno<List<TOProdutoLimNegoc>> retProdutos = this.ListarProdutosContratados(consulta);
                    if (!retProdutos.OK)
                    {
                        this.GravarDiagnostico(
                            correlacao,
                            etapa,
                            "Falha ao listar os produtos contratados: " + retProdutos.Mensagem);
                        return this.Infra.RetornarFalha<TOConsultaLimiteContratadoConsolidado>(retProdutos.Mensagem);
                    }
                    if (retProdutos.Dados != null)
                    {
                        produtos = retProdutos.Dados;
                    }
                }

                etapa = "ConsultarBanricompras";
                Retorno<Decimal> retBanricompras = this.ConsultarBanricompras(entrada);
                if (!retBanricompras.OK)
                {
                    this.GravarDiagnostico(
                        correlacao,
                        etapa,
                        "Falha ao consultar o limite de Banricompras: " + retBanricompras.Mensagem);
                    return this.Infra.RetornarFalha<TOConsultaLimiteContratadoConsolidado>(retBanricompras.Mensagem);
                }

                etapa = "ConsolidarValores";
                resultado = this.ConsolidarValores(
                    entrada,
                    produtos,
                    retBanricompras.Dados,
                    correlacao);

                return this.Infra.RetornarSucesso<TOConsultaLimiteContratadoConsolidado>(
                    resultado,
                    new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                this.GravarDiagnostico(correlacao, etapa, ex.ToString());
                return this.Infra.TratarExcecao<TOConsultaLimiteContratadoConsolidado>(ex);
            }
        }

        /// <summary>Consulta a proposta ativa por meio da RN existente.</summary>
        /// <param name="consulta">Filtro com a identificacao do cliente.</param>
        /// <returns>Proposta ativa encontrada ou informacoes da falha.</returns>
        protected virtual Retorno<TOLimiteNegociado> ObterPropostaAtiva(TOLimiteNegociado consulta)
        {
            LimiteNegociadoGerenciar rn = this.Infra.InstanciarRN<LimiteNegociadoGerenciar>();
            return rn.ObterPropostaAtiva(consulta);
        }

        /// <summary>Lista os produtos contratados por meio da RN existente.</summary>
        /// <param name="consulta">Filtro com a identificacao do cliente.</param>
        /// <returns>Produtos da proposta ativa ou informacoes da falha.</returns>
        protected virtual Retorno<List<TOProdutoLimNegoc>> ListarProdutosContratados(TOLimiteNegociado consulta)
        {
            LimiteNegociadoGerenciar rn = this.Infra.InstanciarRN<LimiteNegociadoGerenciar>();
            return rn.ListarContratados(consulta);
        }

        /// <summary>Executa a chamada MMD que obtem o limite contratado de Banricompras.</summary>
        /// <param name="entrada">Agencia, especie e conta corrente.</param>
        /// <returns>Dados de limite devolvidos pelo canal BQI.</returns>
        protected virtual Retorno<TOBqiBanricompras> ObterLimiteBanricompras(
            TOBqiBanricompras entrada)
        {
            TOServicoMmd servico = new TOServicoMmd();
            servico.Url = @"bergs.bqi.servico.banricompras.rn.Bqissvjm_Banricompras/obterLimites";
            servico.Programa = "bqismdxx";
            servico.Servidor = "SW-EXTRATOMOBILE";

            return this.Infra.ChamarServicoMmd<TOBqiBanricompras, TOBqiBanricompras>(
                servico,
                entrada);
        }

        /// <summary>Valida os campos obrigatorios recebidos pelo servico.</summary>
        /// <param name="entrada">Dados de identificacao do cliente.</param>
        /// <returns>Sucesso para entrada valida ou falha de campo obrigatorio.</returns>
        private Retorno<TOConsultaLimiteContratadoConsolidado> ValidarCamposObrigatorios(
            TOConsultaLimiteContratadoConsolidado entrada)
        {
            String campoInvalido = this.ObterCampoInvalido(entrada);
            if (!String.IsNullOrEmpty(campoInvalido))
            {
                return this.Infra.RetornarFalha<TOConsultaLimiteContratadoConsolidado>(
                    new CampoObrigatorioMensagem(campoInvalido));
            }

            return this.Infra.RetornarSucesso<TOConsultaLimiteContratadoConsolidado>(
                entrada,
                new OperacaoRealizadaMensagem());
        }

        /// <summary>Identifica o primeiro campo obrigatorio ausente ou invalido.</summary>
        /// <param name="entrada">Dados de identificacao do cliente.</param>
        /// <returns>Nome do campo invalido ou texto vazio.</returns>
        protected virtual String ObterCampoInvalido(TOConsultaLimiteContratadoConsolidado entrada)
        {
            if (entrada == null)
            {
                return "TO_CONSULTA_LIMITE_CONTRATADO_CONSOLIDADO";
            }
            if (!entrada.Cpf.FoiSetado || !this.CpfValido(entrada.Cpf.LerConteudoOuPadrao()))
            {
                return "CPF";
            }
            if (!entrada.Agencia.FoiSetado || entrada.Agencia.LerConteudoOuPadrao() <= 0)
            {
                return "AGENCIA";
            }
            if (!entrada.Especie.FoiSetado || entrada.Especie.LerConteudoOuPadrao() <= 0)
            {
                return "ESPECIE";
            }
            if (!entrada.Conta.FoiSetado || entrada.Conta.LerConteudoOuPadrao() <= 0)
            {
                return "CONTA";
            }
            return String.Empty;
        }

        /// <summary>Converte CPF, agencia e conta para o filtro de limite negociado.</summary>
        /// <param name="entrada">Dados recebidos do consumidor.</param>
        /// <returns>Filtro preenchido para consulta da proposta ativa.</returns>
        protected virtual TOLimiteNegociado PrepararConsultaCliente(
            TOConsultaLimiteContratadoConsolidado entrada)
        {
            String cpf = entrada.Cpf.LerConteudoOuPadrao();
            TOLimiteNegociado consulta = new TOLimiteNegociado();
            consulta.NumCliente = Convert.ToInt32(cpf.Substring(0, 9), CultureInfo.InvariantCulture);
            consulta.Num2Cliente = 0;
            consulta.NcCliente = Convert.ToInt16(cpf.Substring(9, 2), CultureInfo.InvariantCulture);
            consulta.TipoPessoa = TIPO_PESSOA_FISICA;
            consulta.AgeContaCorr = entrada.Agencia.LerConteudoOuPadrao();
            consulta.EspContaCorr = entrada.Especie.LerConteudoOuPadrao();
            consulta.CtaContaCorr = entrada.Conta.LerConteudoOuPadrao();
            return consulta;
        }

        /// <summary>Verifica se o retorno representa uma proposta contratada ativa.</summary>
        /// <param name="proposta">Proposta devolvida pela RN de limite negociado.</param>
        /// <returns>Verdadeiro quando existe proposta ativa contratada.</returns>
        private Boolean TemPropostaAtiva(TOLimiteNegociado proposta)
        {
            return proposta != null &&
                proposta.Contratado.FoiSetado &&
                "S".Equals(
                    Convert.ToString(proposta.Contratado.LerConteudoOuPadrao(), CultureInfo.InvariantCulture),
                    StringComparison.OrdinalIgnoreCase) &&
                proposta.DthrNegociacaoLg.FoiSetado;
        }

        /// <summary>Obtem o valor contratado de um produto ativo.</summary>
        /// <param name="produtos">Produtos da proposta ativa.</param>
        /// <param name="codigoProduto">Codigo do produto procurado.</param>
        /// <returns>Valor contratado encontrado ou zero.</returns>
        protected virtual Decimal ObterValorContratado(
            List<TOProdutoLimNegoc> produtos,
            Int16 codigoProduto)
        {
            if (produtos == null)
            {
                return Decimal.Zero;
            }

            foreach (TOProdutoLimNegoc produto in produtos)
            {
                if (produto != null &&
                    produto.CodProdCred.FoiSetado &&
                    produto.CodProdCred.LerConteudoOuPadrao() == codigoProduto &&
                    this.ProdutoAtivo(produto) &&
                    produto.VlrContratado.FoiSetado)
                {
                    return produto.VlrContratado.LerConteudoOuPadrao();
                }
            }
            return Decimal.Zero;
        }

        /// <summary>Verifica se o produto pode participar da consolidacao.</summary>
        /// <param name="produto">Produto a validar.</param>
        /// <returns>Falso para produto inativo ou nao contratado.</returns>
        private Boolean ProdutoAtivo(TOProdutoLimNegoc produto)
        {
            if (!produto.SitProduto.FoiSetado)
            {
                return true;
            }
            String situacao = produto.SitProduto.LerConteudoOuPadrao();
            return situacao != "N" && situacao != "I";
        }

        /// <summary>Consulta o limite de Banricompras pela identificacao da conta corrente.</summary>
        /// <param name="entrada">Agencia, especie e conta recebidas pelo servico.</param>
        /// <returns>Limite devolvido pelo BQI ou informacoes da falha.</returns>
        private Retorno<Decimal> ConsultarBanricompras(
            TOConsultaLimiteContratadoConsolidado entrada)
        {
            TOBqiBanricompras consulta = new TOBqiBanricompras();
            consulta.CodAgencia = entrada.Agencia.LerConteudoOuPadrao();
            consulta.CodEspecie = entrada.Especie.LerConteudoOuPadrao();
            consulta.CodConta = entrada.Conta.LerConteudoOuPadrao();

            Retorno<TOBqiBanricompras> retorno = this.ObterLimiteBanricompras(consulta);
            if (!retorno.OK)
            {
                return this.Infra.RetornarFalha<Decimal>(retorno.Mensagem);
            }

            Decimal limite = Decimal.Zero;
            if (retorno.Dados != null && retorno.Dados.Limite.FoiSetado)
            {
                limite = retorno.Dados.Limite.LerConteudoOuPadrao();
            }
            return this.Infra.RetornarSucesso<Decimal>(limite, new OperacaoRealizadaMensagem());
        }

        /// <summary>Valida o formato numerico do CPF recebido.</summary>
        /// <param name="cpf">CPF sem formatacao.</param>
        /// <returns>Verdadeiro quando o CPF possui onze digitos numericos.</returns>
        private Boolean CpfValido(String cpf)
        {
            if (String.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
            {
                return false;
            }
            for (Int32 indice = 0; indice < cpf.Length; indice++)
            {
                if (!Char.IsDigit(cpf[indice]))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Cria o retorno inicial com identificacao e limites zerados.</summary>
        /// <param name="entrada">Dados recebidos pelo servico.</param>
        /// <returns>TO preparado para receber os valores consultados.</returns>
        protected virtual TOConsultaLimiteContratadoConsolidado CriarResultado(
            TOConsultaLimiteContratadoConsolidado entrada)
        {
            TOConsultaLimiteContratadoConsolidado resultado = new TOConsultaLimiteContratadoConsolidado();
            if (entrada != null)
            {
                resultado.Cpf = entrada.Cpf;
                resultado.Agencia = entrada.Agencia;
                resultado.Especie = entrada.Especie;
                resultado.Conta = entrada.Conta;
            }
            resultado.LimiteChequeEspecial = Decimal.Zero;
            resultado.LimiteCreditoUmMinuto = Decimal.Zero;
            resultado.LimiteCartaoCredito = Decimal.Zero;
            resultado.LimiteBanricompras = Decimal.Zero;
            resultado.LimiteTotalConsolidado = Decimal.Zero;
            return resultado;
        }

        /// <summary>Consolida os produtos BLE e o limite de Banricompras.</summary>
        /// <param name="entrada">Dados de identificacao recebidos pelo servico.</param>
        /// <param name="produtos">Produtos contratados da proposta ativa.</param>
        /// <param name="limiteBanricompras">Limite obtido no canal de Contas Correntes.</param>
        /// <param name="correlacao">Identificador usado nos logs separados.</param>
        /// <returns>Valores individuais e total consolidado.</returns>
        protected virtual TOConsultaLimiteContratadoConsolidado ConsolidarValores(
            TOConsultaLimiteContratadoConsolidado entrada,
            List<TOProdutoLimNegoc> produtos,
            Decimal limiteBanricompras,
            String correlacao)
        {
            Decimal limiteCheque = this.ObterValorContratado(produtos, COD_PRODUTO_CHEQUE_ESPECIAL);
            Decimal limiteCreditoUmMinuto =
                this.ObterValorContratado(produtos, COD_PRODUTO_CREDITO_UM_MINUTO);
            Decimal limiteCartao = this.ObterValorContratado(produtos, COD_PRODUTO_CARTAO_CREDITO);

            TOConsultaLimiteContratadoConsolidado resultado = this.CriarResultado(entrada);
            resultado.LimiteChequeEspecial = limiteCheque;
            resultado.LimiteCreditoUmMinuto = limiteCreditoUmMinuto;
            resultado.LimiteCartaoCredito = limiteCartao;
            resultado.LimiteBanricompras = limiteBanricompras;
            resultado.LimiteTotalConsolidado =
                limiteCheque + limiteCreditoUmMinuto + limiteCartao + limiteBanricompras;

            this.GravarValor(correlacao, "BLE", "CHEQUE_ESPECIAL", limiteCheque, "30");
            this.GravarValor(correlacao, "BLE", "CREDITO_UM_MINUTO", limiteCreditoUmMinuto, "40");
            this.GravarValor(correlacao, "BLE", "CARTAO_CREDITO", limiteCartao, "50");
            this.GravarValor(
                correlacao,
                "CONTAS_CORRENTES",
                "BANRICOMPRAS",
                limiteBanricompras,
                "60");
            this.GravarValor(
                correlacao,
                "CONSOLIDADO",
                "TOTAL_CONSOLIDADO",
                resultado.LimiteTotalConsolidado.LerConteudoOuPadrao(),
                "70");
            return resultado;
        }

        /// <summary>Registra separadamente o valor consultado para um produto.</summary>
        /// <param name="correlacao">Identificador da consulta.</param>
        /// <param name="origem">Sistema de origem do valor.</param>
        /// <param name="produto">Produto consultado.</param>
        /// <param name="valor">Valor contratado encontrado ou zero.</param>
        /// <param name="ponto">Ponto do log corporativo.</param>
        protected virtual void GravarValor(
            String correlacao,
            String origem,
            String produto,
            Decimal valor,
            String ponto)
        {
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            String mensagem = "Correlacao=" + correlacao +
                "; Origem=" + origem +
                "; Produto=" + produto +
                "; ValorContratado=" + valor.ToString("0.00", CultureInfo.InvariantCulture);
            rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA, mensagem, ponto);
        }

        /// <summary>Registra a etapa e o detalhe de uma falha da consulta.</summary>
        /// <param name="correlacao">Identificador da consulta.</param>
        /// <param name="etapa">Etapa em execucao.</param>
        /// <param name="detalhe">Detalhe tecnico da falha.</param>
        protected virtual void GravarDiagnostico(String correlacao, String etapa, String detalhe)
        {
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            rnGenericas.GravaLogBle(
                CHAVE_LOG,
                ROTINA,
                "Correlacao=" + correlacao + "; Etapa=" + etapa + "; " + detalhe,
                String.Empty);
        }
    }
}
