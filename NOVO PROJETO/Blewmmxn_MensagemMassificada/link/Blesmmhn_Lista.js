function Lista() {
    var servico = 'Blewmmxn_Lista.asmx', excluindo = false;
    this.onload = function () {
        var pagina = oInfra.getTela().getParametros().getItem('pagina');
        if (!pagina)
        {
            primeira();
        }
        else
        {
            oInfra.getConsole().setPaginaIrPara(pagina);
            irPara();
        }
    };
    this.clicarBotaoNovo = function () { oInfra.getServidor().invocarTela('Blewmmhn_Cadastro.xhtml', 'Inclusao'); };
    this.clicarBotaoVoltar = voltar;
    function voltar() { oInfra.getServidor().invocarTela('Blewmmhn_Filtro.xhtml', 'Filtro'); }
    this.clicarBotaoPesquisar = function () {
        oInfra.getSessao().getTransacao().getParametros().limpar();
        voltar();
    };
    this.clicarBotaoAjuda = function () { oInfra.getConsole().mostrarAjudaPHK(); };
    this.clicarCelulaLista = function (acao, codigo, versao) {
        if (excluindo || (acao !== 'Alterar' && acao !== 'Excluir'))
        {
            return;
        }
        if (acao === 'Excluir' && !confirm('Confirma a exclus\u00e3o desta mensagem?'))
        {
            return;
        }
        var parametros = oInfra.getTela().getParametros();
        parametros.getPares()['txtCodMsgMassif'] = codigo;
        parametros.getPares()['txtUltAtualizacao'] = versao;
        if (acao === 'Alterar') {
            oInfra.getServidor().invocarTela('Blewmmhn_Cadastro.xhtml', 'Cadastro', parametros);
        } else {
            excluindo = true;
            oInfra.getServidor().invocarServico(servico + '/Excluir', parametros, function (sXml, oXml) {
                excluindo = false;
                alert(oInfra.getXmlUtil().lerMensagem(oXml));
                if (oInfra.getXmlUtil().confirmarSucesso(oXml))
                {
                    primeira();
                }
            });
        }
    };
    function consultar(metodo, paginar) {
        oInfra.getServidor().invocarServico(servico + '/' + metodo,
            oInfra.getSessao().getTransacao().getParametros(), function (sXml, oXml) {
                if (!oInfra.getXmlUtil().confirmarSucesso(oXml)) {
                    alert(oInfra.getXmlUtil().lerMensagem(oXml)); voltar(); return;
                }
                var registro = oXml.getElementsByTagName('registrousuario')[0];
                if (!registro || !(Number(registro.getAttribute('qtd_registros')) > 0)) {
                    alert('Nenhum registro encontrado.'); voltar(); return;
                }
                oInfra.getXmlUtil().popularLista(oXml, 'Lista1', function () {});
                paginar();
            });
    }
    this.clicarBotaoPrimeiraPagina = primeira;
    function primeira() { consultar('ListarPrimeiraPagina', oInfra.getConsole().paginarPrimeiraPagina); }
    this.clicarBotaoPaginaAnterior = function () { consultar('ListarPaginaAnterior', oInfra.getConsole().paginarPaginaAnterior); };
    this.clicarBotaoIrPara = irPara;
    function irPara() {
        if (oInfra.getConsole().validarPaginaIrPara())
        {
            consultar('IrPara', oInfra.getConsole().paginarIrPara);
        }
    }
    this.clicarBotaoProximaPagina = function () { consultar('ListarProximaPagina', oInfra.getConsole().paginarProximaPagina); };
    this.clicarBotaoUltimaPagina = function () { consultar('ListarUltimaPagina', oInfra.getConsole().paginarUltimaPagina); };
}
