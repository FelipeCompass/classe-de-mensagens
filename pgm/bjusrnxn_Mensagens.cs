/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/bju/geral/trunk/bjusrnxn_mensagens/pgm/bjusrnxn_Mensagens.cs $
* Revisao        - $Revision: 7710 $
*/
using System;
using System.Collections.Generic;
using System.Text;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn;

namespace Bergs.Bju.Bjusrnxn
{
    /// <summary>
    /// Enumeration das Mensagens do Sistema
    /// </summary>

    public enum TipoMensagem
    {
        /// <summary>{0}.</summary>
        Bju0000,

        /// <summary>{0} incluído com sucesso. Argumentos: 0 – Conceito relacionado (transação).</summary>
        Bju0001,

        /// <summary>{0} alterado com sucesso. Argumentos: 0 – Conceito relacionado (transação).</summary>
        Bju0002,

        /// <summary>{0} excluído com sucesso. Argumentos: 0 – Conceito relacionado (transação).</summary>
        Bju0003,

        /// <summary>Já existe um registro com esta identificação {0}. Argumentos: 0 – relação de identificação única da tabela.</summary>
        Bju0004,

        /// <summary>{0} não Encontrado (a). – Conceito relacionado (transação).</summary>
        Bju0005,

        /// <summary>Deseja realmente {0} este (a) {1}?. Argumentos: 0 – Operação (ex. Excluir) 1 – Conceito relacionado (transação).</summary>
        Bju0008,

        /// <summary>{0} inválido!  Favor verificar. Argumentos: 0 – CPF/CNPJ</summary>
        Bju0009,

        /// <summary>Campo {0} é obrigatório, favor verificar! Argumentos: 0 – Nome do campo;</summary>
        Bju0010,

        /// <summary>Campo {0} deve possuir, no mínimo, {1} letras. Argumentos: 0 – Nome do campo; 1 – Número de letras;</summary>
        Bju0011,

        /// <summary>Cliente não cadastrado ou o cadastro não está válido.</summary>
        Bju0012,

        /// <summary>Já existe esse(a) {0} cadastrado(a) no sistema! Argumentos: 0 – Conceito relacionado (transação)</summary>
        Bju0013,

        /// <summary>{0} já cadastrado como {1} do {2}! Argumentos: 0 – CPF/CNPJ; 1 – Proprietário/Beneficiário; 2 – Bem/Imóvel</summary>
        Bju0014,

        /// <summary>A soma das frações do bem deve fechar em 100%.</summary>
        Bju0015,

        /// <summary>Não é possível alterar a categoria do "Tipo Bem", pois existe "Bem" associado a ele.</summary>
        Bju0016,

        /// <summary>Não é possível alterar o tipo de cadastro da "Política da Garantia", pois existe "Operação de Crédito" associado a ele.</summary>
        Bju0017,

        /// <summary>É obrigatório informar um Bem para a garantia.</summary>
        Bju0018,

        /// <summary>A garantia informada já está vinculada em outra operação não podendo ser reutilizada.</summary>
        Bju0019,

        /// <summary>A garantia informada já está comprometida em 100% em outra operação não podendo ser reutilizada.</summary>
        Bju0020,

        /// <summary>A garantia informada está comprometida em {0} em outra operação. Para utilizá-la o máximo permitido é {1}.</summary>
        Bju0021,

        /// <summary>O valor da garantia não deve ser maior que o valor definido para o Bem.</summary>
        Bju0022,

        /// <summary>O percentual da garantia não pode ser igual a zero.</summary>
        Bju0023,

        /// <summary>Conforme a política da garantia, é necessário informar um Bem com {0} para esta operação.</summary>
        Bju0024,

        /// <summary>Conforme a política da garantia, é necessário informar o {0} para esta operação.</summary>
        Bju0025,

        /// <summary>O Bem dado como garantia não possui o 'Grau de Hipoteca' informado! Informe um grau existente no cadastro do Imóvel.</summary>
        Bju0026,

        /// <summary>Campo {0} deve ser maior que zero!</summary>
        Bju0027,

