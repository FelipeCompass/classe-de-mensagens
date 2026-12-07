using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxodaxn;
using Bergs.Pwx.Pwxodaxn.Excecoes;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.BD;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace Bergs.Ble.Bleqmmxn
{
    /// <summary>Classe que possui os métodos de manipulação de dados da tabela MENSAGEM_MASSIF da base de dados BLE.</summary>
    // Adaptacao da Q funcional para o TOMensagemMassif do gerador.
    // Nome de tabela confirmado pelo usuario: BLE.MENSAGEM_MASSIF.
    public class MensagemMassif : AplicacaoDados
    {
        /// <summary>Consulta o codigo disponivel sem gravar ou reservar.</summary>
        public virtual Retorno<TOMensagemMassif> ConsultarCodigoDisponivel()
        {
            try
            {
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();
                this.Sql.Comando.Append("SELECT NVL(MAX(INTEGER(COD_MSG_MASSIF)), 0) + 1 AS COD_MSG_MASSIF FROM BLE.MENSAGEM_MASSIF");
                Linha linha = this.ObterDados();
                if (linha == null)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(new RegistroInexistenteMensagem());
                }
                int codigo = 0;
                foreach (Campo campo in linha.Campos)
                {
                    if (campo.Nome == "COD_MSG_MASSIF")
                    {
                        codigo = Convert.ToInt32(campo.Conteudo);
                    }
                }
                if (codigo < 1 || codigo > Int16.MaxValue)
                {
                    return this.Infra.TratarExcecao<TOMensagemMassif>(
                        new InvalidOperationException("Nao ha proximo codigo disponivel no limite de 1 a 32767."));
                }
                TOMensagemMassif dados = new TOMensagemMassif();
                dados.PopularRetorno(linha);
                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMensagemMassif>(ex);
            }
        }

        // Configurar LogAuditoria em Incluir/Alterar/Excluir quando os codigos BTR forem fornecidos.
        #region Métodos
        /// <summary>Serializa manutencoes da tabela dentro da transacao aberta pela S.</summary>
        /// <returns>Retorno da execucao do bloqueio.</returns>
        /// <remarks>Validar comando e privilegio DB2 no ambiente. Nao chamar fora de uma transacao.</remarks>
        public virtual Retorno<int> BloquearManutencao()
        {
            try
            {
                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();
                this.Sql.Comando.Append("LOCK TABLE BLE.MENSAGEM_MASSIF IN EXCLUSIVE MODE");
                return this.Infra.RetornarSucesso(this.AlterarDados());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Método alterar referente à tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Alterar(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif.IndPrincipal.FoiSetado &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "S" &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "N")
                {
                    return this.Infra.TratarExcecao<int>(new ArgumentException("IND_PRINCIPAL deve ser S ou N."));
                }

                int registrosAfetados;

                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();
                toMensagemMassif.CodOperador = Infra.Usuario.Matricula;

                this.Sql.Comando.Append("UPDATE BLE.MENSAGEM_MASSIF");
                this.MontarSet(toMensagemMassif);
                this.MontarWhereChaves(toMensagemMassif, String.Empty);
                this.Sql.MontarCampoWhere("ULT_ATUALIZACAO", toMensagemMassif.UltAtualizacao);

                registrosAfetados = this.AlterarDados();
                if (registrosAfetados == 0)
                {
                    return this.Infra.RetornarFalha<int>(new ConcorrenciaMensagem());
                }

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (ChaveEstrangeiraInexistenteException ex)
            {
                return this.Infra.RetornarFalha<int>(new ChaveEstrangeiraInexistenteMensagem(ex));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Método contar referente à tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<long> Contar(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif.IndPrincipal.FoiSetado &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "S" &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "N")
                {
                    return this.Infra.TratarExcecao<long>(new ArgumentException("IND_PRINCIPAL deve ser S ou N."));
                }

                long quantidadeRegistros;

                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                this.Sql.Comando.Append("SELECT COUNT(*) FROM BLE.MENSAGEM_MASSIF");
                this.MontarWhere(toMensagemMassif, String.Empty);

                quantidadeRegistros = this.ContarDados();

                return this.Infra.RetornarSucesso(quantidadeRegistros);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<long>(ex);
            }
        }

        /// <summary>Método excluir referente à tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Excluir(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                int registrosAfetados;

                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();
                toMensagemMassif.CodOperador = Infra.Usuario.Matricula;

                this.Sql.Comando.Append("DELETE FROM BLE.MENSAGEM_MASSIF");
                this.MontarWhereChaves(toMensagemMassif, String.Empty);
                this.Sql.MontarCampoWhere("ULT_ATUALIZACAO", toMensagemMassif.UltAtualizacao);

                registrosAfetados = this.ExcluirDados();
                if (registrosAfetados == 0)
                {
                    return this.Infra.RetornarFalha<int>(new ConcorrenciaMensagem());
                }

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (ChaveEstrangeiraReferenciadaException ex)
            {
                return this.Infra.RetornarFalha<int>(new ChaveEstrangeiraReferenciadaMensagem(ex));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Método incluir referente à tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Incluir(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif.IndPrincipal.FoiSetado &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "S" &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "N")
                {
                    return this.Infra.TratarExcecao<int>(new ArgumentException("IND_PRINCIPAL deve ser S ou N."));
                }

                int registrosAfetados;
                this.Sql.Comando.Length = 0;
                this.Sql.Temporario.Length = 0;
                this.Parametros.Clear();
                toMensagemMassif.CodOperador = Infra.Usuario.Matricula;

                // A S mantem o bloqueio da tabela ate concluir a transacao.
                this.Sql.Comando.Append("SELECT NVL(MAX(INTEGER(COD_MSG_MASSIF)), 0) + 1 AS COD_MSG_MASSIF FROM BLE.MENSAGEM_MASSIF");
                Linha linha = this.ObterDados();
                if (linha == null)
                {
                    return this.Infra.RetornarFalha<int>(new RegistroInexistenteMensagem());
                }

                // Valida em Int32 antes de converter para o campo Int16 do TO.
                int codigo = 0;
                foreach (Campo campo in linha.Campos)
                {
                    if (campo.Nome == "COD_MSG_MASSIF")
                    {
                        codigo = Convert.ToInt32(campo.Conteudo);
                    }
                }
                if (codigo < 1 || codigo > Int16.MaxValue)
                {
                    return this.Infra.TratarExcecao<int>(
                        new InvalidOperationException("Nao ha proximo codigo disponivel no limite de 1 a 32767."));
                }
                toMensagemMassif.PopularRetorno(linha);

                this.Sql.Comando.Length = 0;
                this.Sql.Temporario.Length = 0;
                this.Parametros.Clear();
                this.Sql.Comando.Append("INSERT INTO BLE.MENSAGEM_MASSIF (");
                this.MontarInsert(toMensagemMassif);

                this.Sql.Comando.Append(") VALUES (");
                this.Sql.Comando.Append(this.Sql.Temporario.ToString());

                this.Sql.Comando.Append(")");

                registrosAfetados = this.IncluirDados();

                return this.Infra.RetornarSucesso(registrosAfetados);
            }
            catch (RegistroDuplicadoException ex)
            {
                return this.Infra.RetornarFalha<int>(new RegistroDuplicadoMensagem(ex));
            }
            catch (ChaveEstrangeiraInexistenteException ex)
            {
                return this.Infra.RetornarFalha<int>(new ChaveEstrangeiraInexistenteMensagem(ex));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Método listar referente à tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOMensagemMassif>> Listar(TOMensagemMassif toMensagemMassif, TOPaginacao toPaginacao)
        {
            try
            {
                if (toMensagemMassif.IndPrincipal.FoiSetado &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "S" &&
                    toMensagemMassif.IndPrincipal.LerConteudoOuPadrao() != "N")
                {
                    return this.Infra.TratarExcecao<List<TOMensagemMassif>>(new ArgumentException("IND_PRINCIPAL deve ser S ou N."));
                }

                List<TOMensagemMassif> dados;
                TOMensagemMassif toRetorno;

                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                this.Sql.Comando.Append("SELECT ");
                this.Sql.Comando.Append("REG.COD_MSG_MASSIF, ");
                this.Sql.Comando.Append("REG.DESCR_MENSAGEM, ");
                this.Sql.Comando.Append("REG.COD_BVK_SMS, ");
                this.Sql.Comando.Append("REG.COD_BVK_MSG, ");
                this.Sql.Comando.Append("REG.COMPLEMENTO, ");
                this.Sql.Comando.Append("REG.IND_PRINCIPAL, ");
                this.Sql.Comando.Append("REG.COD_OPERADOR, ");
                this.Sql.Comando.Append("REG.ULT_ATUALIZACAO ");
                this.Sql.Comando.Append("FROM BLE.MENSAGEM_MASSIF REG");
                this.MontarWhere(toMensagemMassif, "REG.");

                this.Sql.Comando.Append(" ORDER BY COD_MSG_MASSIF");

                dados = new List<TOMensagemMassif>();

                if (toPaginacao == null)
                {
                    using (ListaConectada listaConectada = this.ListarDados())
                    {
                        while (listaConectada.Ler())
                        {
                            toRetorno = new TOMensagemMassif();
                            toRetorno.PopularRetorno(listaConectada.LinhaAtual);
                            dados.Add(toRetorno);
                        }
                    }
                }
                else
                {
                    ListaDesconectada listaDesconectada = this.ListarDados(toPaginacao);

                    foreach (Linha linha in listaDesconectada.Linhas)
                    {
                        toRetorno = new TOMensagemMassif();
                        toRetorno.PopularRetorno(linha);
                        dados.Add(toRetorno);
                    }
                }

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOMensagemMassif>>(ex);
            }
        }

        /// <summary>Método obter referente à tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMensagemMassif> Obter(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                Linha linha;
                TOMensagemMassif dados;

                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                this.Sql.Comando.Append("SELECT ");
                this.Sql.Comando.Append("REG.COD_MSG_MASSIF, ");
                this.Sql.Comando.Append("REG.DESCR_MENSAGEM, ");
                this.Sql.Comando.Append("REG.COD_BVK_SMS, ");
                this.Sql.Comando.Append("REG.COD_BVK_MSG, ");
                this.Sql.Comando.Append("REG.COMPLEMENTO, ");
                this.Sql.Comando.Append("REG.IND_PRINCIPAL, ");
                this.Sql.Comando.Append("REG.COD_OPERADOR, ");
                this.Sql.Comando.Append("REG.ULT_ATUALIZACAO ");
                this.Sql.Comando.Append("FROM BLE.MENSAGEM_MASSIF REG");
                this.MontarWhereChaves(toMensagemMassif, "REG.");

                linha = this.ObterDados();
                if (linha == null)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(new RegistroInexistenteMensagem());
                }

                dados = new TOMensagemMassif();
                dados.PopularRetorno(linha);

                return this.Infra.RetornarSucesso(dados);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMensagemMassif>(ex);
            }
        }

        /// <summary>Monta campos para cláusula WHERE.</summary>
        /// <param name="toMensagemMassif">TO contendo os campos.</param>
        /// <param name="alias">Alias da tabela MensagemMassif.</param>
        private void MontarWhere(TOMensagemMassif toMensagemMassif, String alias)
        {
            this.MontarWhereChaves(toMensagemMassif, alias);
            this.MontarCampos(this.Sql.MontarCampoWhere, toMensagemMassif, alias);

            this.Sql.MontarCampoWhere(alias + "ULT_ATUALIZACAO", toMensagemMassif.UltAtualizacao);
        }

        /// <summary>Monta campos chave para cláusula WHERE.</summary>
        /// <param name="toMensagemMassif">TO contendo os campos.</param>
        /// <param name="alias">Alias da tabela MensagemMassif.</param>
        private void MontarWhereChaves(TOMensagemMassif toMensagemMassif, String alias)
        {
            this.MontarCamposChave(this.Sql.MontarCampoWhere, toMensagemMassif, alias);
        }

        /// <summary>Monta campos para cláusula SET.</summary>
        /// <param name="toMensagemMassif">TO contendo os campos.</param>
        private void MontarSet(TOMensagemMassif toMensagemMassif)
        {
            this.MontarCampos(this.Sql.MontarCampoSet, toMensagemMassif, String.Empty);
            this.Sql.MontarCampoSet("ULT_ATUALIZACAO");
            this.Sql.Comando.Append("CURRENT_TIMESTAMP");
        }

        /// <summary>Monta campos para cláusula INSERT.</summary>
        /// <param name="toMensagemMassif">TO contendo os campos.</param>
        private void MontarInsert(TOMensagemMassif toMensagemMassif)
        {
            this.MontarCamposChave(this.Sql.MontarCampoInsert, toMensagemMassif, String.Empty);
            this.MontarCampos(this.Sql.MontarCampoInsert, toMensagemMassif, String.Empty);
            this.Sql.MontarCampoInsert("ULT_ATUALIZACAO");
            this.Sql.Temporario.Append("CURRENT_TIMESTAMP");
        }

        /// <summary>Executa uma ação nos campos chave de um TO.</summary>
        /// <param name="montagem">Ação a ser executada.</param>
        /// <param name="toMensagemMassif">TO alvo das ações.</param>
        /// <param name="alias">Alias da tabela MensagemMassif.</param>
        private void MontarCamposChave(ConstrutorSql.MontarCampo montagem, TOMensagemMassif toMensagemMassif, String alias)
        {
            montagem.Invoke(alias + "COD_MSG_MASSIF", toMensagemMassif.CodMsgMassif);
        }

        /// <summary>Executa uma ação nos campos não chave de um TO.</summary>
        /// <param name="montagem">Ação a ser executada.</param>
        /// <param name="toMensagemMassif">TO alvo das ações.</param>
        /// <param name="alias">Alias da tabela MensagemMassif.</param>
        private void MontarCampos(ConstrutorSql.MontarCampo montagem, TOMensagemMassif toMensagemMassif, String alias)
        {
            montagem.Invoke(alias + "COD_BVK_SMS", toMensagemMassif.CodBvkSms);
            montagem.Invoke(alias + "COD_BVK_MSG", toMensagemMassif.CodBvkMsg);
            montagem.Invoke(alias + "COMPLEMENTO", toMensagemMassif.Complemento);
            montagem.Invoke(alias + "IND_PRINCIPAL", toMensagemMassif.IndPrincipal);
            montagem.Invoke(alias + "COD_OPERADOR", toMensagemMassif.CodOperador);
            if (montagem == this.Sql.MontarCampoWhere)
            {
                if (toMensagemMassif.DescrMensagem.FoiSetado)
                {
                    this.Sql.MontarCampoWhere(alias + "DESCR_MENSAGEM",
                        new CampoObrigatorio<String>(String.Concat("%", toMensagemMassif.DescrMensagem.ToString(), "%")),
                        ConstrutorSql.OperadoresUnitarios.Like);
                }
            }
            else
            {
                montagem.Invoke(alias + "DESCR_MENSAGEM", toMensagemMassif.DescrMensagem);
            }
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
                case "COD_MSG_MASSIF":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "DESCR_MENSAGEM":
                    parametro.Precision = 100;
                    parametro.Size = 100;
                    parametro.DbType = DbType.String;
                    break;
                case "COD_BVK_SMS":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "COD_BVK_MSG":
                    parametro.Precision = 2;
                    parametro.Size = 2;
                    parametro.DbType = DbType.Int16;
                    break;
                case "COMPLEMENTO":
                    parametro.Precision = 50;
                    parametro.Size = 50;
                    parametro.DbType = DbType.String;
                    break;
                case "IND_PRINCIPAL":
                    parametro.Precision = 1;
                    parametro.Size = 1;
                    parametro.DbType = DbType.String;
                    break;
                case "COD_OPERADOR":
                    parametro.Precision = 6;
                    parametro.Size = 6;
                    parametro.DbType = DbType.String;
                    break;
                case "ULT_ATUALIZACAO":
                    parametro.Precision = 10;
                    parametro.Size = 10;
                    parametro.DbType = DbType.DateTime;
                    parametro.Scale = 6;
                    break;
            }
            // O filtro LIKE adiciona dois caracteres sem alterar o tamanho de gravacao.
            if (nomeCampo == "DESCR_MENSAGEM" && conteudo is String)
            {
                parametro.Size = Math.Max(parametro.Size, ((String)conteudo).Length);
            }
            parametro.Direction = ParameterDirection.Input;
            parametro.SourceColumn = nomeCampo;

            if (parametro.Scale > 0 && conteudo != null && parametro.DbType != DbType.DateTime)
            {
                parametro.Value = String.Format(CultureInfo.InvariantCulture, "{0:F" + parametro.Scale + "}", conteudo);
            }
            else
            {
                parametro.Value = conteudo;
            }

            return parametro;
        }
        #endregion
    }
}
