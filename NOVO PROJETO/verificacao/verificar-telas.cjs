const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const pasta = path.resolve(__dirname, '../Blewmmxn_MensagemMassificada/link');

function cadastro(estado, responder = true) {
    const xml = fs.readFileSync(path.join(pasta, 'Blewmmhn_Cadastro.xhtml'), 'utf8');
    const campos = {};
    for (const match of xml.matchAll(/\bid="([^"]+)"/g)) {
        campos[match[1]] = {value: '', checked: false, style: {}, focus() {}};
    }
    const chamadas = [], telas = [], pares = {};
    const parametros = {getPares: () => pares, limpar() {}, persistir() {}};
    const consoleInfra = {carregarFormatador() {}, carregarValidador() {}, validarFormulario: () => true};
    const contexto = {
        document: {getElementById: id => {assert.ok(campos[id], id); return campos[id];}},
        alert() {}, confirm: () => true,
        oInfra: {
            getTela: () => ({getEstado: () => estado, setSubtituloPagina() {}, getParametros: () => parametros, getEstadoOrigem: () => 'Filtro'}),
            getConsole: () => consoleInfra,
            getXmlUtil: () => ({confirmarSucesso: xml => xml.ok, lerMensagem: () => ''}),
            getServidor: () => ({invocarServico: (...args) => chamadas.push(args), invocarTela: (...args) => telas.push(args)}),
            getSessao: () => ({getTransacao: () => ({getParametros: () => parametros})})
        }
    };
    vm.createContext(contexto);
    vm.runInContext(fs.readFileSync(path.join(pasta, 'Blesmmhn_Cadastro.js'), 'utf8'), contexto);
    const tela = new contexto.Cadastro();
    tela.onload();
    if (estado === 'Inclusao') {
        assert.equal(chamadas[0][0], 'Blewmmxn_Cadastro.asmx/Obter');
        assert.equal(campos.txtConsultarCodigo.value, 'S');
        if (responder) chamadas.shift()[2]('', {ok:true, getElementsByTagName:()=>[{getAttribute:()=> '12'}]});
    }
    return {campos, chamadas, telas, tela};
}

const novo = cadastro('Inclusao');
assert.equal(novo.campos.txtCodMsgMassif.readOnly, true);
assert.equal(novo.campos.txtCodMsgMassif.value, '12');
assert.equal(novo.campos.txtConsultarCodigo.value, '');
novo.campos.txtDescrMensagem.value = '   ';
novo.campos.txtCodBvkMsg.value = '0012';
novo.campos.txtCodBvkSms.value = '15';
novo.tela.clicarBotaoAtualizar();
assert.equal(novo.chamadas.length, 0, 'Descricao em branco deve impedir envio');
novo.campos.txtDescrMensagem.value = 'Mensagem';

novo.campos.chkPrincipal.checked = true;
novo.tela.clicarBotaoAtualizar();
assert.equal(novo.chamadas[0][0], 'Blewmmxn_Cadastro.asmx/Incluir');
assert.equal(novo.campos.txtIndPrincipal.value, 'S');
novo.tela.clicarBotaoAtualizar();
assert.equal(novo.chamadas.length, 1, 'Evitar envio duplicado pendente');
novo.chamadas[0][2]('', {ok: false});
novo.campos.chkPrincipal.checked = false;
novo.tela.clicarBotaoAtualizar();
assert.equal(novo.campos.txtIndPrincipal.value, 'N', 'Checkbox desmarcado deve enviar N');