        /// <summary>O Bem não pode ser excluído porque está vinculado a uma operação de crédito</summary>
        Bju0028,

        /// <summary>Para operações ativas apenas inclusão de Garantias são permitidas! </summary>
        Bju0029,

        /// <summary>Para operações pendentes, baixadas, canceladas ou enviadas para CL não é permitido adicionar, alterar ou excluir Garantias!</summary>
        Bju0030,

        /// <summary>Para operações ativas é proibido excluir Garantias!</summary>
        Bju0031,

        /// <summary>O ID da Espécie ou do Objeto ultrapassa do tamanho 2 permitido, favor verificar!</summary>
        Bju0032,

        /// <summary>Pelo menos uma garantia cadastrada deve ser selecionada</summary>
        Bju0033,

        /// <summary>Ação não permitida. Para substituir garantias de uma operação obrigatoriamente devem ter sido cadastradas uma ou mais garantias em troca. Providencie o cadastro de novas garantias e tente novamente.</summary>
        Bju0034,

        /// <summary>Apenas as Operações de Crédito ativas poderão ter garantias substituídas ou liberadas.</summary>
        Bju0035,

        /// <summary>Apenas as Garantias ativas da Operação de Crédito poderão ser substituídas ou liberadas.</summary>
        Bju0036,

        /// <summary>Sem permissão para efetuar Substituição ou Liberação da garantia ativa</summary>
        Bju0037,

        /// <summary>Valor do campo {0} deve ser maior que {1} e menor ou igual a {2}.Argumentos: 0 – Nome do campo; 1 – inferior;2 – superior;</summary>
        Bju0038,

        /// <summary>Não é permitido alterar garantias que estão com situação igual a {0}, para situação igual a {1}.</summary>
        Bju0039,

        /// <summary>Não é permitido incluir como garantia o mesmo CPF do 'Cliente' da Operação de Crédito!</summary>
        Bju0040,

        /// <summary>Para garantias pessoais é necessário informar o Avalista/Fiador</summary>
        Bju0041,

        /// <summary>Não é possível realizar a {0}, pois a Operação de Crédito exige que tenha no mínimo um Avalista ou Fiador.</summary>
        Bju0042,

        /// <summary>Não é possível realizar a {0}, pois a Operação de Crédito exige que tenha no mínimo uma Caução de Cheques.</summary>
        Bju0043,

        /// <summary>Não é possível realizar a {0}, pois a Operação de Crédito exige que tenha no mínimo uma Caução de Títulos.</summary>
        Bju0044,

        /// <summary>Não é possível realizar a {0}, pois a Operação de Crédito exige que tenha no mínimo uma Caução de BanriCompras.</summary>
        Bju0045,

        /// <summary>O {0} do Avalista/Fiador não é o mesmo cadastrado para o Cônjuge - CPF: {1} - {2}."</summary>
        Bju0046,

        /// <summary>"Cadastro do {0} não foi Liberado. CPF: {1} - {2}."</summary>
        Bju0047,

        /// <summary>Mensagem padrão.</summary>
        Bju0048,

        /// <summary>O Número do Chassi deve ter 17 caracteres.</summary>
        Bju0049,

        /// <summary>{0} não Cadastrado no BAL (a). – Conceito relacionado (transação).</summary>
        Bju0050,

        /// <summary>{0}:{1} não pôde ser incluído, pois já foi cadastrado como {2} nesta operação de crédito.
        /// 0 – CPF ou CNPJ
        /// 1 – Número do CPF ou CNPJ
        /// 2 – “Avalista” ou “Fiador”
        /// </summary>
        Bju0051,

        /// <summary>CPF:{0} não pôde ser incluído, pois já foi cadastrado como Cônjuge de um {1} nesta operação de crédito.
        /// 0 – CPF do Cônjuge
        /// 1 – “Avalista” ou “Fiador”
        /// </summary>
        Bju0052,

