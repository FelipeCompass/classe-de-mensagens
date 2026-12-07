function Filtro() {
    var oForm;
    this.onload = function () {
        oForm = document.getElementById('formFiltro');
        if (oInfra.getTela().getEstado() === '')
        {
            oInfra.getTela().setEstado('Filtro');
        }
        var parametros = oInfra.getSessao().getTransacao().getParametros();
        var ids = ['txtCodMsgMassif', 'txtDescrMensagem', 'txtCodBvkMsg'];
        for (var i = 0; i < ids.length; i++) {
            document.getElementById(ids[i]).value = parametros.getItem(ids[i]) || '';
        }
        oInfra.getConsole().carregarValidador();
    };
    function salvarFiltros() {
        var parametros = oInfra.getSessao().getTransacao().getParametros();
        parametros.limpar(); // Remove chave, timestamp e pagina de selecoes anteriores.
        parametros.popularComForm(oForm);
        parametros.persistir();
        return parametros;
    }
    this.clicarPesquisar = function () {
        var codigo = document.getElementById('txtCodMsgMassif');
        codigo.value = codigo.value.replace(/^\s+|\s+$/g, '');
        if (codigo.value && (!/^\d{1,5}$/.test(codigo.value) || Number(codigo.value) > 32767)) {
            alert('Informe um c\u00f3digo de mensagem entre 0 e 32767.');
            codigo.focus();
            return false;
        }
        var bvk = document.getElementById('txtCodBvkMsg');
        bvk.value = bvk.value.replace(/^\s+|\s+$/g, '');
        if (bvk.value && (!/^\d{1,5}$/.test(bvk.value) || Number(bvk.value) > 32767)) {
            alert('Informe um c\u00f3digo BVK entre 0 e 32767.');
            bvk.focus();
            return false;
        }
        if (!oInfra.getConsole().validarFormulario(oForm))
        {
            return false;
        }
        oInfra.getServidor().invocarTela('Blewmmhn_Lista.xhtml', 'Lista', salvarFiltros());
        return false;
    };
    this.clicarBotaoNovo = function () {
        salvarFiltros();
        oInfra.getServidor().invocarTela('Blewmmhn_Cadastro.xhtml', 'Inclusao');
    };
    this.clicarLimpar = function () {
        oInfra.getTela().limpar(oForm);
        oInfra.getSessao().getTransacao().getParametros().limpar();
    };
    this.clicarBotaoAjuda = function () { oInfra.getConsole().mostrarAjudaPHK(); };
    this.teclarEnter = function (e) {
        e = e || window.event;
        var alvo = e.target || e.srcElement;
        if ((e.which || e.keyCode) !== 13 || !alvo)
        {
            return true;
        }
        if (/^(button|a)$/i.test(alvo.tagName) || /^(button|submit)$/i.test(alvo.type || ''))
        {
            return true;
        }
        if (e.preventDefault)
        {
            e.preventDefault();
        }
        e.returnValue = false;
        return this.clicarPesquisar();
    };
}
