/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/bleqplxn_ProdutoLimNegoc/pgm/Bleqplxn_ProdutoLimNegoc.cs $
* Revisao        - $Revision: 15917 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.BD;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace Bergs.Ble.Bleqplxn
{
    /// <summary>Classe que possui os métodos de manipulação de dados da tabela PRODUTO_LIM_NEGOC da base de dados BLE.</summary>
    public class ProdutoLimNegoc : AplicacaoDados
    {
        // Diagnostico limitado a Listar; nao altera tipos/tamanhos dos parametros.
        private List<String> diagnosticoParametrosListar;
        private String correlacaoDiagnosticoListar;
        #region MÉTODOS PÚBLICOS
        /// <summary>Método alterar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<Int32> Alterar(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Int32 registrosAfetados;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("UPDATE BLE.PRODUTO_LIM_NEGOC");
                //Monta campos que serão modificados
                this.MontarSet(toProdutoLimNegoc);
                //Filtra a alteração pelas chaves da tabela
                this.MontarWhereChaves(toProdutoLimNegoc, String.Empty);
                //Filtra a alteração pelo campo de controle de acessos concorrentes
                this.Sql.MontarCampoWhere("ULT_ATUALIZACAO", toProdutoLimNegoc.UltAtualizacao);

                //Executa o comando
                registrosAfetados = this.AlterarDados();
                if (registrosAfetados == 0)
                {
                    return this.Infra.RetornarFalha<Int32>(new ConcorrenciaMensagem());
                }

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método alterar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<Int32> AlterarProdutos(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Int32 registrosAfetados;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("UPDATE BLE.PRODUTO_LIM_NEGOC");
                //Monta campos que serão modificados
                this.MontarSet(toProdutoLimNegoc);
                //Filtra a alteração pelas chaves da tabela
                this.MontarWhereChaves(toProdutoLimNegoc, String.Empty);
                //Filtra a alteração pelo campo de controle de acessos concorrentes
                this.Sql.MontarCampoWhere("ULT_ATUALIZACAO", toProdutoLimNegoc.UltAtualizacao);
                this.Sql.Comando.Append(" AND SIT_PRODUTO <> 'N'");

                //Executa o comando
                registrosAfetados = this.AlterarMultiplosDados();
                if (registrosAfetados == 0)
                {
                    return this.Infra.RetornarFalha<Int32>(new ConcorrenciaMensagem());
                }

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método contar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<Int64> Contar(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Int64 quantidadeRegistros;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT COUNT(*) FROM BLE.PRODUTO_LIM_NEGOC");
                //Filtra consulta pelos dados informados no TO
                this.MontarWhere(toProdutoLimNegoc, String.Empty);

                //Executa o comando
                quantidadeRegistros = this.ContarDados();

                return this.Infra.RetornarSucesso(quantidadeRegistros);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int64>(ex);
            }
        }

        /// <summary>Método contar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<Int64> ContarContratosEncerrados(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Int64 quantidadeRegistros;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT COUNT(DISTINCT DTHR_NEGOCIACAO_LG) FROM BLE.PRODUTO_LIM_NEGOC ");

                //Filtra consulta pelos dados informados no TO
                this.MontarWhere(toProdutoLimNegoc, String.Empty);

                this.Sql.Comando.Append("AND DT_ENCERRAMENTO IS NOT NULL ");
                this.Sql.Comando.Append("AND SIT_PRODUTO <> 'R' ");
                this.Sql.Comando.Append("AND SIT_PRODUTO <> 'X' ");

                //Executa o comando
                quantidadeRegistros = this.ContarDados();

                return this.Infra.RetornarSucesso(quantidadeRegistros);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int64>(ex);
            }
        }

        /// <summary>Método excluir referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<Int32> Excluir(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Int32 registrosAfetados;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("DELETE FROM BLE.PRODUTO_LIM_NEGOC");
                //Filtra a exclusão pelas chaves da tabela
                this.MontarWhereChaves(toProdutoLimNegoc, String.Empty);
                //Filtra a exclusão pelo campo de controle de acessos concorrentes
                this.Sql.MontarCampoWhere("ULT_ATUALIZACAO", toProdutoLimNegoc.UltAtualizacao);

                //Executa o comando
                registrosAfetados = this.ExcluirDados();
                if (registrosAfetados == 0)
                {
                    return this.Infra.RetornarFalha<Int32>(new ConcorrenciaMensagem());
                }

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método incluir referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<Int32> Incluir(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Int32 registrosAfetados;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Sql.Temporario.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("INSERT INTO BLE.PRODUTO_LIM_NEGOC (");
                //Monta campos que serão inseridos
                this.MontarInsert(toProdutoLimNegoc);

                //Une os buffers de montagem do comando
                this.Sql.Comando.Append(") VALUES (");
                this.Sql.Comando.Append(this.Sql.Temporario.ToString());

                this.Sql.Comando.Append(")");

                //Executa o comando
                registrosAfetados = this.IncluirDados();

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método listar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<List<TOProdutoLimNegoc>> Listar(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            this.diagnosticoParametrosListar = new List<String>();
            this.correlacaoDiagnosticoListar = Guid.NewGuid().ToString("N");
            String etapaDiagnostico = "MontarConsulta";
            try
            {
                List<TOProdutoLimNegoc> dados;
                TOProdutoLimNegoc toRetorno;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT ");
                this.Sql.Comando.Append("PLN.NUM_CLIENTE, ");
                this.Sql.Comando.Append("PLN.NUM2_CLIENTE, ");
                this.Sql.Comando.Append("PLN.TIPO_PESSOA, ");
                this.Sql.Comando.Append("PLN.DTHR_NEGOCIACAO_LG, ");
                this.Sql.Comando.Append("PLN.TIPO_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.COD_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.LIMITE_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.PERC_UTILIZ_DISTR, ");
                this.Sql.Comando.Append("PLN.SIT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.IND_STATUS_BYA, ");
                this.Sql.Comando.Append("PLN.ULT_ATUALIZACAO, ");
                this.Sql.Comando.Append("PLN.LIMITE_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.LIMITE_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.TAXA_NEGOC, ");
                this.Sql.Comando.Append("PLN.PERC_AMORT_NEGOC, ");
                this.Sql.Comando.Append("PLN.PRAZO_NEGOC, ");
                this.Sql.Comando.Append("PLN.UNIDADE_NEGOC, ");
                this.Sql.Comando.Append("PLN.VLR_NEGOCIADO, ");
                this.Sql.Comando.Append("PLN.VLR_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.VLR_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.DT_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.COD_OPERADOR_ENC, ");
                this.Sql.Comando.Append("PLN.COD_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.ECT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.DIA_VCTO, ");
                this.Sql.Comando.Append("PLN.COD_PLANO_TARIFA, ");
                this.Sql.Comando.Append("PLN.COD_LG, ");
                this.Sql.Comando.Append("PLN.VLR_REGISTRADO, ");
                this.Sql.Comando.Append("PLN.VLR_UTILIZADO, ");
                this.Sql.Comando.Append("PLN.IND_LIMITE_CANAL, ");
                this.Sql.Comando.Append("PLN.IND_VALOR_BPV, ");
                this.Sql.Comando.Append("PLN.IND_AUTORIZA_BXF, ");
                this.Sql.Comando.Append("PLN.IND_VALIDA_SALDO, ");

                // DTHR_NEGOCIACAO_LG no formato string porque tem escopo transacional com atomicidade MM3 e a infra perde os milissegundos dos campos DATETIME
                this.Sql.Comando.Append("CHAR(PLN.DTHR_NEGOCIACAO_LG) AS DTHR_NEGOCIACAO, ");
                // ULT_ATUALIZACAO no formato string porque tem escopo transacional com atomicidade MM3 e a infra perde os milissegundos dos campos DATETIME
                this.Sql.Comando.Append("CHAR(PLN.ULT_ATUALIZACAO) AS DTHR_ULT_ATUALIZACAO ");

                this.Sql.Comando.Append("FROM BLE.PRODUTO_LIM_NEGOC PLN");

                //Filtra consulta pelos dados informados no TO
                this.MontarWhere(toProdutoLimNegoc, "PLN.");

                etapaDiagnostico = "ExecutarConsulta";
                this.LogarDiagnosticoListar(etapaDiagnostico,
                    "Paginacao=" + (toPaginacao == null ? "SemPaginacao" : "ComPaginacao"));
                dados = new List<TOProdutoLimNegoc>();

                if (toPaginacao == null)
                {
                    //Executa o comando sem utilizar paginação
                    using (ListaConectada listaConectada = this.ListarDados())
                    {
                        etapaDiagnostico = "LerRetornoConectado";
                        //Cria TO para cada tupla retornada
                        while (listaConectada.Ler())
                        {
                            toRetorno = new TOProdutoLimNegoc();
                            toRetorno.PopularRetorno(listaConectada.LinhaAtual);
                            dados.Add(toRetorno);
                        }
                    }
                }
                else
                {
                    //Executa o comando utilizando paginação
                    ListaDesconectada listaDesconectada = this.ListarDados(toPaginacao);

                    etapaDiagnostico = "PopularRetornoDesconectado";
                    //Cria TO para cada tupla retornada
                    foreach (Linha linha in listaDesconectada.Linhas)
                    {
                        toRetorno = new TOProdutoLimNegoc();
                        toRetorno.PopularRetorno(linha);
                        dados.Add(toRetorno);
                    }
                }

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                this.LogarDiagnosticoListar(etapaDiagnostico, ex.ToString());
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
            finally
            {
                this.diagnosticoParametrosListar = null;
                this.correlacaoDiagnosticoListar = null;
            }
        }

        /// <summary>Método listar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<List<TOProdutoLimNegoc>> ListarContratosEncerrados(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {
                List<TOProdutoLimNegoc> dados;
                TOProdutoLimNegoc toRetorno;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT DISTINCT ");
                this.Sql.Comando.Append("DTHR_NEGOCIACAO_LG, ");
                this.Sql.Comando.Append("SIT_PRODUTO ");
                this.Sql.Comando.Append("FROM BLE.PRODUTO_LIM_NEGOC ");

                //Filtra consulta pelos dados informados no TO
                this.MontarWhere(toProdutoLimNegoc, String.Empty);

                this.Sql.Comando.Append("AND DT_ENCERRAMENTO IS NOT NULL ");
                this.Sql.Comando.Append("AND SIT_PRODUTO <> 'R' ");
                this.Sql.Comando.Append("AND SIT_PRODUTO <> 'X' ");
                this.Sql.Comando.Append("ORDER BY DTHR_NEGOCIACAO_LG DESC");

                dados = new List<TOProdutoLimNegoc>();

                if (toPaginacao == null)
                {
                    //Executa o comando sem utilizar paginação
                    using (ListaConectada listaConectada = this.ListarDados())
                    {
                        //Cria TO para cada tupla retornada
                        while (listaConectada.Ler())
                        {
                            toRetorno = new TOProdutoLimNegoc();
                            toRetorno.PopularRetorno(listaConectada.LinhaAtual);
                            dados.Add(toRetorno);
                        }
                    }
                }
                else
                {
                    //Executa o comando utilizando paginação
                    ListaDesconectada listaDesconectada = this.ListarDados(toPaginacao);

                    //Cria TO para cada tupla retornada
                    foreach (Linha linha in listaDesconectada.Linhas)
                    {
                        toRetorno = new TOProdutoLimNegoc();
                        toRetorno.PopularRetorno(linha);
                        dados.Add(toRetorno);
                    }
                }

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Método listar referente à tabela PRODUTO_LIM_NEGOC por ORDER BY PRO.COD_LG, TIP.ORDEM_PRIORIDADE, PRO.ORDEM_PRIORIDADE</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<List<TOProdutoLimNegoc>> ListarProdutosPrioridades(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {
                List<TOProdutoLimNegoc> dados;
                TOProdutoLimNegoc toRetorno;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT ");
                this.Sql.Comando.Append("PLN.NUM_CLIENTE, ");
                this.Sql.Comando.Append("PLN.NUM2_CLIENTE, ");
                this.Sql.Comando.Append("PLN.TIPO_PESSOA, ");
                this.Sql.Comando.Append("PLN.DTHR_NEGOCIACAO_LG, ");
                this.Sql.Comando.Append("CHAR(PLN.DTHR_NEGOCIACAO_LG) AS DTHR_NEGOCIACAO, ");
                this.Sql.Comando.Append("PLN.TIPO_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.COD_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.LIMITE_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.PERC_UTILIZ_DISTR, ");
                this.Sql.Comando.Append("PLN.SIT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.IND_STATUS_BYA, ");
                this.Sql.Comando.Append("PLN.ULT_ATUALIZACAO, ");
                this.Sql.Comando.Append("CHAR(PLN.ULT_ATUALIZACAO) AS DTHR_ULT_ATUALIZACAO, ");
                this.Sql.Comando.Append("PLN.LIMITE_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.LIMITE_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.TAXA_NEGOC, ");
                this.Sql.Comando.Append("PLN.PERC_AMORT_NEGOC, ");
                this.Sql.Comando.Append("PLN.PRAZO_NEGOC, ");
                this.Sql.Comando.Append("PLN.UNIDADE_NEGOC, ");
                this.Sql.Comando.Append("PLN.VLR_NEGOCIADO, ");
                this.Sql.Comando.Append("PLN.VLR_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.VLR_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.DT_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.COD_OPERADOR_ENC, ");
                this.Sql.Comando.Append("PLN.COD_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.ECT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.DIA_VCTO, ");
                this.Sql.Comando.Append("PLN.COD_PLANO_TARIFA, ");
                this.Sql.Comando.Append("PLN.COD_LG, ");
                this.Sql.Comando.Append("PLN.VLR_REGISTRADO, ");
                this.Sql.Comando.Append("PLN.VLR_UTILIZADO, ");
                this.Sql.Comando.Append("PLN.IND_LIMITE_CANAL, ");
                this.Sql.Comando.Append("PLN.IND_VALOR_BPV, ");
                this.Sql.Comando.Append("PLN.IND_AUTORIZA_BXF, ");
                this.Sql.Comando.Append("PLN.IND_VALIDA_SALDO ");

                this.Sql.Comando.Append("FROM BLE.PRODUTO_LIM_NEGOC PLN ");

                this.Sql.Comando.Append("JOIN BLE.LIMITE_NEGOCIADO LNE ON LNE.NUM_CLIENTE = PLN.NUM_CLIENTE ");
                this.Sql.Comando.Append("AND LNE.DTHR_NEGOCIACAO_LG = PLN.DTHR_NEGOCIACAO_LG ");

                this.Sql.Comando.Append("JOIN BLE.TP_PROD_CREDITO TIP ON TIP.COD_TP_PERFIL = LNE.COD_TP_PERFIL_MIX ");
                this.Sql.Comando.Append("AND TIP.CLASSIFIC_RISCO = LNE.CLASSIF_RISCO_MIX AND TIP.TIPO_PROD_CRED = PLN.TIPO_PROD_CRED ");
                this.Sql.Comando.Append("AND TIP.COD_CONTA_MAE = LNE.COD_CONTA_MAE ");

                this.Sql.Comando.Append("JOIN BLE.PROD_CREDITO PRO ON PRO.COD_TP_PERFIL = LNE.COD_TP_PERFIL_MIX ");
                this.Sql.Comando.Append("AND PRO.CLASSIFIC_RISCO = LNE.CLASSIF_RISCO_MIX AND PRO.TIPO_PROD_CRED = PLN.TIPO_PROD_CRED ");
                this.Sql.Comando.Append("AND PRO.COD_PROD_CRED = PLN.COD_PROD_CRED ");

                //Filtra consulta pelos dados informados no TO
                this.MontarWhere(toProdutoLimNegoc, "PLN.");

                this.Sql.Comando.Append(" ORDER BY PRO.COD_LG, TIP.ORDEM_PRIORIDADE, PRO.ORDEM_PRIORIDADE");

                GravaLogBle(false, "Bleqplxn_Listar_Produtos_Prioridades", this.Sql.Comando.ToString());

                dados = new List<TOProdutoLimNegoc>();

                if (toPaginacao == null)
                {
                    //Executa o comando sem utilizar paginação
                    using (ListaConectada listaConectada = this.ListarDados())
                    {
                        //Cria TO para cada tupla retornada
                        while (listaConectada.Ler())
                        {
                            toRetorno = new TOProdutoLimNegoc();
                            toRetorno.PopularRetorno(listaConectada.LinhaAtual);
                            dados.Add(toRetorno);
                        }
                    }
                }
                else
                {
                    //Executa o comando utilizando paginação
                    ListaDesconectada listaDesconectada = this.ListarDados(toPaginacao);

                    //Cria TO para cada tupla retornada
                    foreach (Linha linha in listaDesconectada.Linhas)
                    {
                        toRetorno = new TOProdutoLimNegoc();
                        toRetorno.PopularRetorno(linha);
                        dados.Add(toRetorno);
                    }
                }

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Método listar referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<List<TOProdutoLimNegoc>> ListarProdutos(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {
                List<TOProdutoLimNegoc> dados;
                TOProdutoLimNegoc toRetorno;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT ");
                this.Sql.Comando.Append("PLN.NUM_CLIENTE, ");
                this.Sql.Comando.Append("PLN.NUM2_CLIENTE, ");
                this.Sql.Comando.Append("PLN.TIPO_PESSOA, ");
                this.Sql.Comando.Append("PLN.DTHR_NEGOCIACAO_LG, ");
                this.Sql.Comando.Append("CHAR(PLN.DTHR_NEGOCIACAO_LG) AS DTHR_NEGOCIACAO, ");
                this.Sql.Comando.Append("PLN.TIPO_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.COD_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.LIMITE_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.PERC_UTILIZ_DISTR, ");
                this.Sql.Comando.Append("PLN.SIT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.IND_STATUS_BYA, ");
                this.Sql.Comando.Append("PLN.ULT_ATUALIZACAO, ");
                this.Sql.Comando.Append("CHAR(PLN.ULT_ATUALIZACAO) AS DTHR_ULT_ATUALIZACAO, ");
                this.Sql.Comando.Append("PLN.LIMITE_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.LIMITE_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.TAXA_NEGOC, ");
                this.Sql.Comando.Append("PLN.PERC_AMORT_NEGOC, ");
                this.Sql.Comando.Append("PLN.PRAZO_NEGOC, ");
                this.Sql.Comando.Append("PLN.UNIDADE_NEGOC, ");
                this.Sql.Comando.Append("PLN.VLR_NEGOCIADO, ");
                this.Sql.Comando.Append("PLN.VLR_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.VLR_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.DT_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.COD_OPERADOR_ENC, ");
                this.Sql.Comando.Append("PLN.COD_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.ECT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.DIA_VCTO, ");
                this.Sql.Comando.Append("PLN.COD_PLANO_TARIFA, ");
                this.Sql.Comando.Append("PLN.COD_LG, ");
                this.Sql.Comando.Append("PLN.VLR_REGISTRADO, ");
                this.Sql.Comando.Append("PLN.VLR_UTILIZADO, ");
                this.Sql.Comando.Append("PLN.IND_LIMITE_CANAL, ");
                this.Sql.Comando.Append("PLN.IND_VALOR_BPV, ");
                this.Sql.Comando.Append("PLN.IND_AUTORIZA_BXF, ");
                this.Sql.Comando.Append("PLN.IND_VALIDA_SALDO ");

                this.Sql.Comando.Append("FROM BLE.PRODUTO_LIM_NEGOC PLN ");

                //Filtra consulta pelos dados informados no TO
                this.MontarWhere(toProdutoLimNegoc, "PLN.");

                this.Sql.Comando.Append(" ORDER BY PLN.COD_LG, PLN.TIPO_PROD_CRED DESC, PLN.COD_PROD_CRED ");

                dados = new List<TOProdutoLimNegoc>();

                if (toPaginacao == null)
                {
                    //Executa o comando sem utilizar paginação
                    using (ListaConectada listaConectada = this.ListarDados())
                    {
                        //Cria TO para cada tupla retornada
                        while (listaConectada.Ler())
                        {
                            toRetorno = new TOProdutoLimNegoc();
                            toRetorno.PopularRetorno(listaConectada.LinhaAtual);
                            dados.Add(toRetorno);
                        }
                    }
                }
                else
                {
                    //Executa o comando utilizando paginação
                    ListaDesconectada listaDesconectada = this.ListarDados(toPaginacao);

                    //Cria TO para cada tupla retornada
                    foreach (Linha linha in listaDesconectada.Linhas)
                    {
                        toRetorno = new TOProdutoLimNegoc();
                        toRetorno.PopularRetorno(linha);
                        dados.Add(toRetorno);
                    }
                }

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Método obter referente à tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public Retorno<TOProdutoLimNegoc> Obter(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Linha linha;
                TOProdutoLimNegoc dados;

                //Limpa as propriedades utilizadas para a montagem do comando
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                //Inicia montagem do comando
                this.Sql.Comando.Append("SELECT ");
                this.Sql.Comando.Append("PLN.NUM_CLIENTE, ");
                this.Sql.Comando.Append("PLN.NUM2_CLIENTE, ");
                this.Sql.Comando.Append("PLN.TIPO_PESSOA, ");
                this.Sql.Comando.Append("PLN.DTHR_NEGOCIACAO_LG, ");
                this.Sql.Comando.Append("PLN.TIPO_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.COD_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.LIMITE_PROD_CRED, ");
                this.Sql.Comando.Append("PLN.PERC_UTILIZ_DISTR, ");
                this.Sql.Comando.Append("PLN.SIT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.IND_STATUS_BYA, ");
                this.Sql.Comando.Append("PLN.ULT_ATUALIZACAO, ");
                this.Sql.Comando.Append("PLN.LIMITE_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.LIMITE_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.TAXA_NEGOC, ");
                this.Sql.Comando.Append("PLN.PERC_AMORT_NEGOC, ");
                this.Sql.Comando.Append("PLN.PRAZO_NEGOC, ");
                this.Sql.Comando.Append("PLN.UNIDADE_NEGOC, ");
                this.Sql.Comando.Append("PLN.VLR_NEGOCIADO, ");
                this.Sql.Comando.Append("PLN.VLR_DEFERIDO, ");
                this.Sql.Comando.Append("PLN.VLR_CONTRATADO, ");
                this.Sql.Comando.Append("PLN.DT_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.COD_OPERADOR_ENC, ");
                this.Sql.Comando.Append("PLN.COD_ENCERRAMENTO, ");
                this.Sql.Comando.Append("PLN.ECT_PRODUTO, ");
                this.Sql.Comando.Append("PLN.DIA_VCTO, ");
                this.Sql.Comando.Append("PLN.COD_PLANO_TARIFA, ");
                this.Sql.Comando.Append("PLN.COD_LG, ");
                this.Sql.Comando.Append("PLN.VLR_REGISTRADO, ");
                this.Sql.Comando.Append("PLN.VLR_UTILIZADO, ");
                this.Sql.Comando.Append("PLN.IND_LIMITE_CANAL, ");
                this.Sql.Comando.Append("PLN.IND_VALOR_BPV, ");
                this.Sql.Comando.Append("PLN.IND_AUTORIZA_BXF, ");
                this.Sql.Comando.Append("PLN.IND_VALIDA_SALDO ");

                this.Sql.Comando.Append("FROM BLE.PRODUTO_LIM_NEGOC PLN");

                //Filtra consulta pelos dados informados no TO
                this.MontarWhereChaves(toProdutoLimNegoc, "PLN.");

                //Executa o comando
                linha = this.ObterDados();
                if (linha == null)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new RegistroInexistenteMensagem());
                }

                //Cria TO para a tupla retornada
                dados = new TOProdutoLimNegoc();
                dados.PopularRetorno(linha);

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOProdutoLimNegoc>(ex);
            }
        }

        /// <summary>Monta campos para cláusula WHERE.</summary>
        /// <param name="toProdutoLimNegoc">TO contendo os campos.</param>
        /// <param name="alias">Alias da tabela ProdutoLimNegoc.</param>
        private void MontarWhere(TOProdutoLimNegoc toProdutoLimNegoc, String alias)
        {
            //Monta no WHERE todos os campos da tabela que foram informados

            this.MontarWhereChaves(toProdutoLimNegoc, alias);
            this.MontarCampos(this.Sql.MontarCampoWhere, toProdutoLimNegoc, alias);
            this.Sql.MontarCampoWhere("ULT_ATUALIZACAO", toProdutoLimNegoc.UltAtualizacao);
        }

        /// <summary>Monta campos chave para cláusula WHERE.</summary>
        /// <param name="toProdutoLimNegoc">TO contendo os campos.</param>
        /// <param name="alias">Alias da tabela ProdutoLimNegoc.</param>
        private void MontarWhereChaves(TOProdutoLimNegoc toProdutoLimNegoc, String alias)
        {
            //Monta no WHERE todos os campos chave da tabela

            this.MontarCamposChave(this.Sql.MontarCampoWhere, toProdutoLimNegoc, alias);
        }

        /// <summary>Monta campos para cláusula SET.</summary>
        /// <param name="toProdutoLimNegoc">TO contendo os campos.</param>
        private void MontarSet(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            //Monta no SET todos os campos não chave da tabela que foram informados

            this.MontarCampos(this.Sql.MontarCampoSet, toProdutoLimNegoc, String.Empty);
            this.Sql.MontarCampoSet("ULT_ATUALIZACAO");
            this.Sql.Comando.Append("CURRENT_TIMESTAMP");
        }

        /// <summary>Monta campos para cláusula INSERT.</summary>
        /// <param name="toProdutoLimNegoc">TO contendo os campos.</param>
        private void MontarInsert(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            //Monta no INSERT todos os campos da tabela que foram informados

            this.MontarCamposChave(this.Sql.MontarCampoInsert, toProdutoLimNegoc, String.Empty);
            this.MontarCampos(this.Sql.MontarCampoInsert, toProdutoLimNegoc, String.Empty);
            this.Sql.MontarCampoInsert("ULT_ATUALIZACAO");
            this.Sql.Temporario.Append("CURRENT_TIMESTAMP");
        }

        /// <summary>Executa uma ação nos campos chave de um TO.</summary>
        /// <param name="montagem">Ação a ser executada.</param>
        /// <param name="toProdutoLimNegoc">TO alvo das ações.</param>
        /// <param name="alias">Alias da tabela ProdutoLimNegoc.</param>
        private void MontarCamposChave(ConstrutorSql.MontarCampo montagem, TOProdutoLimNegoc toProdutoLimNegoc, String alias)
        {
            //Invoca qualquer comando simples de montagem nos campos chave da tabela

            montagem.Invoke(alias + "NUM_CLIENTE", toProdutoLimNegoc.NumCliente);
            montagem.Invoke(alias + "NUM2_CLIENTE", toProdutoLimNegoc.Num2Cliente);
            montagem.Invoke(alias + "TIPO_PESSOA", toProdutoLimNegoc.TipoPessoa);
            montagem.Invoke(alias + "DTHR_NEGOCIACAO_LG", toProdutoLimNegoc.DthrNegociacaoLg);
            montagem.Invoke(alias + "TIPO_PROD_CRED", toProdutoLimNegoc.TipoProdCred);
            montagem.Invoke(alias + "COD_PROD_CRED", toProdutoLimNegoc.CodProdCred);
        }

        /// <summary>Executa uma ação nos campos não chave de um TO.</summary>
        /// <param name="montagem">Ação a ser executada.</param>
        /// <param name="toProdutoLimNegoc">TO alvo das ações.</param>
        /// <param name="alias">Alias da tabela ProdutoLimNegoc.</param>
        private void MontarCampos(ConstrutorSql.MontarCampo montagem, TOProdutoLimNegoc toProdutoLimNegoc, String alias)
        {
            //Invoca qualquer comando simples de montagem nos campos não chave da tabela, exceto no que faz controle de acessos concorrentes

            montagem.Invoke(alias + "LIMITE_PROD_CRED", toProdutoLimNegoc.LimiteProdCred);
            montagem.Invoke(alias + "PERC_UTILIZ_DISTR", toProdutoLimNegoc.PercUtilizDistr);
            montagem.Invoke(alias + "SIT_PRODUTO", toProdutoLimNegoc.SitProduto);
            montagem.Invoke(alias + "IND_STATUS_BYA", toProdutoLimNegoc.IndStatusBya);
            montagem.Invoke(alias + "LIMITE_DEFERIDO", toProdutoLimNegoc.LimiteDeferido);
            montagem.Invoke(alias + "LIMITE_CONTRATADO", toProdutoLimNegoc.LimiteContratado);
            montagem.Invoke(alias + "TAXA_NEGOC", toProdutoLimNegoc.TaxaNegoc);
            montagem.Invoke(alias + "PERC_AMORT_NEGOC", toProdutoLimNegoc.PercAmortNegoc);
            montagem.Invoke(alias + "PRAZO_NEGOC", toProdutoLimNegoc.PrazoNegoc);
            montagem.Invoke(alias + "UNIDADE_NEGOC", toProdutoLimNegoc.UnidadeNegoc);
            montagem.Invoke(alias + "VLR_NEGOCIADO", toProdutoLimNegoc.VlrNegociado);
            montagem.Invoke(alias + "VLR_DEFERIDO", toProdutoLimNegoc.VlrDeferido);
            montagem.Invoke(alias + "VLR_CONTRATADO", toProdutoLimNegoc.VlrContratado);
            montagem.Invoke(alias + "DT_ENCERRAMENTO", toProdutoLimNegoc.DtEncerramento);
            montagem.Invoke(alias + "COD_OPERADOR_ENC", toProdutoLimNegoc.CodOperadorEnc);
            montagem.Invoke(alias + "COD_ENCERRAMENTO", toProdutoLimNegoc.CodEncerramento);
            montagem.Invoke(alias + "ECT_PRODUTO", toProdutoLimNegoc.EctProduto);
            montagem.Invoke(alias + "DIA_VCTO", toProdutoLimNegoc.DiaVcto);
            montagem.Invoke(alias + "COD_PLANO_TARIFA", toProdutoLimNegoc.CodPlanoTarifa);
            montagem.Invoke(alias + "COD_LG", toProdutoLimNegoc.CodLg);
            montagem.Invoke(alias + "VLR_UTILIZADO", toProdutoLimNegoc.VlrUtilizado);
            montagem.Invoke(alias + "VLR_REGISTRADO", toProdutoLimNegoc.VlrRegistrado);
            montagem.Invoke(alias + "IND_VALOR_BPV", toProdutoLimNegoc.IndValorBpv);
            montagem.Invoke(alias + "IND_AUTORIZA_BXF", toProdutoLimNegoc.IndAutorizaBxf);
            montagem.Invoke(alias + "IND_VALIDA_SALDO", toProdutoLimNegoc.IndValidaSaldo);
        }

        /// <summary>Cria um parâmetro para a instrução SQL.</summary>
        /// <param name="nomeCampo">Nome do campo da tabela.</param>
        /// <param name="conteudo">Valor para o parâmetro.</param>
        /// <returns>Parâmetro recém-criado.</returns>
        protected override Parametro CriarParametro(String nomeCampo, Object conteudo)
        {
            Parametro parametro = new Parametro();
            switch (nomeCampo)
            {
                #region Chaves Primárias
                case "NUM_CLIENTE":
                    parametro.Precision = 4;
                    parametro.Size = 4;
                    parametro.DbType = DbType.Int32;
                    break;
                case "NUM2_CLIENTE":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "TIPO_PESSOA":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "DTHR_NEGOCIACAO_LG":
                    parametro.Precision = 10;
                    parametro.Size = 10;
                    parametro.DbType = DbType.DateTime;
                    break;
                case "TIPO_PROD_CRED":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "COD_PROD_CRED":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                #endregion

                #region Campos Obrigatórios
                case "LIMITE_PROD_CRED":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "PERC_UTILIZ_DISTR":
                    parametro.Precision = 7;
                    parametro.Scale = 2;
                    parametro.Size = 7;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "SIT_PRODUTO":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "IND_STATUS_BYA":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "ULT_ATUALIZACAO":
                    parametro.Precision = 10;
                    parametro.Size = 10;
                    parametro.DbType = DbType.DateTime;
                    break;
                case "LIMITE_DEFERIDO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "LIMITE_CONTRATADO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "VLR_NEGOCIADO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "VLR_DEFERIDO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "VLR_CONTRATADO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "COD_LG":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "VLR_REGISTRADO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                #endregion

                #region Campos Opcionais
                case "TAXA_NEGOC":
                    parametro.Precision = 7;
                    parametro.Scale = 2;
                    parametro.Size = 7;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "PERC_AMORT_NEGOC":
                    parametro.Precision = 7;
                    parametro.Scale = 2;
                    parametro.Size = 7;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "PRAZO_NEGOC":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "UNIDADE_NEGOC":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "DT_ENCERRAMENTO":
                    parametro.Precision = 4;
                    parametro.Size = 4;
                    parametro.DbType = DbType.Date;
                    break;
                case "COD_OPERADOR_ENC":
                    parametro.Precision = 6;
                    parametro.Size = 6;
                    parametro.DbType = DbType.String;
                    break;
                case "COD_ENCERRAMENTO":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "ECT_PRODUTO":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "DIA_VCTO":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "COD_PLANO_TARIFA":
                    parametro.Precision = 4;
                    parametro.Size = 4;
                    parametro.DbType = DbType.Int32;
                    break;
                case "VLR_UTILIZADO":
                    parametro.Precision = 15;
                    parametro.Scale = 2;
                    parametro.Size = 15;
                    parametro.DbType = DbType.Decimal;
                    break;
                case "IND_VALOR_BPV":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "IND_AUTORIZA_BXF":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "IND_VALIDA_SALDO":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
#if DEBUG
                default:
                    //Força um erro em modo debug para alertar o programador caso tenha caido no default
                    //Todo parâmetro deve cair em um case neste switch
                    parametro = null;
                    break;
#endif
                    #endregion
            }
            if (parametro == null)
            {
                throw new InvalidOperationException("CriarParametro: campo sem mapeamento: " + nomeCampo);
            }
            parametro.Direction = ParameterDirection.Input;
            parametro.SourceColumn = nomeCampo;
            parametro.Value = conteudo;

            if (this.diagnosticoParametrosListar != null)
            {
                String texto = conteudo as String;
                String detalhe = "Campo=" + nomeCampo + "; DbType=" + parametro.DbType +
                    "; Size=" + parametro.Size + "; Precision=" + parametro.Precision +
                    "; Scale=" + parametro.Scale + "; TipoCLR=" +
                    (conteudo == null ? "null" : conteudo.GetType().FullName) +
                    "; Nulo=" + (conteudo == null || conteudo == DBNull.Value);
                if (texto != null)
                {
                    detalhe += "; Comprimento=" + texto.Length;
                    if (parametro.Size > 0 && texto.Length > parametro.Size)
                    {
                        detalhe += "; ALERTA=Comprimento maior que Size";
                    }
                }
                this.diagnosticoParametrosListar.Add(detalhe);
            }
            return parametro;
        }

        private void LogarDiagnosticoListar(String etapa, String detalhe)
        {
            String mensagem = "Diagnostico=BLE-DB2-22001-20260909; Correlacao=" +
                this.correlacaoDiagnosticoListar + "; Etapa=" + etapa +
                "; MVID=" + typeof(ProdutoLimNegoc).Module.ModuleVersionId +
                "; SQL=" + this.Sql.Comando.ToString() + "; " + detalhe;
            if (this.diagnosticoParametrosListar != null)
            {
                mensagem += Environment.NewLine + String.Join(Environment.NewLine,
                    this.diagnosticoParametrosListar.ToArray());
            }
            try
            {
                this.GravaLogBle(true, "Bleqplxn.ProdutoLimNegoc.Listar", mensagem);
            }
            catch (Exception erroLog)
            {
                System.Diagnostics.Trace.WriteLine(mensagem + "; FalhaLog=" + erroLog.Message);
            }
        }

        /// <summary>Método para registrar automaticamente propostas suspensas no acompanhamento de processo</summary>
        /// <param name="gravaLogBle">Nome do Programa para gravar log.</param>
        /// <param name="chaveLog">Nome da Rotina para gravar log.</param>
        /// <param name="informacao">Mensagem para gravar log.</param>
        /// <returns>Gravação de log no caminho especificado</returns>
        private void GravaLogBle(Boolean gravaLogBle, String chaveLog, String informacao)
        {

            if (gravaLogBle)
            {
                Int32 tabulacao = 45;
                String dirLocal = this.Infra.Produto.DiretorioFisico + "\\..\\Ble\\Log\\";
                String logOperador = this.Infra.Usuario.Matricula;
                String caminhoArquivo = dirLocal;
                String nomeLog = logOperador + "_LogBle_" + System.DateTime.Today.ToString("yyyyMMdd") + ".log";

                StringBuilder log = new StringBuilder();
                log.Append(System.DateTime.Now.ToString("HHmmss.ffff"));
                log.AppendLine(chaveLog.PadLeft(tabulacao, '.') + " - " + informacao.ToString());
                System.IO.File.AppendAllText(caminhoArquivo + nomeLog, log.ToString());
            }
        }
        #endregion
    }
}