        /// <summary>{0}:{1} não pôde ser incluído como {2}, pois a operação de crédito já possui {3}.
        /// 0 – CPF ou CNPJ
        /// 1 – Número do CPF ou CNPJ
        /// 2 – “Avalista” ou “Fiador”
        /// 3 – “Avalista” ou “Fiador”
        /// </summary>
        Bju0053,

        /// <summary>
        ///  Impossível executar a consulta(pitbull). Favor informar mais filtros na tela antes de tentar novamente.
        /// </summary>
        Bju0054,

        /// <summary>
        /// </summary>
        Bju0066,

        /// <summary>
        /// Cliente com data de Óbito.
        /// </summary>
        Bju0068,

        /// <summary>
        /// O campo '{0}' está com o formato inválido, o formato esperado era '{1}' e o que foi passado foi {2}.
        /// </summary>
        Bju0069,

        /// <summary>Não é permitido incluir garantia com 'Conjugê' com o mesmo CPF do 'Cliente' da Operação de Crédito!</summary>
        Bju0070,

        /// <summary>Conta BIB inválida!</summary>
        Bju0071,

        /// <summary>O valor {0} não é um CPF/CNPJ válido para o 'Cliente' da Operação!  Favor verificar."</summary>
        Bju0072,

        /// <summary>Conjugê não possui CPF cadastrado no BAL. </summary>
        Bju0073
    }

    /// <summary>
    /// 
    /// </summary>
    public class Mensagem :Pwx.Pwxoiexn.Mensagens.Mensagem
    {
        /// <summary>
        /// Mensagem
        /// </summary>
        private System.String mensagem;
        /// <summary>
        /// Identificador
        /// </summary>
        private System.String identificador = String.Empty;

        /// <summary>
        /// Código da identificação da mensagem 
        /// </summary>
        public override string Identificador
        {
            get
            {
                if (!String.Empty.Equals(this.identificador.ToString().Trim()))
                {
                    return this.identificador;
                }
                else
                {
                    return base.Identificador;
                }
            }
        }

        /// <summary>
        /// Mensagem para o usuário
        /// </summary>
        public override String ParaUsuario
        {
            get
            {
                return ParaOperador;
            }
        }

        /// <summary>
        /// Mensagem para o operador
        /// </summary>
        public override String ParaOperador
        {
            get
            {
                return this.mensagem;
            }
        }

