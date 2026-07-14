/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/trunk/blesmsxn_mensagens/pgm/Blesmsxn_MensagensBLE.cs $
* Revisao        - $Revision: 15880 $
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
    public class MensagensBLE : Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem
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
        public MensagensBLE(IdsRN regraNegocio, params String[] argumentos)
        {
            switch (regraNegocio)
            {
                case IdsRN.RestrinjaFiltroBYA:  // 89
                    this.paraUsuario = "Sua consulta selecionou um número excessivo de registros. Favor alterar o filtro e tentar novamente.";
                    this.paraOperador = "RestrinjaFiltroBYA: " + "Sua consulta selecionou um número excessivo de registros. Favor alterar o filtro e tentar novamente.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RegNaoEncontrado: //90
                    this.paraUsuario = argumentos[0] + " não Encontrado(a).";
                    this.paraOperador = "RegNaoEncontrado: " + argumentos[0] + " não Encontrado(a).";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FiltroNaoEncontrado: //91
                    this.paraUsuario = "Nenhum registro selecionado para o filtro fornecido.";
                    this.paraOperador = "FiltroNaoEncontrado: Nenhum registro selecionado para o filtro fornecido.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FiltroVariosRegistros: //92
                    this.paraUsuario = "A pesquisa retornou um total de " + argumentos[0] + " registros. Refaça sua pesquisa pelo CPF do cliente.";
                    this.paraOperador = "A pesquisa retornou um total de " + argumentos[0] + " registros. Refaça sua pesquisa pelo CPF do cliente.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.UltAtualizacao:
                    this.paraUsuario = "Erro na Atualização. O Registro está sendo utilizado. Tente novamente!";
                    this.paraOperador = "UltAtualizacao: Erro na Atualização. O Registro está sendo utilizado. Tente novamente!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RegJaCadastrado:
                    this.paraUsuario = argumentos[0] + " já Cadastrado(a).";
                    this.paraOperador = "RegJaCadastrado: " + argumentos[0] + " já Cadastrado(a) na Base de Dados.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RegJaCadastradoProdCredito:
                    this.paraUsuario = argumentos[0] + " já está cadastrado para a Política de Perfil " + argumentos[1] + " e Risco " + argumentos[2] + ".";
                    this.paraOperador = "RegJaCadastradoProdCredito:" + argumentos[0] + " já está cadastrado para a Política de Perfil " + argumentos[1] + " e Risco " + argumentos[2] + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RestrinjaFiltro:
                    this.paraUsuario = "Restrinja o filtro informado devido ao grande número de registros na tabela " + argumentos[0] + ". " + argumentos[1] + ".";
                    this.paraOperador = "RestrinjaFiltro: " + "Restrinja o filtro informado devido ao grande número de registros na tabela " + argumentos[0] + ". " + argumentos[1] + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer101Att:
                    this.paraUsuario = "Parâmetros Inválidos ou Insuficientes! Informe o campo " + argumentos[0] + ".";
                    this.paraOperador = "RnGer101Att: Parâmetros Inválidos ou Insuficientes! O campo " + argumentos[1] + " deve ser informado.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer102Att:
                    this.paraUsuario = argumentos[0] + " deve ser numérico.";
                    this.paraOperador = "RnGer102Att: O campo " + argumentos[1] + " deve ser numérico.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer103Att:
                    this.paraUsuario = argumentos[0] + " deve ser alfanumérico.";
                    this.paraOperador = "RnGer103Att: O campo " + argumentos[1] + " deve ser alfanumérico.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer104Att:
                    this.paraUsuario = argumentos[0] + " deve ser S ou N.";
                    this.paraOperador = "RnGer104Att: O campo " + argumentos[1] + "  deve ser S ou N.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer105Att:
                    this.paraUsuario = argumentos[0] + " deve ser uma Data Válida.";
                    this.paraOperador = "RnGer105Att: O campo " + argumentos[1] + " deve ser uma Data Válida.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer106Att:
                    this.paraUsuario = argumentos[0] + " deve ser alfabético.";
                    this.paraOperador = "RnGer106Att: O campo " + argumentos[1] + " deve ser alfabético.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RnGer107Att:
                    this.paraUsuario = "Data Final deve ser maior ou igual a Data Inicial.";
                    this.paraOperador = "RnGer107Att: Data Final deve ser maior ou igual a Data Inicial.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ExclusaoParecerProposta:
                    this.paraUsuario = "Erro Excluindo dados de PARECER_PROPOSTA para efetuar a alteração de Registro!";
                    this.paraOperador = "ExclusaoParecerProposta: Erro Excluindo dados de PARECER_PROPOSTA para efetuar a alteração de Registro!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.InclusaoParecerProposta:
                    this.paraUsuario = "Erro Incluindo dados de PARECER_PROPOSTA para efetuar a alteração de Registro!";
                    this.paraOperador = "InclusaoParecerProposta: Erro Incluindo dados de PARECER_PROPOSTA para efetuar a alteração de Registro!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ExclusaoVoto:
                    this.paraUsuario = "Não foi possível excluir o voto. Não foi encontrado voto para os parâmetros informados!";
                    this.paraOperador = "ExclusaoVoto: Não foi possível excluir o voto. Não foi encontrado voto para os parâmetros informados!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FimFluxoDeferimento:
                    this.paraUsuario = "Final do Fluxo de Deferimento. Não existe Próxima Etapa!";
                    this.paraOperador = "FimFluxoDeferimento: Final do Fluxo de Deferimento. Não existe Próxima Etapa!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FluxoDeferimentoInexistente:
                    this.paraUsuario = "Não foi encontrado Fluxo de Deferimento para Tipo Pessoa/Código de Alçada Real Informados(" + argumentos[0] + "/" + argumentos[1] + ")";
                    this.paraOperador = "FluxoDeferimentoInexistente: Não foi encontrado Fluxo de Deferimento para Tipo Pessoa/Código de Alçada Real Informados(" + argumentos[0] + "/" + argumentos[1] + ")";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ChaveEstrangeiraReferenciada:
                    this.paraUsuario = "Não é possível Excluir o Registro pois ele é referenciado em outra tabela!";
                    this.paraOperador = "ChaveEstrangeiraReferenciada: Não é possível Excluir o Registro pois ele é referenciado em outra tabela!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ConcessaoCanceladaTaxaEspecial:
                    this.paraUsuario = "Concessão Cancelada. O cliente possui uma Solicitação de TAXA ESPECIAL em andamento no sistema BLU. A concessão só poderá continuar após serem concluídas as análises destas solicitações.";
                    this.paraOperador = "ConcessaoCanceladaTaxaEspecial: Concessão Cancelada. O cliente possui uma Solicitação de TAXA ESPECIAL em andamento no sistema BLU. A concessão só poderá continuar após serem concluídas as análises destas solicitações.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaAcessoBleslck:
                    this.paraUsuario = "Falha ao acesso da Rotina de Limites Contratados (BLESLCK). Problema de Comunicação com o programa. Código de Retorno PXU: " + argumentos[0];
                    this.paraOperador = "FalhaAcessoBleslck: Falha ao acesso da Rotina de Limites Contratados (BLESLCK). Problema de Comunicação com o programa. Código de Retorno PXU: " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaComunicacaoBleslck:
                    this.paraUsuario = "Falha da Rotina de Limites Contratados (BLESLCK). Problema de Comunicação com o programa. Código de Retorno Usr.: " + argumentos[0];
                    this.paraOperador = "FalhaComunicacaoBleslck: Falha da Rotina de Limites Contratados (BLESLCK). Problema de Comunicação com o programa. Código de Retorno Usr.: " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RetornosBleslck:
                    this.paraUsuario = "Falha da Rotina de Limites Contratados (BLESLCK). Retornos da Rotina: RETCODE=" + argumentos[0] + ", SQLCODE=" + argumentos[1] + ", MSG=" + argumentos[2] + ", SQLERRM=" + argumentos[3];
                    this.paraOperador = "RetornosBleslck: Falha da Rotina de Limites Contratados (BLESLCK). Retornos da Rotina: RETCODE=" + argumentos[0] + ", SQLCODE=" + argumentos[1] + ", MSG=" + argumentos[2] + ", SQLERRM=" + argumentos[3];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.GravacaoProposta:
                    this.paraUsuario = "Não foram recebidas informações obrigatórias para gravação da proposta. Tabela: " + argumentos[0];
                    this.paraOperador = "GravacaoProposta: Não foram recebidas informações obrigatórias para gravação da proposta. Tabela: " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBrmsclxn:
                    this.paraUsuario = "Falha na execução da consulta ao BRMSCLXN. Retorno: " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "FalhaBrmsclxn: Falha na execução da consulta ao BRMSCLXN. Retorno: " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaComponenteExterno:
                    this.paraUsuario = "Falha ao acessar Componente Externo. Programa chamado: " + argumentos[0] + ". Retorno: " + argumentos[1] + " - " + argumentos[2];
                    this.paraOperador = "FalhaComponenteExterno: Falha ao acessar Componente Externo. Programa chamado: " + argumentos[0] + ". Retorno: " + argumentos[1] + " - " + argumentos[2];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaComponenteMm3:
                    this.paraUsuario = "Falha ao acessar Componente MM3. Componente/Método chamado: " + argumentos[0] + ". Retorno: " + argumentos[1] + " - " + argumentos[2];
                    this.paraOperador = "FalhaComponenteMm3: Falha ao acessar Componente MM3. Componente/Método chamado: " + argumentos[0] + ". Retorno: " + argumentos[1] + " - " + argumentos[2];
                    this.identificador = argumentos[1];
                    break;
                case IdsRN.PendenciasCadastroCpfcnpj:
                    this.paraUsuario = "CPF/CNPJ informado possui Pendências de Cadastro.";
                    this.paraOperador = "PendenciasCadastroCpfcnpj: CPF/CNPJ informado possui Pendências de Cadastro.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ErroAcessoBanrigiro: //123
                    this.paraUsuario = "Erro ao acessar os dados de Negociação para Banrisul Giro - Erro: " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "ErroAcessoBanrigiro: Erro ao acessar os dados de Negociação para Banrisul Giro - Erro: " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ErroContratacaoBanrigiro: //124
                    this.paraUsuario = "Erro ao executar a Contratação de Banrisul Giro - Rotina chamada: " + argumentos[0] + ". RetCom: " + argumentos[1] + " CodRet: " + argumentos[2] + " CodErro: " + argumentos[3] + " Mensagem: " + argumentos[4];
                    this.paraOperador = "ErroContratacaoBanrigiro: Erro ao executar a Contratação de Banrisul Giro - Rotina chamada: " + argumentos[0] + ". RetCom: " + argumentos[1] + " CodRet: " + argumentos[2] + " CodErro: " + argumentos[3] + " Mensagem: " + argumentos[4];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaPacoteTarifa: //125
                    this.paraUsuario = "Falha ao Carregar os Pacotes de Tarifas da TEB.";
                    this.paraOperador = "FalhaPacoteTarifa: Falha ao Carregar os Pacotes de Tarifas da TEB.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaPlanoAtual: //126
                    this.paraUsuario = "Falha ao Obter o Plano Atual do Cliente. BTFS15VW_OBTER - Partição Agência: " + argumentos[0] + " - Agência: " + argumentos[1] + " - Espécie: " + argumentos[2] + " - Conta: " + argumentos[3] + " - Código Falha: " + argumentos[4] + " - Descrição: " + argumentos[5];
                    this.paraOperador = "FalhaPlanoAtual: Falha ao Obter o Plano Atual do Cliente. BTFS15VW_OBTER: Partição Agência: " + argumentos[0] + " - Agência: " + argumentos[1] + " - Espécie: " + argumentos[2] + " - Conta: " + argumentos[3] + " - Código Falha: " + argumentos[4] + " - Descrição: " + argumentos[5];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaParticaoAgencia: //127
                    this.paraUsuario = "Falha ao Obter a Partição da Agência do BTF. BTFS19VW_OBTER - Agência: " + argumentos[0] + " - Código Falha: " + argumentos[1] + " - Descrição: " + argumentos[2];
                    this.paraOperador = "FalhaParticaoAgencia: Falha ao Obter a Partição da Agência do BTF. BTFS19VW_OBTER - Agência: " + argumentos[0] + " - Código Falha: " + argumentos[1] + " - Descrição: " + argumentos[2];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.AlterarPacoteTarifa: //128
                    this.paraUsuario = "Falha ao Alterar o Pacote de Tarifas da TEB. Método BTFS15VW_ALTERAR_PLANOS_EXT. Código Falha: " + argumentos[0] + " - Descrição: " + argumentos[1];
                    this.paraOperador = "AlterarPacoteTarifa: Falha ao Alterar o Pacote de Tarifas da TEB. Método BTFS15VW_ALTERAR_PLANOS_EXT. Código Falha: " + argumentos[0] + " - Descrição: " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaByasrek: //129
                    this.paraUsuario = "Falha ao Acionar a Rotina de Regras (BYASREK)." + argumentos[0];
                    this.paraOperador = "FalhaByasrek: Falha ao Acionar a Rotina de Regras (BYASREK)." + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaCategoriaAgencia: //130
                    this.paraUsuario = "Problemas ao obter a categoria da agência. " + argumentos[0];
                    this.paraOperador = "Problemas ao obter a categoria da agência. BLESM3XN_OBTER_AGENCIA. " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaConcessaoCanceladaAlcadaDeferimento: //131
                    this.paraUsuario = "Concessão cancelada: Erro ao tentar obter o a ALÇADA do DEFERIMENTO. Rotina Chamada: BYASREK via PXUSMRXX. Retorno da Comunicação: " + argumentos[0] + ". Mensagem da Rotina Chamada: " + argumentos[1];
                    this.paraOperador = "Concessão cancelada: Erro ao tentar obter o a ALÇADA do DEFERIMENTO. Rotina Chamada: BYASREK via PXUSMRXX. Retorno da Comunicação: " + argumentos[0] + ". Mensagem da Rotina Chamada: " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.EmissaoTermo: //132
                    this.paraUsuario = "A impressão/reimpressão do contrato não é permitida para propostas que foram encerradas, canceladas ou Indeferidas";
                    this.paraOperador = "A impressão/reimpressão do contrato não é permitida para propostas que foram encerradas, canceladas ou Indeferidas";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaConsultaClienteEspecial: //133
                    this.paraUsuario = "Não foi possível consultar se o Cliente é Especial. Ocorreu erro na rotina BMIS06VW. Código recebido foi " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "Não foi possível consultar se o Cliente é Especial. Ocorreu erro na rotina BMIS06VW. Código recebido foi " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ClienteNaoEspecial: //134
                    this.paraUsuario = "Cliente não classificado como Especial devido ao retorno recebido. " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "Cliente não classificado como Especial devido ao retorno recebido. " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaCarregarTaxasBtp: //135
                    this.paraUsuario = "Falha ao carregar Taxas BTP. " + argumentos[0];
                    this.paraOperador = "Falha ao carregar Taxas BTP.  " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ExtracontabilNaoPermitido: //136
                    this.paraUsuario = "Extra Contábil escolhido não permitido pelo Sistema de Conta Corrente. Motivo: " + argumentos[0];
                    this.paraOperador = "Extra Contábil escolhido não permitido pelo Sistema de Conta Corrente. Motivo: " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaConsultarBya: //137
                    this.paraUsuario = "Erro ao Consultar Bya. Mensagem=" + argumentos[1];
                    this.paraOperador = "Erro ao Consultar Bya. CodigoFalha= " + argumentos[0] + "; Descrição= " + argumentos[1] + "; Sistema= " + argumentos[2] + "; Módulo=" + argumentos[3] + "; Função= " + argumentos[4] + "; ComandoSQL= " + argumentos[5] + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObterLimContratado: //138
                    this.paraUsuario = "Falha ao Obter o Limite Contratado no Cheque. Código recebido de " + argumentos[0] + ":" + argumentos[1] + " - " + argumentos[2];
                    this.paraOperador = "Falha ao Obter o Limite Contratado no Cheque. Código recebido de " + argumentos[0] + ":" + argumentos[1] + " - " + argumentos[2];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.TrocaAlcadaComiteDecisorio: //139
                    this.paraUsuario = "Troca de alçada não permitida pois a proposta não encontra-se na etapa de votação do comitê decisório. Tente novamente quando a proposta estiver na situação 'Em Votação na Alçada do Deferimento'.";
                    this.paraOperador = "TrocaAlcadaComiteDecisorio: Troca de alçada não permitida pois a proposta não encontra-se na etapa de votação do comitê decisório. Tente novamente quando a proposta estiver na situação 'Em Votação na Alçada do Deferimento'.)";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaPxuosdxw: //140
                    this.paraUsuario = "Falha na chamada da PXUOSDXW para calcular data de vencimento na gravação da garantia. Rcode: " + argumentos[0] + ". CodRetorno: " + argumentos[1];
                    this.paraOperador = "FalhaPxuosdxw: Falha na chamada da PXUOSDXW para calcular data de vencimento na gravação da garantia. Rcode: " + argumentos[0] + ". CodRetorno: " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObterTaxasBtp: //141
                    this.paraUsuario = "Falha ao Obter Taxas BTP para os seguintes filtros informados: " + argumentos[0];
                    this.paraOperador = "Falha ao Obter Taxas BTP para os seguintes filtros informados: " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaGerenciaProcesso: //142
                    this.paraUsuario = argumentos[0];
                    this.paraOperador = "Falha ao acessar Componente BYAS98VW/Gerencia_Processo. Motivo=" + argumentos[0] + ". CodRet=" + argumentos[1];
                    this.identificador = argumentos[1];
                    break;
                case IdsRN.FalhaConsultarBbh: //143
                    this.paraUsuario = "Falha na comunicação com a Pxuomrxw(BBHSS3CX). " + argumentos[0];
                    this.paraOperador = "Falha na comunicação com a Pxuomrxw(BBHSS3CX). " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaRegistrarBcg: //144
                    this.paraUsuario = "Processo interrompido devido aos dados de contrato estarem divergentes. CSS_BLE='" + argumentos[0] + "', CSS_BCG='" + argumentos[1] + "'";
                    this.paraOperador = "Processo interrompido devido aos dados de contrato estarem divergentes. CSS_BLE='" + argumentos[0] + "', CSS_BCG='" + argumentos[1] + "'";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PoliticaLimitesNaoConfere: //145
                    this.paraUsuario = "Conforme política de crédito, o valor a deferir de " + argumentos[0] + " do " + argumentos[1] + " está " + argumentos[2] + " do que o valor " + argumentos[3] + " do produto: " + argumentos[4] + ".";
                    this.paraOperador = "Conforme política de crédito, o valor a deferir de " + argumentos[0] + " do " + argumentos[1] + " está " + argumentos[2] + " do que o valor " + argumentos[3] + " do produto: " + argumentos[4] + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ValorInteiroMultipoDez: //150
                    this.paraUsuario = "Verificar o valor informado do produto " + argumentos[0] + ". O mesmo deve ser múltiplo de DEZ e os centavos igual a ZERO.";
                    this.paraOperador = "Verificar o valor informado do produto " + argumentos[0] + ". O mesmo deve ser múltiplo de DEZ e os centavos igual a ZERO.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ValidaSaldoProdutos: //151
                    this.identificador = StringEnum(regraNegocio);
                    this.paraUsuario = argumentos[0] + argumentos[2];
                    this.paraOperador = argumentos[1];
                    break;
                case IdsRN.ValidaAssinaturaApp: //152
                    this.identificador = StringEnum(regraNegocio);
                    this.paraUsuario = "PROPOSTA PENDENTE DE ASSINATURA VIA BANRISUL DIGITAL Código Assinatura " + argumentos[0] + " para o Cliente " + argumentos[1] + ".|Contate o cliente e peça que assine no Banrisul Digital.|Ou,|Desejando cancelar a confirmação da CONCESSAO PF COM ASSINATURA DIGITAL e emitir o documento para o cliente assinar fisicamente, acesse Consultas PF > Limites Contratados PF e clique em Imprimir Proposta/Contrato.|" + argumentos[2];
                    this.paraOperador = "PROPOSTA PENDENTE DE ASSINATURA VIA BANRISUL DIGITAL Código Assinatura " + argumentos[0] + " para o Cliente " + argumentos[1] + ".|Contate o cliente e peça que assine no Banrisul Digital.|Ou,|Desejando cancelar a confirmação da CONCESSAO PF COM ASSINATURA DIGITAL e emitir o documento para o cliente assinar fisicamente, acesse Consultas PF > Limites Contratados PF e clique em Imprimir Proposta/Contrato.|" + argumentos[2];
                    break;
                case IdsRN.ComunicacaoBatchVersaoInexistente: //160
                    this.paraUsuario = "Não foi encontrado a versão " + argumentos[0] + " para realizar a Comunicação Batch.";
                    this.paraOperador = "Não foi encontrado a versão " + argumentos[0] + " para realizar a Comunicação Batch.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ComunicacaoBatchPedidoInexistente: //161
                    this.paraUsuario = "Não foi encontrado o pedido " + argumentos[0] + " para realizar a Comunicação Batch.";
                    this.paraOperador = "Não foi encontrado o pedido " + argumentos[0] + " para realizar a Comunicação Batch.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ComunicacaoBatchXmlInexistente: //162
                    this.paraUsuario = "Falha ao carregar XML de entrada: Msg=" + argumentos[0] + ", CodREt=" + argumentos[1];
                    this.paraOperador = "Falha ao carregar XML de entrada: Msg=" + argumentos[0] + ", CodREt=" + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ComunicacaoBatchException: //163
                    this.paraUsuario = "Erro na comunicação com Batch: Msg=" + argumentos[0] + ", CodREt=" + argumentos[1];
                    this.paraOperador = "Erro na comunicação com Batch: Msg=" + argumentos[0] + ", CodREt=" + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ConcessaoBleCancelar: //164
                    this.paraUsuario = "Concessão Cancelada. Motivo: " + argumentos[0];
                    this.paraOperador = "Concessão Cancelada. Motivo=" + argumentos[0] + ", CodREt=" + argumentos[1] + ", Rotina=" + argumentos[2] + ", Ponto=" + argumentos[3] + ", Origem=" + argumentos[4];
                    this.identificador = argumentos[1];
                    break;
                case IdsRN.ConcessaoBleFalha: //165
                    this.paraUsuario = argumentos[0];
                    this.paraOperador = "Motivo=" + argumentos[0] + ", Codigo=" + argumentos[1] + ", Rotina=" + argumentos[2] + ", Ponto=" + argumentos[3] + ", Origem=" + argumentos[4];
                    this.identificador = argumentos[1];
                    break;
                case IdsRN.ClientePossuiContratado: //200
                    this.paraUsuario = "Concessão não permitida. Cliente possui produtos contratados que não são mais permitidos na atual política em que se enquadra. Providenciar encerramento do(s) produto(s) listado(s) abaixo, antes de nova concessão.";
                    this.paraOperador = "Concessão não permitida. Cliente possui produtos contratados que não são mais permitidos na atual política em que se enquadra. Providenciar encerramento do(s) produto(s) listado(s) abaixo, antes de nova concessão.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.AlterarChequeEspecial: //210
                    this.paraUsuario = "Erro ao Alterar " + argumentos[0] + " do Cheque Especial. Código de Retorno Recebido de BCCSB2VW:" + argumentos[1];
                    this.paraOperador = "Erro ao Alterar " + argumentos[0] + " do Cheque Especial. Código de Retorno Recebido de BCCSB2VW:" + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.AlterarLimiteChequeEspecial: //211
                    this.paraUsuario = "Não foi possível alterar o Limite do Cheque Especial. Motivo: " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "Não foi possível alterar o Limite do Cheque Especial. Motivo: " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.AlterarDtvencChequeEspecial: //212
                    this.paraUsuario = "Não foi possível alterar a Data de Vencimento do Cheque Especial. Motivo: " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "Não foi possível alterar a Data de Vencimento do Cheque Especial. Motivo: " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.AlterarExtracontabilChequeEsp: //213
                    this.paraUsuario = "Não foi possível alterar o Extra-Contábil do Cheque Especial. Motivo: " + argumentos[0] + " - " + argumentos[1];
                    this.paraOperador = "Não foi possível alterar o Extra-Contábil do Cheque Especial. Motivo: " + argumentos[0] + " - " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ValorAcimaSolicitado: //214
                    this.paraUsuario = "Valor solicitado para " + argumentos[0] + " está acima do valor autorizado no sistema BLU. A proposta será cancelada e será necessário reiniciar a concessão. Solicitado: R$ " + argumentos[1] + ". Autorizado BLU: R$ " + argumentos[2] + ".";
                    this.paraOperador = "Valor solicitado para " + argumentos[0] + " está acima do valor autorizado no sistema BLU. A proposta será cancelada e será necessário reiniciar a concessão. Solicitado: R$ " + argumentos[1] + ". Autorizado BLU: R$ " + argumentos[2] + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ReimpressaoTermoProdutoEncerrado: //252
                    this.paraUsuario = "Não foi possível reimprimir todos os contratos pois existem produtos que foram encerrados, cancelados ou indeferidos";
                    this.paraOperador = "Não foi possível reimprimir todos os contratos pois existem produtos que foram encerrados, cancelados ou indeferidos";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PoliticaDeCreditoParaProduto: //253
                    this.paraUsuario = "Política de Crédito não cadastrada no sistema BLE para o produto = " + argumentos[0] + ", perfil = " + argumentos[1] + " e risco = " + argumentos[2] + ". Entrar em contato com a Unidade de Crédito.";
                    this.paraOperador = "Política de Crédito não cadastrada no sistema BLE para o produto = " + argumentos[0] + ", perfil = " + argumentos[1] + " e risco = " + argumentos[2] + ". Entrar em contato com a Unidade de Crédito.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.SemContaBCC: //254
                    this.paraUsuario = "Conta não encontrada no BCC.";
                    this.paraOperador = "Conta não encontrada no BCC.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ProcessoNaoPermitido: //255
                    this.paraUsuario = string.Format("Processo não permitido. Motivo: {0}", argumentos[0]);
                    this.paraOperador = string.Format("Processo não permitido. Motivo: {0}", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ProcessoInconsistente: //256
                    this.paraUsuario = string.Format("Processo BLE com problema de ambiente. Entre em contato com a chave EMPRESTIMOS FINANCIAMENTOS GESTAO LIMITES para informar o problema. Motivo: {0}", argumentos[0]);
                    this.paraOperador = string.Format("Processo BLE com problema de ambiente. Entre em contato com a chave EMPRESTIMOS FINANCIAMENTOS GESTAO LIMITES para informar o problema. Motivo: {0}", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.BwaFinalizarDeferimentoPFInconsistente: //257
                    this.paraUsuario = "Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de envio p/registro.\nEntre na transação Acompanhamento de Processos de Crédito PF e reative a proposta por lá.";
                    this.paraOperador = "Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de envio p/registro.\nEntre na transação Acompanhamento de Processos de Crédito PF e reative a proposta por lá.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaEnvioEmail: //258
                    this.paraUsuario = "Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de envio p/registro.\nEntre na transação Acompanhamento de Processos de Crédito PF e reative a proposta por lá.";
                    this.paraOperador = "Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de envio p/registro.\nEntre na transação Acompanhamento de Processos de Crédito PF e reative a proposta por lá.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.BwaFinalizarDeferimentoPFAssinaturaApp: //259
                    this.paraUsuario = "Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de assinatura pelo cliente no Banrisul Digital.";
                    this.paraOperador = "Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de assinatura pelo cliente no Banrisul Digital.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.BjpProtocoloAssinatura: //260
                    this.paraUsuario = "Proposta assinada digitalmente sem PROTOCOLO IP DE ASSINATURA.";
                    this.paraOperador = "Proposta assinada digitalmente sem PROTOCOLO IP DE ASSINATURA.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.BjpReducaoMassificada: //261
                    String bjpReducaoMassificada = "Proposta de REDUÇÃO de limite com comunicação ao cliente por meio de MODAL ou SMS.";
                    bjpReducaoMassificada = bjpReducaoMassificada + "Para reemissão de formalização com assinatura física ou no App Banrisul, reimprima a concessão anterior.";
                    this.paraUsuario = bjpReducaoMassificada;
                    this.paraOperador = bjpReducaoMassificada;
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RetornarFalhaMensagem: //262
                    this.paraUsuario = argumentos[0];
                    this.paraOperador = argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaChamadaRotina: //300
                    this.paraUsuario = string.Format("Falha na chamada da rotina {0}. CodRet={1}', Msg={2}.", argumentos[0], argumentos[1], argumentos[2]);
                    this.paraOperador = string.Format("Falha na chamada da rotina {0}. CodRet={1}', Msg={2}.", argumentos[0], argumentos[1], argumentos[2]);
                    break;
                case IdsRN.FalhaSaldoBQI: //301
                    this.paraUsuario = string.Format("Não foi possível obter o Saldo da Conta. Motivo={2}.\n\nROTINA={0}. RET={1}.", argumentos[0], argumentos[1], argumentos[2]);
                    this.paraOperador = string.Format("Não foi possível obter o Saldo da Conta. Motivo={2}.\n\nROTINA={0}. RET={1}.", argumentos[0], argumentos[1], argumentos[2]);
                    break;
                case IdsRN.IdPropostaBleNenhumRegistro: //302
                    this.paraUsuario = string.Format("Não existe Proposta BLE para a chave {0}.", argumentos[0]);
                    this.paraOperador = string.Format("Não existe Proposta BLE para a chave {0}.", argumentos[0]);
                    break;
                case IdsRN.IdPropostaBleTamanho: //303
                    this.paraUsuario = string.Format("Chave ID_PROPOSTA_BLE não possui 22 caracteres. ID_PROPOSTA_BLE={0}, TAMANHO={1}.", argumentos[0], argumentos[1]);
                    this.paraOperador = string.Format("Chave ID_PROPOSTA_BLE não possui 22 caracteres. ID_PROPOSTA_BLE={0}, TAMANHO={1}.", argumentos[0], argumentos[1]);
                    break;
                case IdsRN.PercCdiAbaixo:
                    this.paraUsuario = "Percentual CDI informado está abaixo do Percentual Padrão.";
                    this.paraOperador = "Percentual CDI informado está abaixo do Percentual Padrão.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PercCdiAcima:
                    this.paraUsuario = "Percentual CDI informado está acima do Percentual Máximo.";
                    this.paraOperador = "Percentual CDI informado está acima do Percentual Máximo.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.VctoBanrigiro:
                    this.paraUsuario = "Dia de Vencimento deve ser entre 1 e 28.";
                    this.paraOperador = "Dia de Vencimento deve ser entre 1 e 28.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ErroTamanho:
                    this.paraUsuario = "Tamanho informado para campo " + argumentos[0] + " maior do que o definido na base.";
                    this.paraOperador = "Tamanho informado para campo " + argumentos[0] + " maior do que o definido na base.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaConsultarBdy:
                    this.paraUsuario = "Erro ao Consultar BDY. Mensagem=" + argumentos[1];
                    this.paraOperador = "Erro ao Consultar BDY. CodigoFalha= " + argumentos[0] + "; Descrição= " + argumentos[1] + "; Sistema= " + argumentos[2] + "; Módulo=" + argumentos[3] + "; Função= " + argumentos[4] + "; ComandoSQL= " + argumentos[5] + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;

                case IdsRN.FalhaCalculoNcLider: //220
                    this.paraUsuario = "Ocorreu erro na PXU ao Calcular o NC do Cliente Líder. Retorno: " + argumentos[0];
                    this.paraOperador = "Ocorreu erro na PXU ao Calcular o NC do Cliente Líder. Retorno: " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObterSituacaoProposta: //221
                    this.paraUsuario = "Não foi possível obter a descrição da situação da Proposta. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.paraOperador = "Não foi possível obter a descrição da situação da Proposta. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaListarProdPropostaAnterior: //222
                    this.paraUsuario = "Falha ao Carregar os dados da Proposta Anterior. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.paraOperador = "Falha ao Carregar os dados da Proposta Anterior. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaListarProdPropostaAtual: //223
                    this.paraUsuario = "Falha ao Carregar os dados da Proposta Atual. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.paraOperador = "Falha ao Carregar os dados da Proposta Atual. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObterNomeLider: //224
                    this.paraUsuario = "Erro ao Obter o Nome do Líder. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.paraOperador = "Erro ao Obter o Nome do Líder. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PendenciasCadastroCpfcnpjConjuge: //225
                    this.paraUsuario = "CPF/CNPJ do Cônjuge informado possui Pendências de Cadastro. CPF Cliente: " + argumentos[0] + ". CPF Conjuge:" + argumentos[1];
                    this.paraOperador = "CPF/CNPJ do Cônjuge informado possui Pendências de Cadastro. CPF Cliente: " + argumentos[0] + ". CPF Conjuge:" + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PrzCheque: //226
                    this.paraUsuario = "Prazo do cheque deve ser maior que 0 (zero).";
                    this.paraOperador = "Prazo do cheque deve ser maior que 0 (zero).";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.GravaDeferimento: //227
                    this.paraUsuario = "Não foram recebidas informações obrigatórias para gravação do Deferimento. Tabela:" + argumentos[0];
                    this.paraOperador = "Não foram recebidas informações obrigatórias para gravação do Deferimento. Tabela:" + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RetornoGerenciaDeferimento: //228
                    this.paraUsuario = "Voto/Parecer registrado com sucesso.";
                    this.paraOperador = "Voto/Parecer registrado com sucesso.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.CampoObrigatorio: //229
                    this.paraUsuario = "Falha ao acesso da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Parâmetro Obrigatório não informado " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ".";
                    this.paraOperador = "Falha ao acesso da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Parâmetro Obrigatório não informado " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ErroComunicacaoByaspekByasepk: //230
                    this.paraUsuario = "Falha ao acesso da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Problema de Comunicação com o programa. " +
                                       "Código de Retorno PXU: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ".";
                    this.paraOperador = "Falha ao acesso da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Problema de Comunicação com o programa. " +
                                        "Código de Retorno PXU: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ErroRetUsuarioByaspekByasepk: //231
                    this.paraUsuario = "Falha da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Problema de Comunicação com o programa. " +
                                       "Código de Retorno Usr: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ".";
                    this.paraOperador = "Falha da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Problema de Comunicação com o programa. " +
                                        "Código de Retorno Usr: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ErroRetCodeByaspekByasepk: //232
                    this.paraUsuario = "Falha da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Retornos da Rotina: RETCODE=" + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ", " +
                                       "SQLCODE=" + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                       "MSG=" + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                       "SQLERRM=" + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ".";
                    this.paraOperador = "Falha da Rotina de " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Retornos da Rotina: RETCODE=" + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ", " +
                                        "SQLCODE=" + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                        "MSG=" + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                        "SQLERRM=" + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObterDescrAlcada: //233
                    this.paraUsuario = "Erro ao Obter a Descrição da Alçada. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.paraOperador = "Erro ao Obter a Descrição da Alçada. Retorno: " + argumentos[0] + " – " + argumentos[1];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaTrocaEtapa: //235
                    this.paraUsuario = "Problemas na troca de Etapa Deferimento para o novo tipo de comitê=" + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Componente BLESEDXN_TROCA_ALCADA: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ".";
                    this.paraOperador = "Problemas na troca de Etapa Deferimento para o novo tipo de comitê=" + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Componente BLESEDXN_TROCA_ALCADA: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaExclusaoParecer: //236
                    this.paraUsuario = "Problemas na exclusão de parecer / voto da proposta registrada pela alçada real de origem=" + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Componente BLESVPXN_GERENCIAR_EXCLUIR: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ". " +
                                       "Data Voto: " + (argumentos != null && argumentos.Length > 5 ? argumentos[5] : String.Empty) + ".";
                    this.paraOperador = "Problemas na exclusão de parecer / voto da proposta registrada pela alçada real de origem=" + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Componente BLESVPXN_GERENCIAR_EXCLUIR: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ". " +
                                        "Data Voto: " + (argumentos != null && argumentos.Length > 5 ? argumentos[5] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObtencaoLista: //237
                    this.paraUsuario = "Problemas na obtenção da lista de votantes da alçada real de origem=" + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Componente BLESVPXN_LISTAR: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ".";
                    this.paraOperador = "Problemas na obtenção da lista de votantes da alçada real de origem=" + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                        "Componente BLESVPXN_LISTAR: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 4 ? argumentos[4] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaAtualizacaoAlcada: //238
                    this.paraUsuario = "Problemas na atualização da Alçada REAL na tabela BLE.LIMITE_PROPOSTA. " +
                                       "Componente BLESLPXN_ALTERAR: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.paraOperador = "Problemas na atualização da Alçada REAL na tabela BLE.LIMITE_PROPOSTA. " +
                                        "Componente BLESLPXN_ALTERAR: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaObtencaoRegistro: //239
                    this.paraUsuario = "Problemas na obtenção do último registro da BLE.ETAPA_DEFERIMENTO da proposta. " +
                                       "Componente BLESEDXN_LISTA: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.paraOperador = "Problemas na obtenção do último registro da BLE.ETAPA_DEFERIMENTO da proposta. " +
                                        "Componente BLESEDXN_LISTA: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaExclusaoRegistro: //240
                    this.paraUsuario = "Problemas na exclusão do último registro da tabela BLE.ETAPA_DEFERIMENTO da proposta. " +
                                       "Componente: BLESEDXN_EXCLUIR: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.paraOperador = "Problemas na exclusão do último registro da tabela BLE.ETAPA_DEFERIMENTO da proposta. " +
                                        "Componente: BLESEDXN_EXCLUIR: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaDefinicaoRegistro: //241
                    this.paraUsuario = "Problemas na definição do novo último registro da tabela BLE.ETAPA_DEFERIMENTO da proposta. " +
                                       "Componente BLESEDXN_OBTER_MAX_ETAPA: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                       "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                       "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.paraOperador = "Problemas na definição do novo último registro da tabela BLE.ETAPA_DEFERIMENTO da proposta. " +
                                        "Componente BLESEDXN_OBTER_MAX_ETAPA: " + (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + " - " +
                                        (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + ". " +
                                        "CNPJ: " + (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ", " +
                                        "Dt. Solicitação: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.RetornoBrmSistOrigCalc: //242
                    this.paraUsuario = "CONCESSÃO CANCELADA. Cliente se enquadrou como cálculo de LR manual, mas o mesmo não foi encontrado no sistema de LR Manual (BGO). Será necessário solicitar ANÁLISE DE RISCO manual(via BLU) antes de refazer o processo de concessão";
                    this.paraOperador = "RetornoBrmSistOrigCalc: CONCESSÃO CANCELADA. Cliente se enquadrou como cálculo de LR manual, mas o mesmo não foi encontrado no sistema de LR Manual (BGO). Será necessário solicitar ANÁLISE DE RISCO manual(via BLU) antes de refazer o processo de concessão";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaAcessoRotina: //243
                    this.paraUsuario = "Falha no acesso à rotina " +
                                       (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Mensagem Retornada: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                       "Parâmetro Informado: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.paraOperador = "Falha no acesso à rotina " +
                                       (argumentos != null && argumentos.Length > 0 ? argumentos[0] : String.Empty) + ". " +
                                       "Mensagem Retornada: " + (argumentos != null && argumentos.Length > 1 ? argumentos[1] : String.Empty) + " - " +
                                       (argumentos != null && argumentos.Length > 2 ? argumentos[2] : String.Empty) + ". " +
                                       "Parâmetro Informado: " + (argumentos != null && argumentos.Length > 3 ? argumentos[3] : String.Empty) + ".";
                    this.identificador = StringEnum(regraNegocio);
                    break;

                case IdsRN.EnviaRegParaParecer: //244
                    this.paraUsuario = "Proposta enviada para registro de parecer " + argumentos[0] + ". ";
                    this.paraOperador = "Proposta enviada para registro de parecer " + argumentos[0] + ". ";
                    this.identificador = StringEnum(regraNegocio);
                    break;

                case IdsRN.ParecerJaRegistrado: //245
                    this.paraUsuario = "Parecer " + argumentos[0] + " já foi registrado. ";
                    this.paraOperador = "Parecer " + argumentos[0] + " já foi registrado. ";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.VotoMinerva: //246
                    this.paraUsuario = "Não pode haver mais de um deferidor por Alçada com poder de voto minerva.";
                    this.paraOperador = "Não pode haver mais de um deferidor por Alçada com poder de voto minerva.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.QtdDeferidoresPorAlcada: //247
                    this.paraUsuario = "Comitê deve ter, no mínimo, " + argumentos[0] + " deferidores presentes por alçada.";
                    this.paraOperador = "Comitê deve ter, no mínimo, " + argumentos[0] + " deferidores presentes por alçada.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.DeferPossuiPropPendenteAlt: //248
                    this.paraUsuario = "Atenção: A alteração será efetuada, porém o deferidor possui prosposta(s) que ainda " +
                                       "não foi/foram votada(s). Se desejar trocar o deferidor desta(s) proposta(s) não " +
                                       "votada(s), acesse a transação Alterar Deferidor de Proposta. ";
                    this.paraOperador = "Atenção: A alteração será efetuada, porém o deferidor possui prosposta(s) que ainda " +
                                        "não foi/foram votada(s). Se desejar trocar o deferidor desta(s) proposta(s) não " +
                                        "votada(s), acesse a transação Alterar Deferidor de Proposta. ";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.DeferPossuiPropPendenteExc: //249
                    this.paraUsuario = "O Deferidor " + argumentos[0] + " da Alçada " + argumentos[1] + " não pode ser excluído porque possui propostas pendentes da votação. Para excluir este deferidor, deverão ser feitas as seguintes etapas: " +
                                       "1) Altere, nesta mesma transação, a situação deste deferidor para AUSENTE, para que o sistema não distribua mais propostas para ele voltar. " +
                                       "2) Entre no menu LIMITES - DEFERIMENTO - ALTERA DEFERIDOR DA PROPOSTA para trocar a votação deste deferidor para outro deferidor que pertença a mesma alçada. " +
                                       "3) Após a execução dos passos anteriores o deferidor desejado poderá ser excluído.";
                    this.paraOperador = "O Deferidor {0} da Alçada {1} não pode ser excluído porque possui propostas pendentes da votação. Para excluir este deferidor, deverão ser feitas as seguintes etapas: " +
                                        "1) Altere, nesta mesma transação, a situação deste deferidor para AUSENTE, para que o sistema não distribua mais propostas para ele voltar. " +
                                        "2) Entre no menu LIMITES - DEFERIMENTO - ALTERA DEFERIDOR DA PROPOSTA para trocar a votação deste deferidor para outro deferidor que pertença a mesma alçada. " +
                                        "3) Após a execução dos passos anteriores o deferidor desejado poderá ser excluído.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.CodigoDeferidorInvalido: //250
                    this.paraUsuario = "Código do Deferidor Inválido.";
                    this.paraOperador = "Código do Deferidor Inválido.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.DeferNaoAssociadoAlcada: //251
                    this.paraUsuario = "Deferidor não associado à Alçada Informada.";
                    this.paraOperador = "Deferidor não associado à Alçada Informada.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PoliticaTpprodcredInexistente:
                    this.paraUsuario = "Não Existe Política de Tipos de Produto de Crédito. Entre em contato com DEOCRE.";
                    this.paraOperador = "Não Existe Política de Tipos de Produto de Crédito. Entre em contato com DEOCRE.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PoliticaTpprodcredIndisponivel:
                    this.paraUsuario = "Política de Tipos de Produto de Crédito Não está Disponibilizada para Uso. Entre em contato com DEOCRE.";
                    this.paraOperador = "Política de Tipos de Produto de Crédito Não está Disponibilizada para Uso. Entre em contato com DEOCRE.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PoliticaProdcredInexistente:
                    this.paraUsuario = "Não Existe Política de Produto de Crédito. Entre em contato com DEOCRE.";
                    this.paraOperador = "Não Existe Política de Produto de Crédito. Entre em contato com DEOCRE.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.PoliticaProdcredIndisponivel:
                    this.paraUsuario = "Política de Produto de Crédito Não está Disponibilizada para Uso. Entre em contato com DEOCRE.";
                    this.paraOperador = "Política de Produto de Crédito Não está Disponibilizada para Uso. Entre em contato com DEOCRE.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ProdutoCreditoNaoEncontrado:
                    this.paraUsuario = string.Format("Produto não Encontrado na Tabela de Produtos de Crédito - BIB. Código de Produto = {0}", argumentos[0]);
                    this.paraOperador = string.Format("Produto não Encontrado na Tabela de Produtos de Crédito - BIB. Código de Produto = {0}", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.CpfCnpjInvalido:
                    this.paraUsuario = String.Format("{0} inválido! Favor verificar.", argumentos[0]);
                    this.paraOperador = String.Format("{0} inválido! Favor verificar.", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.CampoExigeParecer:
                    this.paraUsuario = "Para selecionar o campo Exige Parecer é necessário que exista algum Deferidor cadastrado para a alçada!";
                    this.paraOperador = "Para selecionar o campo Exige Parecer é necessário que exista algum Deferidor cadastrado para a alçada!";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.ProdutosNaoPriorizados:
                    this.paraUsuario = "Tipos de Produto de Crédito não foram Priorizados. Entre em contato com DEOCRE.";
                    this.paraOperador = "Tipos de Produto de Crédito não foram Priorizados. Entre em contato com DEOCRE.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.NumContratoNaoGerado:
                    this.paraUsuario = "Número do contrato não foi gerado para a proposta! Entre em contato com a Unidade de Crédito para verificar essa situação.";
                    this.paraOperador = "Número do contrato não foi gerado para a proposta! Entre em contato com a Unidade de Crédito para verificar essa situação.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.MaisDeUmaPropAtiva:
                    this.paraUsuario = "Cliente possui mais de uma proposta ativa! Entre em contato com a Unidade de Crédito para verificar essa situação.";
                    this.paraOperador = "Cliente possui mais de uma proposta ativa! Entre em contato com a Unidade de Crédito para verificar essa situação.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.NenhumaPropostaAtiva: //691
                    this.paraUsuario = String.Format("Não foi encontrada proposta ATIVA para o cliente {0}.", argumentos[0]);
                    this.paraOperador = String.Format("Não foi encontrada proposta ATIVA para o cliente {0}.", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.VariasPropostaAtiva: //692
                    this.paraUsuario = String.Format("Existem mais de uma proposta ATIVA para o cliente {0}.", argumentos[0]);
                    this.paraOperador = String.Format("Existem mais de uma proposta ATIVA para o cliente {0}.", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.CalculadoraLimites: //720
                    if ((argumentos[1].Trim() != String.Empty) || (argumentos[2].Trim() != String.Empty))
                    {
                        this.paraUsuario = argumentos[0] + "  Retorno: " + argumentos[1] + " - " + argumentos[2];
                        this.paraOperador = argumentos[0] + "  Retorno: " + argumentos[1] + " - " + argumentos[2];
                    }
                    else
                    {
                        this.paraUsuario = argumentos[0];
                        this.paraOperador = argumentos[0];
                    }
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaConsultarPmt: //820
                    this.paraUsuario = String.Format("Não foi possível efetuar a simulação do valor PMT - BPV. CodRet={0}. Motivo={1}", argumentos[0], argumentos[1]);
                    this.paraOperador = String.Format("Não foi possível efetuar a simulação do valor PMT - BPV. CodRet={0}. Motivo={1}", argumentos[0], argumentos[1]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBrmPolitica: //833
                    this.paraUsuario = String.Format("Motivo=Cliente CPF {0}, Perfil {1}, Risco {2} sem política de crédito. Contate a chave Credito Gestao Limites.", argumentos[0], argumentos[1], argumentos[2]);
                    this.paraOperador = String.Format("Motivo=Cliente CPF {0}, Perfil {1}, Risco {2} sem política de crédito. Contate a chave Credito Gestao Limites.", argumentos[0], argumentos[1], argumentos[2]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBrmRestricoes: //836
                    this.paraUsuario = String.Format("Motivo=Cliente possui ocorrência(s) restritiva(s) para concessão do Mix de Produtos: {0}", argumentos[0]);
                    this.paraOperador = String.Format("Motivo=Cliente possui ocorrência(s) restritiva(s) para concessão do Mix de Produtos: {0}", argumentos[0]);
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBrmCadastro: //897
                    this.paraUsuario = "Motivo=Ficha cadastral não atualizada e/ou liberada. Providencie regularização antes da concessão.";
                    this.paraOperador = "Motivo=Ficha cadastral não atualizada e/ou liberada. Providencie regularização antes da concessão.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBrmImpedimento: //898
                    this.paraUsuario = "Cliente possui Impedimento(s)/Restrição(ões). Vide o Portal Banrisul > Crédito > Consulta Cálculo de Risco.";
                    this.paraOperador = "Cliente possui Impedimento(s)/Restrição(ões). Vide o Portal Banrisul > Crédito > Consulta Cálculo de Risco.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBrmAmbiente: //899
                    this.paraUsuario = "Tente novamente. Caso o problema persista, contate a chave Credito Gestao Limites por e-mail.";
                    this.paraOperador = "Tente novamente. Caso o problema persista, contate a chave Credito Gestao Limites por e-mail.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaCargaProdutos: //900
                    this.paraUsuario = "Falha ao carregar Produtos de Crédito - BIB.";
                    this.paraUsuario = "Falha ao carregar Produtos de Crédito - BIB.";
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaBluConta: //901
                    this.paraUsuario = string.Format("Falha ao obter Contas Bib - {0} - da tabela BLU.CONTA. CODRET={1}.\nEntre em contato com o Administrador do sistema.", argumentos[0], argumentos[1]);
                    this.paraOperador = string.Format("Falha ao obter Contas Bib - {0} - da tabela BLU.CONTA. CODRET={1}.\nEntre em contato com o Administrador do sistema.", argumentos[0], argumentos[1]);
                    break;
                case IdsRN.AssinaturaDigitalInvalida: //902
                    this.identificador = "902";
                    this.paraUsuario = "Assinatura digital inválida.";
                    this.paraOperador = "Assinatura digital inválida.";
                    break;
                case IdsRN.FalhaAcessoBje: //903
                    this.paraUsuario = string.Format("Erro ao acessar BJE para validação da assinatura. Rotina externa: {0}. Falha: {1}.", argumentos[0], argumentos[1]);
                    this.paraOperador = string.Format("Erro ao acessar BJE para validação da assinatura. Rotina externa: {0}. Falha: {1}.", argumentos[0], argumentos[1]);
                    break;
                case IdsRN.AssinaturaDigitalFalha: //904
                    this.identificador = "904";
                    this.paraUsuario = string.Format("{0}", argumentos[0]);
                    this.paraOperador = string.Format("{0}", argumentos[0]);
                    break;
                case IdsRN.AssinaturaDigitalFalhaBvk: //905
                    this.identificador = "905";
                    this.paraUsuario = "Erro ao comunicar cliente via BVK.";
                    this.paraOperador = "Erro ao comunicar cliente via BVK.";
                    break;
                case IdsRN.FalhaCnpjNomeCliente: //935
                    this.paraUsuario = "Não foi possível obter o nome do cliente!";
                    this.paraOperador = "Não foi possível obter o nome do cliente. CNPJ incorreto. " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaPoliticaCreditoInvalida: //936
                    this.paraUsuario = "Este cliente está enquadrado em um perfil/risco cuja política de crédito não está válida.\n" +
                         "Para poder efetuar a concessão deste cliente é necessário entrar em contato com a Unidade de Operacionalidade de Crédito, para que seja REVISADA A POLÍTICA definida para o PERFIL = " + argumentos[0] + " e RISCO = " + argumentos[1] + ".\n" +
                         "E aguardar o retorno da mesma.";
                    this.paraOperador = "Não foi possível obter o nome do cliente. CNPJ incorreto. " + argumentos[0];
                    this.identificador = StringEnum(regraNegocio);
                    break;
                case IdsRN.FalhaProcessoEmAndamento: //937
                    this.paraUsuario = " Já existe processo em andamento";
                    this.paraOperador = this.paraUsuario;
                    this.identificador = StringEnum(regraNegocio);
                    break;
                default:
                    this.paraUsuario = "Código de Retorno Desconhecido! [" + StringEnum(regraNegocio) + "].";
                    this.paraOperador = "Código de Retorno Desconhecido! [" + StringEnum(regraNegocio) + "].";
                    this.identificador = StringEnum(regraNegocio);
                    break;
            }
        }

        /// <summary>Retorna a mensagem</summary>
        /// <param name="regraNegocio">codigo da regra de mensagens</param>
        /// <returns>identificador da regra de mensagens</returns>
        public static String StringEnum(IdsRN regraNegocio)
        {
            return ((int)regraNegocio).ToString();
        }

        #region REGRAS MENSAGENS
        /// <summary>Códigos possíveis de mensagens</summary>
        public enum IdsRN
        {
            /// <summary>Sua consulta selecionou um número excessivo de registros. Favor alterar o filtro e tentar novamente</summary>
            RestrinjaFiltroBYA = 89,

            /// <summary>Validação de Registro não Encontrado</summary>
            RegNaoEncontrado = 90,

            /// <summary>Validação de Registro não Encontrado para o Filtro fornecido</summary>
            FiltroNaoEncontrado = 91,

            /// <summary>Validação de Registro com vários registros retornados</summary>
            FiltroVariosRegistros = 92,

            /// <summary>Validação de Registro utilizado por outro Usuário</summary>
            UltAtualizacao = 93,

            /// <summary>Validação de Registro já Cadastrado</summary>
            RegJaCadastrado = 95,

            /// <summary>já está cadastrado para a Política</summary>
            RegJaCadastradoProdCredito = 96,

            /// <summary>Restrinja o filtro informado devido ao grande número de registros na tabela [xxxxxxxxx].</summary>
            RestrinjaFiltro = 97,

            /// <summary>Validação de Campos Alfanuméricos</summary>
            RnGer103Att = 98,

            /// <summary>Validação de Campos Obrigatórios</summary>
            RnGer101Att = 99,

            /// <summary>Validação de Campos Numéricos</summary>
            RnGer102Att = 102,

            /// <summary>Validação de Campos que devem ter conteúdo S ou N</summary>
            RnGer104Att = 104,

            /// <summary>Validação de Datas</summary>
            RnGer105Att = 105,

            /// <summary>Erro excluindo dados de PARECER_PROPOSTA</summary>
            ExclusaoParecerProposta = 106,

            /// <summary>Erro incluindo dados de PARECER_PROPOSTA</summary>
            InclusaoParecerProposta = 107,

            /// <summary>Erro excluindo VOTO</summary>
            ExclusaoVoto = 108,

            /// <summary>Validação de Campos Alfabéticos</summary>
            RnGer106Att = 109,

            /// <summary>Validação de Datas - Verifica se a Final é maior ou igual a Inicial</summary>
            RnGer107Att = 110,

            /// <summary>Final do Fluxo de Deferimento</summary>
            FimFluxoDeferimento = 111,

            /// <summary>Fluxo de Deferimento Inexistente para Tipo Pessoa / Código de Alçada Real informados</summary>
            FluxoDeferimentoInexistente = 112,

            /// <summary>O cliente possui uma Solicitação de TAXA ESPECIAL em andamento no sistema BLU.</summary>
            ConcessaoCanceladaTaxaEspecial = 113,

            /// <summary>Fluxo de Deferimento Inexistente para Tipo Pessoa / Código de Alçada Real informados</summary>
            ChaveEstrangeiraReferenciada = 114,

            /// <summary>"Falha ao acesso da Rotina de Limites Contratados (BLESLCK). Problema de Comunicação com o programa. Código de Retorno PXU.</summary>
            FalhaAcessoBleslck = 115,

            /// <summary>Falha da Rotina de Limites Contratados (BLESLCK). Problema de Comunicação com o programa. Código de Retorno Usr.</summary>
            FalhaComunicacaoBleslck = 116,

            /// <summary>Falha da Rotina de Limites Contratados (BLESLCK). Retornos da Rotina: RETCODE=XX, SQLCODE=XXXX, MSG=XXXXXXXXXXX, SQLERRM=XXXXXXXX</summary>
            RetornosBleslck = 117,

            /// <summary>Não foram recebidas informações obrigatórias para gravação da proposta. Tabela: XXXXXXXXXXX</summary>
            GravacaoProposta = 118,

            /// <summary>Falha na execução da consulta ao BRMSCLXN.</summary>
            FalhaBrmsclxn = 119,

            /// <summary>Falha ao acessar Componente Externo.</summary>
            FalhaComponenteExterno = 120,

            /// <summary>Falha ao acessar Componente MM3.</summary>
            FalhaComponenteMm3 = 121,

            /// <summary>CPF/CNPJ informado possui Pendências de Cadastro.</summary>
            PendenciasCadastroCpfcnpj = 122,

            /// <summary>Erro ao acessar os dados de Negociação para Banrisul Giro.</summary>
            ErroAcessoBanrigiro = 123,

            /// <summary>Erro ao executar a Contratação de Banrisul Giro.</summary>
            ErroContratacaoBanrigiro = 124,

            /// <summary>Falha ao Carregar os Pacotes de Tarifas da TEB.</summary>
            FalhaPacoteTarifa = 125,

            /// <summary>Falha ao Obter o Plano Atual do Cliente.</summary>
            FalhaPlanoAtual = 126,

            /// <summary>Falha ao Obter a Partição da Agência do BTF.</summary>
            FalhaParticaoAgencia = 127,

            /// <summary>Falha ao Alterar o Pacote de Tarifas da TEB. Método BTFS15VW_ALTERAR_PLANOS_EXT.</summary>
            AlterarPacoteTarifa = 128,

            /// <summary>Falha ao Acionar a Rotina de Regras (BYASREK).</summary>
            FalhaByasrek = 129,

            /// <summary>Problemas ao obter a categoria da agência do componente BLESM3XN_OBTER_AGENCIA.</summary>
            FalhaCategoriaAgencia = 130,

            /// <summary>Erro ao tentar obter o a ALÇADA do DEFERIMENTO. Rotina Chamada: BYASREK via PXUSMRXX.</summary>
            FalhaConcessaoCanceladaAlcadaDeferimento = 131,

            /// <summary>Mensagem para impressão/re-impressão do contrato.</summary>
            EmissaoTermo = 132,

            /// <summary>Mensagem de consulta a cliente especial da rotina BMIS06VW.</summary>
            FalhaConsultaClienteEspecial = 133,

            /// <summary>Mensagem de cliente não classificado como especial.</summary>
            ClienteNaoEspecial = 134,

            /// <summary>Erro ao tentar carregar taxas BTP.</summary>
            FalhaCarregarTaxasBtp = 135,

            /// <summary>Mensagem de extracontabil escolhido não permitido.</summary>
            ExtracontabilNaoPermitido = 136,

            /// <summary>Erro ao tentar consultar BYA. Erro retornado do BYA MM3.</summary>
            FalhaConsultarBya = 137,

            /// <summary>Falha ao Obter o Limite Contratado no Cheque.</summary>
            FalhaObterLimContratado = 138,

            /// <summary>Troca de alçada não permitida pois a proposta não encontra-se na etapa de votação do comitê decisório. Tente novamente quando a proposta estiver na situação 'Em Votação na Alçada do Deferimento'.</summary>
            TrocaAlcadaComiteDecisorio = 139,

            /// <summary>Falha na chamada da PXUOSDXW para calcular data de vencimento na gravação da garantia. </summary>
            FalhaPxuosdxw = 140,

            /// <summary>Falha ao Obter Taxas BTP para os seguintes filtros informados:</summary>
            FalhaObterTaxasBtp = 141,

            /// <summary>Falha ao acessar Componente MM3.</summary>
            FalhaGerenciaProcesso = 142,

            /// <summary>Erro ao Consultar BBH. Motivo={0}</summary>
            FalhaConsultarBbh = 143,

            /// <summary>"Processo interrompido devido aos dados de contrato estarem divergentes. CSS_BLE='{0}', CSS_BCG='{1}'";</summary>
            FalhaRegistrarBcg = 144,

            /// <summary>"Conforme política de crédito, o valor de R$ {0} a deferir do {1} está {2} do que o valor {3} do produto: R$ {4}.</summary>
            PoliticaLimitesNaoConfere = 145,

            /// <summary>"Verificar o valor informado do produto {0}. O mesmo deve ser múltiplo de DEZ e os centavos igual a ZERO.</summary>
            ValorInteiroMultipoDez = 150,

            /// <summary>"{0} - REGISTRO NÃO PERMITIDO, {1} Excedidos para BEL</summary>
            ValidaSaldoProdutos = 151,

            /// <summary>"PROPOSTA PENDENTE DE ASSINATURA VIA BANRISUL DIGITAL Código Assinatura {0} para o Cliente {1}.|Contate o cliente e peça que assine no Banrisul Digital.|Ou,|Desejando cancelar a confirmação da CONCESSAO PF COM ASSINATURA DIGITAL e emitir o documento para o cliente assinar fisicamente, acesse Consultas PF > Limites Contratados PF e clique em Imprimir Proposta/Contrato.|{2}</summary>
            ValidaAssinaturaApp = 152,

            /// <summary>Não foi encontrado o pedido {0} para realizar a Comunicação Batch.</summary>
            ComunicacaoBatchVersaoInexistente = 160,

            /// <summary>Não foi encontrado o pedido {0} para realizar a Comunicação Batch.</summary>
            ComunicacaoBatchPedidoInexistente = 161,

            /// <summary>Falha ao carregar XML de entrada: Msg={0}, CodRet={1}.</summary>
            ComunicacaoBatchXmlInexistente = 162,

            /// <summary>Erro na comunicação com Batch: Msg={0}, CodRet={1}.</summary>
            ComunicacaoBatchException = 163,

            /// <summary>"Concessão Cancelada. Motivo={0}, CodREt={1}, Ponto={2}, Ponto={3}, Origem={4}.</summary>
            ConcessaoBleCancelar = 164,

            /// <summary>"Falha ao iniciar concessão. Motivo={0}, CodREt={1}, Ponto={2}, Ponto={3}, Origem={4}.</summary>
            ConcessaoBleFalha = 165,

            /// <summary>Cliente Possui Contratado fora da atual política. </summary>
            ClientePossuiContratado = 200,

            /// <summary>Erro ao Alterar o Cheque Especial. Erro retornado do BYA MM3. </summary>
            AlterarChequeEspecial = 210,

            /// <summary>Erro ao alterar o Limite do Cheque Especial. Erro retornado do BYA MM3.</summary>
            AlterarLimiteChequeEspecial = 211,

            /// <summary>Erro ao a Data de Vencimento do Cheque Especial. Erro retornado do BYA MM3.</summary>
            AlterarDtvencChequeEspecial = 212,

            /// <summary>Erro ao alterar o Extra-Contábil do Cheque Especial. Erro retornado do BYA MM3.</summary>
            AlterarExtracontabilChequeEsp = 213,

            /// <summary>Valor informado acima do solicitaddo.</summary>
            ValorAcimaSolicitado = 214,

            /// <summary>Percentual CDI abaixo do padrão.</summary>
            PercCdiAbaixo = 215,

            /// <summary>Percentual CDI acima do máximo.</summary>
            PercCdiAcima = 216,

            /// <summary>Erro no dia de vencimento do Banrigiro.</summary>
            VctoBanrigiro = 217,

            /// <summary>Tamanho do campo informado maior que o definido na base.</summary>
            ErroTamanho = 218,

            /// <summary>Erro ao tentar consultar BDY. Erro retornado do BDY MM3.</summary>
            FalhaConsultarBdy = 219,

            /// <summary>Erro ao tentar calcular o NC do Líder através da PXU.</summary>
            FalhaCalculoNcLider = 220,

            /// <summary>Erro ao obter a descrição da situação da Proposta.</summary>
            FalhaObterSituacaoProposta = 221,

            /// <summary>Erro ao tentar carregar dados da proposta anterior.</summary>
            FalhaListarProdPropostaAnterior = 222,

            /// <summary>Erro ao tentar carregar dados da proposta atual.</summary>
            FalhaListarProdPropostaAtual = 223,

            /// <summary>Erro ao tentar obter nome do Líder.</summary>
            FalhaObterNomeLider = 224,

            /// <summary>CPF/CNPJ do Cônjuge possui Pendências de Cadastro.</summary>
            PendenciasCadastroCpfcnpjConjuge = 225,

            /// <summary>Erro ao tentar incluir cheque com prazo igual ou inferio a zero.</summary>
            PrzCheque = 226,

            /// <summary>Erro ao tentar gravar deferimento sem todas informações obrigratórias.</summary>
            GravaDeferimento = 227,

            /// <summary>Erro ao tentar gravar deferimento sem todas informações obrigratórias.</summary>
            RetornoGerenciaDeferimento = 228,

            /// <summary>Mensagem de campo obrigatório utilizada nos métodos PreparaExecucao e ExecutaProcesso do BLESEYXN.</summary>
            CampoObrigatorio = 229,

            /// <summary>Mensagem de erro de comunicação utilizada nos métodos PreparaExecucao e ExecutaProcesso do BLESEYXN.</summary>
            ErroComunicacaoByaspekByasepk = 230,

            /// <summary>Mensagem de retorno usuário diferente de 00 utilizada nos métodos PreparaExecucao e ExecutaProcesso do BLESEYXN.</summary>
            ErroRetUsuarioByaspekByasepk = 231,

            /// <summary>Mensagem de retcode diferente de 00 utilizada nos métodos PreparaExecucao e ExecutaProcesso do BLESEYXN.</summary>
            ErroRetCodeByaspekByasepk = 232,

            /// <summary>Erro ao tentar obter a descrição da Alçada.</summary>
            FalhaObterDescrAlcada = 233,

            /// <summary>Falha na troca de etapa deferimento para novo tipo de comitê.</summary>
            FalhaTrocaEtapa = 235,

            /// <summary>Falha na exclusão do parecer / voto da proposta.</summary>
            FalhaExclusaoParecer = 236,

            /// <summary>Falha na obtenção da lista de votantes da alçada.</summary>
            FalhaObtencaoLista = 237,

            /// <summary>Falha na atualização da alçada real.</summary>
            FalhaAtualizacaoAlcada = 238,

            /// <summary>Falha obtenção último registro da BLE.ETAPA_DEFERIMENTO.</summary>
            FalhaObtencaoRegistro = 239,

            /// <summary>Falha na exclusão do último registro da BLE.ETAPA_DEFERIMENTO.</summary>
            FalhaExclusaoRegistro = 240,

            /// <summary>Falha na definição do último registro da BLE.ETAPA_DEFERIMENTO.</summary>
            FalhaDefinicaoRegistro = 241,

            /// <summary>Mensagem quando retorno do BRM (SistOrigCalc) for branco.</summary>
            RetornoBrmSistOrigCalc = 242,

            /// <summary>Erro ao tentar obter acessar rotina MM3.</summary>
            FalhaAcessoRotina = 243,

            /// <summary>Proposta enviada para registro de Parecer.</summary>
            EnviaRegParaParecer = 244,

            /// <summary>Parecer já registrado.</summary>
            ParecerJaRegistrado = 245,

            /// <summary>Não pode haver mais de um deferidor por Alçada com poder de voto minerva.</summary>
            VotoMinerva = 246,

            /// <summary>Comitê deve ter, no mínimo, {0} deferidores presentes por alçada.</summary>
            QtdDeferidoresPorAlcada = 247,

            /// <summary>Atenção: A alteração será efetuada, porém o deferidor possui ......</summary>
            DeferPossuiPropPendenteAlt = 248,

            /// <summary>O Deferidor {0} da Alçada {1} não pode ser excluído porque....</summary>
            DeferPossuiPropPendenteExc = 249,

            /// <summary>Código do Deferidor Inválido.</summary>
            CodigoDeferidorInvalido = 250,

            /// <summary>Deferidor não associado à Alçada Informada.</summary>
            DeferNaoAssociadoAlcada = 251,

            /// <summary>Deferidor não associado à Alçada Informada.</summary>
            ReimpressaoTermoProdutoEncerrado = 252,

            /// <summary>Política de Crédito não cadastrada no BLE para o produto={0}, perfil={1} e risco = {2}. Entrar em contato com a Unidade de Crédito. </summary>
            PoliticaDeCreditoParaProduto = 253,

            /// <summary>Conta não encontrada no BCC.</summary>
            SemContaBCC = 254,

            /// <summary>Processo não permitido. Motivo: {0}.</summary>
            ProcessoNaoPermitido = 255,

            /// <summary>Processo com problema de ambiente. Motivo: {0}.</summary>
            ProcessoInconsistente = 256,

            /// <summary>Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de envio p/registro.\nEntre na transação Acompanhamento de Processos de Crédito PF e reative a proposta por lá.</summary>
            BwaFinalizarDeferimentoPFInconsistente = 257,

            /// <summary>Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de envio p/registro.\nEntre na transação Acompanhamento de Processos de Crédito PF e reative a proposta por lá.</summary>
            FalhaEnvioEmail = 258,

            /// <summary>Não é possível reenviar proposta via Sistema de Deferimento.\nMotivo: Limites autorizados pendentes de assinatura pelo cliente no Banrisul Digital.</summary>
            BwaFinalizarDeferimentoPFAssinaturaApp = 259,

            /// <summary>Proposta assinada digitalmente sem PROTOCOLO IP DE ASSINATURA.</summary>
            BjpProtocoloAssinatura = 260,

            /// <summary>Proposta de REDUÇÃO de limite com comunicação ao cliente por meio de MODAL ou SMS.</summary>
            BjpReducaoMassificada = 261,

            /// <summary>Retorna mensagem de falha.</summary>
            RetornarFalhaMensagem = 262,

            /// <summary>Falha na chamada da rotina {0}. CODRET={1}. MSG={2}.</summary>
            FalhaChamadaRotina = 300,

            ///<summary>Não foi possível obter o Saldo da Conta. Motivo={2}.\n\nROTINA={0}. RET={1}.</summary>
            FalhaSaldoBQI = 301,

            ///<summary>Não existe proposta para a chave ID_PROPOSTA_BLE na foi informada.</summary>
            IdPropostaBleNenhumRegistro = 302,

            ///<summary>Chave ID_PROPOSTA_BLE não possui 22 caracteres.</summary>
            IdPropostaBleTamanho = 303,

            /// <summary>"Não Existe Política de Tipos de Produto de Crédito - CodRet=600</summary>  
            PoliticaTpprodcredInexistente = 600,

            /// <summary>Política de Tipos de Produto de Crédito Não está Disponibilizada para Uso - CodRet=610</summary>  
            PoliticaTpprodcredIndisponivel = 610,

            /// <summary>Não Existe Política de Produto de Crédito. Entre em contato com DEOCRE - CodRet=620.</summary>
            PoliticaProdcredInexistente = 620,

            /// <summary>Política de Produtos de Crédito Não está Disponibilizada para Uso - CodRet=630</summary>
            PoliticaProdcredIndisponivel = 630,

            /// <summary>Tipos de Produto de Crédito não foram Priorizados - CodRet=640</summary>
            ProdutosNaoPriorizados = 640,

            /// <summary>Produto não Encontrado na Tabela de Produtos de Crédito - BIB. Código de Produto = {0} - CodRet=650</summary>
            ProdutoCreditoNaoEncontrado = 650,

            /// <summary>CPF ou CNPJ inválido</summary>
            CpfCnpjInvalido = 660,

            /// <summary>Para selecionar o campo Exige Parecer é necessário que exista algum Deferidor cadastrado para a alçada!</summary>
            CampoExigeParecer = 670,

            /// <summary>Número de contrato não foi gerado para a proposta</summary>
            NumContratoNaoGerado = 680,

            /// <summary>Possui mais de uma proposta ativa</summary>
            MaisDeUmaPropAtiva = 690,

            /// <summary>Nenhuma proposta ativa</summary>
            NenhumaPropostaAtiva = 691,

            /// <summary>Existem mais de uma proposta ATIVA para o cliente {0}</summary>
            VariasPropostaAtiva = 692,

            /// <summary>Valida tamanho do campo de entrada</summary>
            ValidaTamanhoCampo = 710,

            /// <summary>Mostra todos erros ocorridos na Calculadora com uma Mensagem antes.</summary>
            CalculadoraLimites = 720,

            /// <summary>Não foi possível efetuar a simulação do valor PMT - BPV. CodRet={0}. Motivo={1}.</summary>
            FalhaConsultarPmt = 820,

            /// <summary>Cliente CPF {0}, Perfil {1}, Risco {2} sem política de crédito. Contate a chave Credito Gestao Limites por e-mail.</summary>
            FalhaBrmPolitica = 833,

            /// <summary>Cliente possui ocorrência(s) restritiva(s) para concessão do Mix de Produtos:{0}.</summary>
            FalhaBrmRestricoes = 836,

            /// <summary>Ficha cadastral não atualizada e/ou liberada. Providencie regularização antes da concessão.</summary>
            FalhaBrmCadastro = 897,

            /// <summary>Cliente possui Impedimento(s)/Restrição(ões). Vide o Portal Banrisul > Crédito > Consulta Cálculo de Risco.</summary>
            FalhaBrmImpedimento = 898,

            /// <summary>Tente novamente. Caso o problema persista, contate a chave Credito Gestao Limites por e-mail.</summary>
            FalhaBrmAmbiente = 899,

            /// <summary>Falha ao carregar Produtos de Crédito - BIB </summary>
            FalhaCargaProdutos = 900,

            /// <summary>Falha ao obter a Conta Bib {0} na tabela BLU.CONTA.</summary>
            FalhaBluConta = 901,

            /// <summary>Assinatura digital inválida.</summary>
            AssinaturaDigitalInvalida = 902,

            /// <summary>Erro ao acessar BJE para validação da assinatura. Rotina externa: {0}. Falha: {1}.</summary>
            FalhaAcessoBje = 903,

            /// <summary>{0} [Mensagem genérica. CodRet=904].</summary>
            AssinaturaDigitalFalha = 904,

            /// <summary>Erro ao comunicar cliente via BVK.</summary>
            AssinaturaDigitalFalhaBvk = 905,

            /// <summary>Erro ao tentar obter nome de cliente, devido a CNPJ errado. Erro retornado da BLESM3XN_NOME_CLIENTE.</summary>
            FalhaCnpjNomeCliente = 935,

            /// <summary>Este cliente está enquadrado em um perfil/risco cuja política de crédito não está válida..</summary>
            FalhaPoliticaCreditoInvalida = 936,

            /// Já existe processo em andamento
            FalhaProcessoEmAndamento = 937,

        }
        #endregion
        #endregion
    }
}