const editar = cadastro('Cadastro');
assert.equal(editar.chamadas[0][0], 'Blewmmxn_Cadastro.asmx/Obter');
const timestamp = '2026-10-01T10:20:30.123456';
const dados = {cod_msg_massif: '12', descr_mensagem: 'Mensagem', cod_bvk_msg: '0012', cod_bvk_sms: '15', ult_atualizacao: timestamp, ind_principal: 'S'};
editar.chamadas[0][2]('', {ok: true, getElementsByTagName: () => [{getAttribute: nome => dados[nome]}]});
assert.equal(editar.campos.txtUltAtualizacao.value, timestamp);
assert.equal(editar.campos.txtCodMsgMassif.readOnly, true);
editar.campos.chkPrincipal.checked = false;
editar.tela.clicarBotaoAtualizar();
assert.equal(editar.chamadas[1][0], 'Blewmmxn_Cadastro.asmx/Alterar');
assert.equal(editar.campos.txtIndPrincipal.value, 'N');
assert.equal(editar.campos.txtUltAtualizacao.value, timestamp);
editar.chamadas[1][2]('', {ok: true});
assert.equal(editar.chamadas[2][0], 'Blewmmxn_Cadastro.asmx/Obter', 'Recarregar timestamp depois de salvar');

console.log('OK: obrigatorios, S/N, envio duplicado, chave imutavel e timestamp integral. Infraestrutura simulada.');

const limite = cadastro('Inclusao');
limite.campos.txtCodMsgMassif.value = '32767';
limite.campos.txtDescrMensagem.value = 'Mensagem';
limite.campos.txtCodBvkMsg.value = '32768';
limite.campos.txtCodBvkSms.value = '1';
limite.tela.clicarBotaoAtualizar();
assert.equal(limite.chamadas.length, 0, 'Rejeitar codigo fora de Int16');
limite.campos.txtCodBvkMsg.value = '32767';
limite.campos.txtCodBvkSms.value = '';
limite.tela.clicarBotaoAtualizar();
assert.equal(limite.chamadas.length, 0, 'SMS obrigatorio conforme gerador');
limite.campos.txtCodBvkSms.value = '32767';
limite.campos.txtDescrMensagem.value = 'x'.repeat(101);
limite.tela.clicarBotaoAtualizar();
assert.equal(limite.chamadas.length, 0, 'Descricao limitada a 100');
limite.campos.txtDescrMensagem.value = 'x'.repeat(100);
limite.campos.txtComplemento.value = 'x'.repeat(51);
limite.tela.clicarBotaoAtualizar();
assert.equal(limite.chamadas.length, 0, 'Complemento limitado a 50');
limite.campos.txtComplemento.value = 'x'.repeat(50);
limite.tela.clicarBotaoAtualizar();
assert.equal(limite.chamadas.length, 1, 'Aceitar limites exatos');
console.log('OK: contrato Int16, SMS obrigatorio, descricao 100 e complemento 50.');
limite.chamadas[0][2]('', {ok: true, getElementsByTagName: () => [{getAttribute: () => '123'}]});
assert.equal(limite.campos.txtCodMsgMassif.value, '123', 'Exibir codigo efetivamente salvo');
assert.equal(limite.telas[0][2].getPares().txtCodMsgMassif, '123', 'Pesquisar codigo confirmado pelo servidor');
console.log('OK: sugestao consultada e codigo definitivo retornado apos salvar.');
const pendente = cadastro('Inclusao', false);
pendente.campos.txtDescrMensagem.value = 'Teste';
pendente.campos.txtCodBvkMsg.value = '1';
pendente.campos.txtCodBvkSms.value = '2';
pendente.tela.clicarBotaoAtualizar();
assert.equal(pendente.chamadas.length, 1, 'Nao salvar durante consulta');
pendente.chamadas[0][2]('', {ok:false});
pendente.tela.clicarBotaoAtualizar();
assert.equal(pendente.chamadas.length, 1, 'Nao salvar apos falha da consulta');
for (const nome of fs.readdirSync(pasta).filter(n => /\.(js|xhtml)$/.test(n))) {
    const conteudo = fs.readFileSync(path.join(pasta, nome), 'utf8');
    assert.ok(!/[^\x00-\x7F]/.test(conteudo), nome + ': transporte ASCII para evitar mojibake');
}
const markup = fs.readFileSync(path.join(pasta, 'Blewmmhn_Cadastro.xhtml'), 'utf8');
assert.ok(markup.includes('C&#243;digo') && markup.includes('Descri&#231;&#227;o'), 'Rotulos preservam acentos por entidades XML');
console.log('OK: telas e scripts sem bytes ambiguos de acentuacao.');