        /// <summary>Construtor para mensagens padrão do BJU.</summary>
        /// <param name="mensagem"> Tipo de Mensagem de acordo com o enum bjusrnxn.TipoMensagem</param>
        /// <param name="msgParametro"> Parâmetro para a mensagem.</param>
        public Mensagem(TipoMensagem mensagem, params String[] msgParametro)
        {
            //tipoMensagem = mensagem;
            switch(mensagem)
            {
                case TipoMensagem.Bju0000:
                    this.mensagem = String.Format("{0}.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0001:
                    this.mensagem = String.Format("{0} incluído com sucesso.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0002:
                    this.mensagem = String.Format("{0} alterado com sucesso.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0003:
                    this.mensagem = String.Format("{0} excluído com sucesso.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0004:
                    this.mensagem = String.Format("Já existe um registro com esta identificação {0}.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0005:
                    this.mensagem = String.Format("{0} não Encontrado (a).", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0008:
                    this.mensagem = String.Format("Deseja realmente {0} este (a) {1}?", msgParametro[0], msgParametro[1]);
                    break;
                case TipoMensagem.Bju0009:
                    this.mensagem = String.Format("{0} inválido!  Favor verificar.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0010:
                    this.mensagem = String.Format("Campo {0} é obrigatório, favor verificar!", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0011:
                    this.mensagem = String.Format("Campo {0} deve possuir, no mínimo, {1} letras.", msgParametro[0], msgParametro[1]);
                    break;
                case TipoMensagem.Bju0012:
                    this.mensagem = "Cliente não cadastrado ou o cadastro não está válido.";
                    break;
                case TipoMensagem.Bju0013:
                    this.mensagem = String.Format("Já existe esse(a) {0} cadastrado(a) no sistema!", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0014:
                    this.mensagem = String.Format("{0} já cadastrado como {1} do {2}!", msgParametro[0], msgParametro[1], msgParametro[2]);
                    break;
                case TipoMensagem.Bju0015:
                    this.mensagem = "A soma das frações do bem deve fechar em 100%.";
                    break;
                case TipoMensagem.Bju0016:
                    this.mensagem = "Não é possível alterar a categoria do \"Tipo Bem\", pois existe \"Bem\" associado a ele.";
                    break;
                case TipoMensagem.Bju0017:
                    this.mensagem = "Não é possível alterar o tipo de cadastro da \"Política da Garantia\", pois existe \"Operação de Crédito\" associado a ele.";
                    break;
                case TipoMensagem.Bju0018:
                    this.mensagem = "É obrigatório informar um Bem para a garantia.";
                    break;
                case TipoMensagem.Bju0019:
                    this.mensagem = "A garantia informada já está vinculada em outra operação não podendo ser reutilizada.";
                    break;
                case TipoMensagem.Bju0020:
                    this.mensagem = "A garantia informada já está comprometida em 100% em outra operação não podendo ser reutilizada. ";
                    break;
                case TipoMensagem.Bju0021:
                    this.mensagem = String.Format("A garantia informada está comprometida em {0} em outra operação. Para utilizá-la o máximo permitido é {1}.", msgParametro[0], msgParametro[1]);
                    break;
                case TipoMensagem.Bju0022:
                    this.mensagem = "O valor da garantia não deve ser maior que o valor definido para o Bem.";
                    break;
                case TipoMensagem.Bju0023:
                    this.mensagem = "O percentual da garantia não pode ser igual a zero.";
                    break;
                case TipoMensagem.Bju0024:
                    this.mensagem = String.Format("Conforme a política da garantia, é necessário informar um Bem com {0} para esta operação.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0025:
                    this.mensagem = String.Format("Conforme a política da garantia, é necessário informar o {0} para esta operação.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0026:
                    this.mensagem = "O Bem dado como garantia não possui o 'Grau de Hipoteca' informado! Informe um grau existente no cadastro do Imóvel.";
                    break;
                case TipoMensagem.Bju0027:
                    this.mensagem = String.Format("Campo {0} deve ser maior que zero!", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0028:
                    this.mensagem = "O Bem não pode ser excluído porque está vinculado a uma operação de crédito";
                    break;
                case TipoMensagem.Bju0029:
                    this.mensagem = "Para operações ativas apenas inclusão de Garantias são permitidas!";
                    break;
                case TipoMensagem.Bju0030:
                    this.mensagem = "Para operações baixadas, canceladas ou enviadas para CL não é permitido adicionar, alterar ou excluir Garantias!";
                    break;
                case TipoMensagem.Bju0031:
                    this.mensagem = "Para operações ativas é proibido excluir Garantias!";
                    break;
                case TipoMensagem.Bju0032:
                    this.mensagem = "O ID da Espécie ou do Objeto ultrapassa do tamanho 2 permitido, favor verificar!";
                    break;
                case TipoMensagem.Bju0033:
                    this.mensagem = "Pelo menos uma garantia cadastrada deve ser selecionada.";
                    break;
                case TipoMensagem.Bju0034:
                    this.mensagem = "Ação não permitida. Para substituir garantias de uma operação obrigatoriamente devem ter sido cadastradas uma ou mais garantias em troca. Providencie o cadastro de novas garantias e tente novamente.";
                    break;
                case TipoMensagem.Bju0035:
                    this.mensagem = "Apenas as operações de crédito Ativas ou Enviada para CL poderão ter garantias substituídas ou liberadas.";
                    break;
                case TipoMensagem.Bju0036:
                    this.mensagem = "Apenas as garantias Ativas da operação de crédito poderão ser substituídas ou liberadas.";
                    break;
                case TipoMensagem.Bju0037:
                    this.mensagem = "Sem permissão para efetuar Substituição ou Liberação da garantia ativa.";
                    break;
                case TipoMensagem.Bju0038:
                    this.mensagem = String.Format("Valor do campo {0} deve ser maior que {1} e menor ou igual a {2}.", msgParametro[0], msgParametro[1], msgParametro[2]);
                    break;
                case TipoMensagem.Bju0039:
                    this.mensagem = String.Format("Não é permitido alterar a situação da 'Operação' para {1}, quando a mesma estiver com situação igual a {0}.", msgParametro[0], msgParametro[1]);
                    break;
                case TipoMensagem.Bju0040:
                    this.mensagem = "Não é permitido incluir como garantia com o mesmo CPF do 'Cliente' da Operação de Crédito!";
                    break;
                case TipoMensagem.Bju0041:
                    this.mensagem = "Para garantias pessoais é necessário informar o Avalista/Fiador.";
                    break;
                case TipoMensagem.Bju0042:
                    this.mensagem = String.Format("Não é possível {0} pois a Operação de Crédito exige que tenha no mínimo um Avalista ou Fiador.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0043:
                    this.mensagem = String.Format("Não é possível {0} pois a Operação de Crédito exige que tenha no mínimo uma Caução de Cheques.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0044:
                    this.mensagem = String.Format("Não é possível {0} pois a Operação de Crédito exige que tenha no mínimo uma Caução de Títulos.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0045:
                    this.mensagem = String.Format("Não é possível {0} pois a Operação de Crédito exige que tenha no mínimo uma Caução de BanriCompras.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0046:
                    this.mensagem = String.Format("O {0} do Avalista/Fiador não é o mesmo cadastrado para o Cônjuge - CPF: {1} - {2}.", msgParametro[0], msgParametro[1], msgParametro[2]);
                    break;
                case TipoMensagem.Bju0047:
                    this.mensagem = String.Format("Cadastro do {0} não foi Liberado. CPF: {1} - {2}.", msgParametro[0], msgParametro[1], msgParametro[2]);
                    break;
                case TipoMensagem.Bju0048:
                    this.mensagem = String.Format("Erro ocorrido: {0}", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0049:
                    this.mensagem = "O Número do Chassi deve ter 17 caracteres";
                    break;
                case TipoMensagem.Bju0050:
                    this.mensagem = String.Format("{0} não cadastrado no BAL (WEB).", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0051:
                    this.mensagem = String.Format("Não pode ser incluído na mesma operação, mais de uma vez o mesmo {0}:{1} como Avalista e/ou Fiador.", msgParametro[0], msgParametro[1]);
                    break;
                case TipoMensagem.Bju0052:
                    this.mensagem = String.Format("Não podem ser incluídas garantias com {0} - CPF:{1} e {2} - CPF:{3}, pois os mesmos são cônjuges.", msgParametro[0], msgParametro[1], msgParametro[2], msgParametro[3]);
                    break;
                case TipoMensagem.Bju0053:
                    this.mensagem = String.Format("Uma operação de crédito, não pode ter um {0} - {1}:{2}, e um {3} - {4}:{5}.", msgParametro[0], msgParametro[1], msgParametro[2], msgParametro[3], msgParametro[4], msgParametro[5]);
                    break;
                case TipoMensagem.Bju0054:
                    this.mensagem = "Impossível executar a consulta(pitbull). Favor informar mais filtros na tela antes de tentar novamente.";
                    break;
                case TipoMensagem.Bju0068:
                    this.mensagem = String.Format("O Cliente '{0} - {1}', não pode ser utilizado, pois no cadastro, o mesmo está com data de Óbito no dia '{2}'.", msgParametro[0], msgParametro[1], msgParametro[2]);
                    break;
                case TipoMensagem.Bju0069:
                    this.mensagem = String.Format("O campo '{0}' está com o formato inválido, o formato esperado era '{1}' e o que foi passado foi {2}.", msgParametro[0], msgParametro[1], msgParametro[2]);
                    break;
                case TipoMensagem.Bju0070:
                    this.mensagem = "Não é permitido incluir garantia com 'Conjugê' com o mesmo CPF do 'Cliente' da Operação de Crédito!";
                    break;
                case TipoMensagem.Bju0071:
                    this.mensagem = String.Format("Conta BIB '{0}' informada é inválida!", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0072:
                    this.mensagem = String.Format("O valor {0} não é um CPF/CNPJ válido para o cliente da operação!  Favor verificar.", msgParametro[0]);
                    break;
                case TipoMensagem.Bju0073:
                    this.mensagem = "Conjugê não possui CPF cadastrado no BAL.";
                    break;
                default:
                    this.mensagem = "Mensagem não definida.";
                    break;
            }
        }

        /// <summary>Construtor para mensagens padrão do BJU.</summary>
        /// <param name="infra"> Infra </param>
        /// <param name="mensagem"> Tipo de Mensagem de acordo com o enum bjusrnxn.TipoMensagem</param>
        /// <param name="msgParametro"> Parâmetro para a mensagem.</param>
        public Mensagem(Infra infra, TipoMensagem mensagem, params String[] msgParametro)
        {
            Int16 iCodMensagem = 0;
            if ("BJU".Equals(Util.LerDescricaoEnum(mensagem).ToUpper().Substring(0, 3)))
            {
                iCodMensagem = Convert.ToInt16(Util.LerDescricaoEnum(mensagem).ToUpper().Substring(3));
            }
            else
            {
                iCodMensagem = Convert.ToInt16(Util.LerDescricaoEnum(mensagem).ToUpper());
            }

            this.RetornaMensagem(infra, iCodMensagem, msgParametro);
        }

        /// <summary>Construtor para mensagens padrão do BJU.</summary>
        /// <param name="infra"> Infra </param>
        /// <param name="codMensagem"> Tipo de Mensagem de acordo com o enum bjusrnxn.TipoMensagem</param>
        /// <param name="msgParametro"> Parâmetro para a mensagem.</param>
        public Mensagem(Infra infra, String codMensagem, params String[] msgParametro)
        {
            Int16 iCodMensagem = 0;
            if ("BJU".Equals(codMensagem.Substring(0, 3)))
            {
                iCodMensagem = Convert.ToInt16(codMensagem.Substring(3));
            }
            else
            {
                iCodMensagem = Convert.ToInt16(codMensagem);
            }

            this.RetornaMensagem(infra, iCodMensagem, msgParametro);
        }

        /// <summary>Construtor para mensagens padrão do BJU.</summary>
        /// <param name="infra"> Infra </param>
        /// <param name="codMensagem"> Tipo de Mensagem de acordo com o enum bjusrnxn.TipoMensagem</param>
        /// <param name="msgParametro"> Parâmetro para a mensagem.</param>
        public Mensagem(Infra infra, Int16 codMensagem, params String[] msgParametro)
        {
            this.RetornaMensagem(infra, codMensagem, msgParametro);
        }

        /// <summary>Construtor para mensagens passando o código e a descriação</summary>
        /// <param name="codMensagem"> Tipo de Mensagem de acordo com o enum bjusrnxn.TipoMensagem</param>
        /// <param name="descrMensagem">Descriação da mensagem</param>
        public Mensagem(Int16 codMensagem, String descrMensagem)
        {
            this.identificador = codMensagem.ToString();
            this.mensagem = descrMensagem;
        }

        private void RetornaMensagem(Infra infra, Int16 codMensagem, params String[] msgParametro)
        {
            //tipoMensagem = mensagem;
            Bjusmsxn.Mensagem rnMensagem = infra.InstanciarRN<Bjusmsxn.Mensagem>();

            this.identificador = codMensagem.ToString();

            Retorno<String> retornoMensagem = rnMensagem.ObterMensagem(codMensagem);

            if(retornoMensagem.OK)
            {
                String descrMensagem = retornoMensagem.Dados.ToString();

                if(msgParametro.Length > 0)
                {
                    for(int i = 0; i < msgParametro.Length; i++)
                    {
                        descrMensagem = descrMensagem.Replace("{" + i + "}", msgParametro[i]);
                        this.mensagem = descrMensagem;
                    }
                }
                else
                {
                    this.mensagem = descrMensagem;
                }
            }
            else
            {
                this.mensagem = "Mensagem não definida.";
            }
        }
    }
}