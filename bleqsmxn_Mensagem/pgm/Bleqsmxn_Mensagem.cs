using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.BD;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System.Collections.Generic;

namespace Bergs.Ble.Bleqsmxn
{
    /// <summary>Classe genérica que possui os métodos de manipulação de dados da tabela MENSAGEM da base de dados BLE.</summary>
    public class Mensagem : AplicacaoDadosGenerica<TOMensagem, TOMensagem>
    {
        /// <summary>Construtor da classe que chama o da classe base enviando o nome da tabela MENSAGEM.</summary>
        public Mensagem() : base("BLE.MENSAGEM")
        {
        }

        /*
        ------------------------------------------------
        Exemplos de código retirados da documentação MM4
        ------------------------------------------------

        => Exemplo de método adicional aos de AplicacaoDadosGenerica:

        //Exemplo de implementação de um método Contar adicional que usa mais de uma tabela.
        public Retorno<long> Contar2(TOTabela toTabela)
        {
            try
            {
                //Código de um método Contar criado pelo Gerador de Classes, apenas com a consulta modificada para fazer JOIN.

                this.Sql.Comando.Length = 0;
                this.Parametros.Clear();

                this.Sql.Comando.Append("SELECT COUNT(*) FROM CSS.TABELA TB1 ");
                this.Sql.Comando.Append("LEFT JOIN CSS.TABELA2 TB2 ON ");
                this.Sql.Comando.Append("TB1.CAMPO_JUNCAO = TB2.CAMPO_JUNCAO");

                this.MontarWhere(toTabela);

                long quantidadeRegistros = this.ContarDados();

                return this.Infra.RetornarSucesso(quantidadeRegistros);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<long>(ex);
            }
        }

        => Exemplos de métodos de AplicacaoDadosGenerica sobrescritos:

        //Exemplo de personalização do método Incluir para execução de um "stored procedure" após a inclusão dos dados.
        public override Retorno<int> Incluir(TOTabela toTabela)
        {
            try
            {
                //O método original pode ser aproveitado em casos como este.
                Retorno<int> retorno = base.Incluir(toTabela);

                if (retorno.OK)
                {
                    //Limpa as propriedades utilizadas para a montagem do comando.
                    this.Sql.Comando.Length = 0;
                    this.Sql.Temporario.Length = 0;
                    this.Parametros.Clear();

                    //Inicia montagem do comando.
                    this.Sql.Comando.Append("NOME.STORED_PROCEDURE");

                    this.ExecutarStoredProcedure();
                }

                return retorno;
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        //Exemplo de personalização do método Excluir para tratamento de erro específico do banco de dados.
        public override Retorno<int> Excluir(TOTabela toTabela)
        {
            try
            {
                //Utiliza o método original para realizar a exclusão.
                Retorno<int> retorno = base.Excluir(toTabela);

                Mensagens.ExecucaoSqlMensagem oMsg = retorno.Mensagem as Mensagens.ExecucaoSqlMensagem;

                if (oMsg != null && oMsg.CodigoErroBanco == 1234)
                {
                    return this.Infra.RetornarFalha<int>(new MinhaMensagem());
                }

                return retorno;
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        //Exemplo de personalização do método MontarWhere para montagem de um campo multivalorado.
        protected override void MontarWhere(TOTabela toTabela)
        {
            //Trata condição especial do campo TIPO_PESSOA em cláusulas WHERE.
            if (toTabela.TipoPessoa.TemConteudo)
            {
                //Monta o campo TIPO_PESSOA usando o operador IN.
                this.Sql.MontarCampoMultivalor("TIPO_PESSOA", toTabela.TipoPessoa.LerConteudoOuPadrao(), ConstrutorSql.OperadoresMultivalor.In);

                //Limpa o campo toTabela.TipoPessoa para que o mesmo não seja montado novamente na mesma consulta.
                toTabela.TipoPessoa = new CampoOpcional<List<TiposPessoa>>();
            }

            //Utiliza o método original para para a montagem dos demais campos.
            base.MontarWhere(toTabela);
        }
        */
    }
}