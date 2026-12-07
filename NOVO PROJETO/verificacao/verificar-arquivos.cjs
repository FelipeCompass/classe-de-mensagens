const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const raiz = path.resolve(__dirname, '..');
const w = path.join(raiz, 'Blewmmxn_MensagemMassificada');
function fontes(pasta) {
    return fs.readdirSync(pasta, {withFileTypes: true}).flatMap(item => {
        const arquivo = path.join(pasta, item.name);
        return item.isDirectory() ? fontes(arquivo) : [arquivo];
    });
}
const arquivos = ['Blebtoxn', 'Bleqmmxn_MensagemMassificada', 'Blesmmxn_MensagemMassificada', 'Blewmmxn_MensagemMassificada']
    .flatMap(nome => fontes(path.join(raiz, nome)));
for (const arquivo of arquivos) {
    const texto = fs.readFileSync(arquivo, 'utf8');
    assert.ok(!/ObterProximoCodigo|sugerirCodigo|CalcularProximoCodigo/.test(texto), arquivo + ': referencia antiga');
    assert.ok(!/InstanciarRN<(?:Blesmmxn\.)?MensagemMassif>/.test(texto), arquivo + ': nome antigo da S');
}
for (const nome of ['Cadastro', 'Filtro', 'Lista']) {
    const cs = fs.readFileSync(path.join(w, 'pgm', `Blewmmxn_${nome}.cs`), 'utf8');
    const asmx = fs.readFileSync(path.join(w, 'link', `Blewmmxn_${nome}.asmx`), 'utf8');
    assert.ok(asmx.includes(`Class="Bergs.Ble.Blewmmxn.${nome}"`));
    assert.ok(cs.includes(`public class ${nome} :`));
    const js = fs.readFileSync(path.join(w, 'link', `Blesmmhn_${nome}.js`), 'utf8');
    const xhtml = fs.readFileSync(path.join(w, 'link', `Blewmmhn_${nome}.xhtml`), 'utf8');
    for (const match of xhtml.matchAll(new RegExp(`o${nome}\\.(\\w+)\\(`, 'g'))) {
        assert.ok(js.includes(`this.${match[1]} =`), nome + ': evento ausente ' + match[1]);
    }
    for (const match of js.matchAll(/['"](Blew\w+\.(?:xhtml|asmx))['"]/g)) {
        assert.ok(fs.existsSync(path.join(w, 'link', match[1])), 'Destino inexistente: ' + match[1]);
    }
}
assert.ok(!fs.existsSync(path.join(raiz, 'Blesmmxn_MensagemMassificada/pgm/Blesmmxn_MensagemMassif.cs')));
console.log(`OK: ${arquivos.length} fontes/telas; sem sugestao antiga; nomes, ASMX, eventos e destinos consistentes.`);
