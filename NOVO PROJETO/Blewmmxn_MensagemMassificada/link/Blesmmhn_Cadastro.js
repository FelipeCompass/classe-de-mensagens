function Cadastro() {
    var oForm, carregado = false, enviando = false;
    var servico = 'Blewmmxn_Cadastro.asmx';
    var filtro = 'Blewmmhn_Filtro.xhtml', lista = 'Blewmmhn_Lista.xhtml';
    var cadastro = 'Blewmmhn_Cadastro.xhtml';
    function campo(id) { return document.getElementById(id); }
    function trim(valor) { return String(valor || '').replace(/^\s+|\s+$/g, ''); }
    function inclusao() { return oInfra.getTela().getEstado() === 'Inclusao'; }

    this.onload = function () {
        oForm = campo('formCadastro');
        oInfra.getTela().setSubtituloPagina(oInfra.getTela().getEstado());
        campo('txtCodMsgMassif').readOnly = true;
        campo('txtCodMsgMassif').className = 'TEXTDADODESABILITADO';
        campo('txtCodOperador').disabled = true;
        campo('txtUltAtualizacao2').disabled = true;
        campo('linhaOperador').style.display = inclusao() ? 'none' : '';
        campo('linhaAtualizacao').style.display = inclusao() ? 'none' : '';
        campo('btnExcluir').style.display = inclusao() ? 'none' : '';
        campo('btnNovo').style.display = inclusao() ? 'none' : '';
        oInfra.getConsole().carregarFormatador();
        oInfra.getConsole().carregarValidador();
        if (inclusao()) {
            campo('txtCodMsgMassif').value = '';
            campo('chkPrincipal').checked = false;
            campo('txtIndPrincipal').value = 'N';
            carregarCodigoDisponivel();
        } else {
            obter();
        }
    };

    function carregarCodigoDisponivel() {
        carregado = false;
        campo('txtConsultarCodigo').value = 'S';
        oInfra.getServidor().invocarServico(servico + '/Obter', oForm, function (sXml, oXml) {
            campo('txtConsultarCodigo').value = '';
            if (!oInfra.getXmlUtil().confirmarSucesso(oXml)) {
                alert(oInfra.getXmlUtil().lerMensagem(oXml));
                return;
            }
            var registro = oXml.getElementsByTagName('registrousuario')[0];
            var codigo = registro ? registro.getAttribute('cod_msg_massif') : '';
            if (!/^\d{1,5}$/.test(codigo) || Number(codigo) < 1 || Number(codigo) > 32767) {
                alert('Nao foi possivel consultar o codigo. Reabra a inclusao.');
                return;
            }
            campo('txtCodMsgMassif').value = codigo;
            carregado = true;
        });
    }

    function obter() {
        carregado = false;
        oInfra.getServidor().invocarServico(servico + '/Obter', oInfra.getTela().getParametros(), function (sXml, oXml) {
            if (!oInfra.getXmlUtil().confirmarSucesso(oXml)) {
                alert(oInfra.getXmlUtil().lerMensagem(oXml));
                voltar();
                return;
            }
            var registro = oXml.getElementsByTagName('registrousuario')[0];
            if (!registro) {
                alert('N\u00e3o foi poss\u00edvel carregar a mensagem.');
                voltar();
                return;
            }
            var mapeamento = {
                txtCodMsgMassif: 'cod_msg_massif', txtDescrMensagem: 'descr_mensagem',
                txtCodBvkMsg: 'cod_bvk_msg', txtCodBvkSms: 'cod_bvk_sms',
                txtComplemento: 'complemento', txtCodOperador: 'cod_operador',
                txtUltAtualizacao: 'ult_atualizacao', txtUltAtualizacao2: 'ult_atualizacao'
            };
            for (var id in mapeamento) {
                if (Object.prototype.hasOwnProperty.call(mapeamento, id)) {
                    campo(id).value = registro.getAttribute(mapeamento[id]) || '';
                }
            }
            campo('chkPrincipal').checked = registro.getAttribute('ind_principal') === 'S';
            sincronizarPrincipal();
            oInfra.getConsole().carregarFormatador();
            carregado = true;
        });
    }

    this.sincronizarPrincipal = sincronizarPrincipal;
    function sincronizarPrincipal() {
        campo('txtIndPrincipal').value = campo('chkPrincipal').checked ? 'S' : 'N';
    }

    function validar() {
        var codigo = trim(campo('txtCodMsgMassif').value);
        if (!/^\d{1,5}$/.test(codigo) || Number(codigo) > 32767) {
            alert('Informe um c\u00f3digo de mensagem entre 0 e 32767.');
            campo('txtCodMsgMassif').focus();
            return false;
        }
        campo('txtCodMsgMassif').value = codigo;
        var obrigatorios = [['txtDescrMensagem', 'Descri\u00e7\u00e3o da Mensagem'], ['txtCodBvkMsg', 'C\u00f3digo da Mensagem BVK'], ['txtCodBvkSms', 'C\u00f3digo SMS Associado']];
        for (var i = 0; i < obrigatorios.length; i++) {
            var controle = campo(obrigatorios[i][0]);
            controle.value = trim(controle.value);
            if (!controle.value) {
                alert('O campo ' + obrigatorios[i][1] + ' \u00e9 obrigat\u00f3rio.');
                controle.focus();
                return false;
            }
        }
        var codigos = ['txtCodBvkMsg', 'txtCodBvkSms'];
        for (var n = 0; n < codigos.length; n++) {
            var codigoBvk = campo(codigos[n]);
            if (!/^\d{1,5}$/.test(codigoBvk.value) || Number(codigoBvk.value) > 32767) {
                alert('Informe c\u00f3digos BVK e SMS entre 0 e 32767.');
                codigoBvk.focus();
                return false;
            }
        }
        var limites = {txtDescrMensagem: 100, txtCodBvkMsg: 5, txtCodBvkSms: 5, txtComplemento: 50};
        for (var id in limites) {
            if (Object.prototype.hasOwnProperty.call(limites, id) && campo(id).value.length > limites[id]) {
                alert('O conte\u00fado excede o tamanho permitido de ' + limites[id] + ' caracteres.');
                campo(id).focus();
                return false;
            }
        }
        return oInfra.getConsole().validarFormulario(oForm);
    }

    this.clicarBotaoAtualizar = function () {
        if (enviando || !carregado || !validar())
        {
            return false;
        }
        sincronizarPrincipal();
        var nova = inclusao();
        enviando = true;
        oInfra.getServidor().invocarServico(servico + (nova ? '/Incluir' : '/Alterar'), oForm, function (sXml, oXml) {
            enviando = false;
            alert(oInfra.getXmlUtil().lerMensagem(oXml));
            if (!oInfra.getXmlUtil().confirmarSucesso(oXml))
            {
                return;
            }
            if (nova) {
                var registro = oXml.getElementsByTagName('registrousuario')[0];
                var codigoSalvo = registro ? registro.getAttribute('cod_msg_massif') : '';
                campo('txtCodMsgMassif').value = codigoSalvo || '';
                var parametros = oInfra.getSessao().getTransacao().getParametros();
                parametros.limpar();
                if (codigoSalvo)
                {
                    parametros.getPares()['txtCodMsgMassif'] = codigoSalvo;
                }
                parametros.persistir();
                oInfra.getServidor().invocarTela(lista, 'Lista', parametros);
            } else {
                obter(); // Recarrega a versao integral do registro antes da proxima manutencao.
            }
        });
        return false;
    };

    this.clicarBotaoExcluir = function () {
        if (enviando || !carregado || inclusao())
        {
            return;
        }
        if (!confirm('Confirma a exclus\u00e3o desta mensagem?'))
        {
            return;
        }
        enviando = true;
        oInfra.getServidor().invocarServico(servico + '/Excluir', oForm, function (sXml, oXml) {
            enviando = false;
            alert(oInfra.getXmlUtil().lerMensagem(oXml));
            if (oInfra.getXmlUtil().confirmarSucesso(oXml))
            {
                voltar();
            }
        });
    };
    this.clicarBotaoNovo = function () { oInfra.getServidor().invocarTela(cadastro, 'Inclusao'); };
    this.clicarBotaoVoltar = voltar;
    function voltar() {
        var destino = inclusao() && oInfra.getTela().getEstadoOrigem() === 'Filtro' ? filtro : lista;
        oInfra.getServidor().invocarTela(destino, destino === filtro ? 'Filtro' : 'Lista');
    }
    this.clicarBotaoPesquisar = function () {
        oInfra.getSessao().getTransacao().getParametros().limpar();
        oInfra.getServidor().invocarTela(filtro, 'Filtro');
    };
    this.clicarBotaoAjuda = function () { oInfra.getConsole().mostrarAjudaPHK(); };
    this.teclarEnter = function (e) {
        e = e || window.event;
        var alvo = e.target || e.srcElement;
        if ((e.which || e.keyCode) !== 13 || !alvo)
        {
            return true;
        }
        if (/^(textarea|button|a)$/i.test(alvo.tagName) || /^(button|submit|checkbox)$/i.test(alvo.type || ''))
        {
            return true;
        }
        if (e.preventDefault)
        {
            e.preventDefault();
        }
        e.returnValue = false;
        return this.clicarBotaoAtualizar();
    };
}
