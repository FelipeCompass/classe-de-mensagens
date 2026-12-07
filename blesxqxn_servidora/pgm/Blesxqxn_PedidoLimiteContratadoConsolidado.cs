/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Bergs.Ble.Blesxqxn.Entrada
{
    /// <summary>
    /// Atende o pedido batch de consulta do limite contratado consolidado.
    /// </summary>
    public class PedidoLimiteContratadoConsolidado : AplicacaoRegraNegocio
    {
        /// <summary>Codigo provisoriamente reservado para o novo pedido.</summary>
        public const String CODIGO_PEDIDO = "05";

        // Layout BUX: quinze digitos, sem separador e com duas casas decimais implicitas.
        private const Int32 TAMANHO_VALOR_MONETARIO = 15;
        private const Int32 CASAS_DECIMAIS_VALOR_MONETARIO = 2;
        private const Int32 TAMANHO_AREA_DADOS = 9993;

        private const Int32 POSICAO_CPF = 7;
        private const Int32 TAMANHO_CPF = 11;
        private const Int32 POSICAO_AGENCIA = 18;
        private const Int32 TAMANHO_AGENCIA = 4;
        private const Int32 POSICAO_ESPECIE = 22;
        private const Int32 TAMANHO_ESPECIE = 2;
        private const Int32 POSICAO_CONTA = 24;
        private const Int32 TAMANHO_CONTA = 8;

        /// <summary>Executa a consulta e monta o buffer devolvido ao batch BUX.</summary>
        /// <param name="nomeProgramaBatch">Nome do programa cliente recebido pela classe Servidor.</param>
        /// <param name="areaDados">Buffer completo recebido pela classe servidora.</param>
        /// <param name="codigoRetornoUsuario">Codigo de retorno de duas posicoes.</param>
        /// <param name="bufferSaida">Buffer convertido para texto e devolvido ao chamador.</param>
        /// <param name="bufferVersao">Estrutura de comunicacao com dez mil posicoes.</param>
        public virtual void Executar(
            String nomeProgramaBatch,
            String areaDados,
            ref String codigoRetornoUsuario,
            ref String bufferSaida,
            BufferVersao bufferVersao)
        {
            Blesrgxn.RotinasGenericas rnLog =
                this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String chaveLog = "Blesxqxn_Pedido_Limite_Contratado_Consolidado";
            String rotina = "Executar";

            try
            {
                this.ValidarBufferEntrada(areaDados, bufferVersao);
                if (String.IsNullOrWhiteSpace(nomeProgramaBatch))
                {
                    throw new InvalidOperationException("Nome do programa batch nao informado.");
                }
                rnLog.GravaLogBle(
                    chaveLog,
                    rotina,
                    "Inicio. Programa=" + nomeProgramaBatch.Trim(),
                    "00");

                TOConsultaLimiteContratadoConsolidado entrada = this.MontarEntrada(areaDados);
                rnLog.GravaLogBle(
                    chaveLog,
                    rotina,
                    "Entrada: CPF=" + this.MascararCpf(entrada.Cpf.LerConteudoOuPadrao()) +
                        "; Agencia=" + entrada.Agencia.LerConteudoOuPadrao() +
                        "; Especie=" + entrada.Especie.LerConteudoOuPadrao() +
                        "; Conta=" + entrada.Conta.LerConteudoOuPadrao(),
                    "10");

                Blessexn.ConsultaLimiteContratadoConsolidado rnConsulta =
                    this.Infra.InstanciarRN<Blessexn.ConsultaLimiteContratadoConsolidado>();
                Retorno<TOConsultaLimiteContratadoConsolidado> retorno = rnConsulta.Consultar(entrada);

                if (!retorno.OK)
                {
                    this.MontarFalha(
                        retorno.Mensagem,
                        ref codigoRetornoUsuario,
                        ref bufferSaida,
                        bufferVersao);
                    rnLog.GravaLogBle(
                        chaveLog,
                        rotina,
                        "Falha: " + retorno.Mensagem.ParaOperador,
                        "20");
                    return;
                }

                this.MontarSucesso(
                    retorno.Dados,
                    ref codigoRetornoUsuario,
                    ref bufferSaida,
                    bufferVersao);
                rnLog.GravaLogBle(
                    chaveLog,
                    rotina,
                    "Sucesso. TotalConsolidado=" +
                        retorno.Dados.LimiteTotalConsolidado.LerConteudoOuPadrao().ToString(
                            "0.00",
                            CultureInfo.InvariantCulture),
                    "30");
                rnLog.GravaLogBle(chaveLog, rotina, "Fim", "40");
            }
            catch (Exception ex)
            {
                this.MontarExcecao(ref codigoRetornoUsuario, ref bufferSaida, bufferVersao);
                rnLog.GravaLogBle(chaveLog, rotina, "Exception=" + ex.ToString(), "99");
            }
        }

        /// <summary>Valida o tamanho do buffer e a estrutura de comunicacao.</summary>
        /// <param name="areaDados">Buffer completo recebido.</param>
        /// <param name="bufferVersao">Estrutura de comunicacao recebida.</param>
        private void ValidarBufferEntrada(String areaDados, BufferVersao bufferVersao)
        {
            if (bufferVersao == null || bufferVersao.AreaControle == null)
            {
                throw new InvalidOperationException("BUFFER_VERSAO nao informado.");
            }
            if (String.IsNullOrEmpty(areaDados) || areaDados.Length < POSICAO_CONTA + TAMANHO_CONTA)
            {
                throw new InvalidOperationException("Buffer de entrada incompleto para o pedido " + CODIGO_PEDIDO + ".");
            }
        }

        /// <summary>Converte os campos posicionais recebidos no TO do servico consolidado.</summary>
        /// <param name="areaDados">Buffer completo recebido.</param>
        /// <returns>TO preenchido com CPF, agencia, especie e conta.</returns>
        private TOConsultaLimiteContratadoConsolidado MontarEntrada(String areaDados)
        {
            String cpf = areaDados.Substring(POSICAO_CPF, TAMANHO_CPF).Trim();
            String agencia = areaDados.Substring(POSICAO_AGENCIA, TAMANHO_AGENCIA).Trim();
            String especie = areaDados.Substring(POSICAO_ESPECIE, TAMANHO_ESPECIE).Trim();
            String conta = areaDados.Substring(POSICAO_CONTA, TAMANHO_CONTA).Trim();

            TOConsultaLimiteContratadoConsolidado entrada =
                new TOConsultaLimiteContratadoConsolidado();
            entrada.Cpf = cpf;
            entrada.Agencia = Convert.ToInt16(agencia, CultureInfo.InvariantCulture);
            entrada.Especie = Convert.ToInt16(especie, CultureInfo.InvariantCulture);
            entrada.Conta = Convert.ToInt32(conta, CultureInfo.InvariantCulture);
            return entrada;
        }

        /// <summary>Monta os cinco valores monetarios no buffer de sucesso.</summary>
        /// <param name="resultado">Resultado devolvido pelo servico consolidado.</param>
        /// <param name="codigoRetornoUsuario">Codigo de retorno de duas posicoes.</param>
        /// <param name="bufferSaida">Buffer textual devolvido ao chamador.</param>
        /// <param name="bufferVersao">Estrutura de comunicacao.</param>
        private void MontarSucesso(
            TOConsultaLimiteContratadoConsolidado resultado,
            ref String codigoRetornoUsuario,
            ref String bufferSaida,
            BufferVersao bufferVersao)
        {
            if (resultado == null)
            {
                throw new InvalidOperationException("Consulta consolidada retornou dados nulos.");
            }

            String dadosRetorno =
                this.FormatarValorMonetario(resultado.LimiteChequeEspecial.LerConteudoOuPadrao()) +
                this.FormatarValorMonetario(resultado.LimiteCreditoUmMinuto.LerConteudoOuPadrao()) +
                this.FormatarValorMonetario(resultado.LimiteCartaoCredito.LerConteudoOuPadrao()) +
                this.FormatarValorMonetario(resultado.LimiteBanricompras.LerConteudoOuPadrao()) +
                this.FormatarValorMonetario(resultado.LimiteTotalConsolidado.LerConteudoOuPadrao());

            codigoRetornoUsuario = "00";
            bufferVersao.AreaControle.RetCod = "000".ToCharArray();
            bufferVersao.AreaControle.Dados =
                dadosRetorno.PadRight(TAMANHO_AREA_DADOS, ' ').ToCharArray();
            bufferSaida = this.ConverterEstruturaParaString(bufferVersao);
        }

        /// <summary>Monta o codigo e a mensagem devolvidos quando a RN retorna falha.</summary>
        /// <param name="mensagem">Mensagem devolvida pela RN.</param>
        /// <param name="codigoRetornoUsuario">Codigo de retorno de duas posicoes.</param>
        /// <param name="bufferSaida">Buffer textual devolvido ao chamador.</param>
        /// <param name="bufferVersao">Estrutura de comunicacao.</param>
        private void MontarFalha(
            Mensagem mensagem,
            ref String codigoRetornoUsuario,
            ref String bufferSaida,
            BufferVersao bufferVersao)
        {
            String codigo = this.NormalizarCodigoRetorno(
                mensagem == null ? String.Empty : mensagem.Identificador);
            String detalhe = mensagem == null ? "Falha sem mensagem." : mensagem.ParaUsuario;

            codigoRetornoUsuario = codigo.Substring(1, 2);
            bufferVersao.AreaControle.RetCod = codigo.ToCharArray();
            bufferVersao.AreaControle.Dados =
                detalhe.PadRight(TAMANHO_AREA_DADOS, ' ').Substring(0, TAMANHO_AREA_DADOS).ToCharArray();
            bufferSaida = this.ConverterEstruturaParaString(bufferVersao);
        }

        /// <summary>Monta o retorno padrao para uma excecao nao prevista.</summary>
        /// <param name="codigoRetornoUsuario">Codigo de retorno de duas posicoes.</param>
        /// <param name="bufferSaida">Buffer textual devolvido ao chamador.</param>
        /// <param name="bufferVersao">Estrutura de comunicacao.</param>
        private void MontarExcecao(
            ref String codigoRetornoUsuario,
            ref String bufferSaida,
            BufferVersao bufferVersao)
        {
            codigoRetornoUsuario = "99";
            if (bufferVersao != null && bufferVersao.AreaControle != null)
            {
                bufferVersao.AreaControle.RetCod = "999".ToCharArray();
                bufferVersao.AreaControle.Dados =
                    "ERRO GERAL NO PEDIDO DE LIMITE CONSOLIDADO"
                        .PadRight(TAMANHO_AREA_DADOS, ' ')
                        .ToCharArray();
                bufferSaida = this.ConverterEstruturaParaString(bufferVersao);
            }
        }

        /// <summary>Formata um decimal no layout monetario de quinze posicoes do BUX.</summary>
        /// <param name="valor">Valor monetario a formatar.</param>
        /// <returns>Valor sem separador decimal e preenchido com zeros a esquerda.</returns>
        private String FormatarValorMonetario(Decimal valor)
        {
            if (valor < Decimal.Zero)
            {
                throw new InvalidOperationException("Valor monetario negativo nao suportado pelo layout BUX.");
            }

            Decimal fator = Decimal.One;
            for (Int32 indice = 0; indice < CASAS_DECIMAIS_VALOR_MONETARIO; indice++)
            {
                fator *= 10M;
            }
            Decimal valorSemSeparador = Decimal.Round(
                valor * fator,
                0,
                MidpointRounding.AwayFromZero);
            String valorFormatado = valorSemSeparador.ToString("0", CultureInfo.InvariantCulture);
            if (valorFormatado.Length > TAMANHO_VALOR_MONETARIO)
            {
                throw new InvalidOperationException("Valor monetario excede as quinze posicoes do layout BUX.");
            }
            return valorFormatado.PadLeft(TAMANHO_VALOR_MONETARIO, '0');
        }

        /// <summary>Normaliza um identificador no campo de retorno de tres posicoes.</summary>
        /// <param name="identificador">Identificador devolvido pela RN.</param>
        /// <returns>Codigo numerico com tres posicoes.</returns>
        private String NormalizarCodigoRetorno(String identificador)
        {
            Int32 codigo;
            if (!Int32.TryParse(identificador, out codigo) || codigo < 0 || codigo > 999)
            {
                return "999";
            }
            return codigo.ToString("000", CultureInfo.InvariantCulture);
        }

        /// <summary>Converte a estrutura de dez mil posicoes para texto ANSI.</summary>
        /// <param name="bufferVersao">Estrutura preenchida.</param>
        /// <returns>Representacao textual completa do buffer.</returns>
        private String ConverterEstruturaParaString(BufferVersao bufferVersao)
        {
            Int32 tamanho = Marshal.SizeOf(bufferVersao);
            IntPtr ponteiro = Marshal.AllocHGlobal(tamanho);
            try
            {
                Marshal.StructureToPtr(bufferVersao, ponteiro, false);
                return Marshal.PtrToStringAnsi(ponteiro, tamanho);
            }
            finally
            {
                Marshal.FreeHGlobal(ponteiro);
            }
        }

        /// <summary>Oculta parte do CPF antes da gravacao em log.</summary>
        /// <param name="cpf">CPF recebido pelo pedido.</param>
        /// <returns>CPF parcialmente mascarado.</returns>
        private String MascararCpf(String cpf)
        {
            if (String.IsNullOrEmpty(cpf) || cpf.Length != TAMANHO_CPF)
            {
                return "***********";
            }
            return cpf.Substring(0, 3) + "*****" + cpf.Substring(8, 3);
        }
    }
}
