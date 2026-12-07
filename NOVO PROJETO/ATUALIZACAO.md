# Atualizacao do conjunto revisado

Use os arquivos desta pasta em conjunto. AJUSTE Q e AJUSTE S sao referencias historicas.

1. Substitua os fontes da Q, S e W nos projetos existentes, preservando referencias e configuracoes locais.
2. A S deve compilar somente pgm/Blesmmxn_MensagemMassificada.cs (classe MensagemMassificada).
   Remova o item Compile antigo Blesmmxn_MensagemMassif.cs se ainda existir.
3. Confira a compatibilidade do TO no Blebtoxn; nao inclua uma segunda definicao.
4. Compile Blebtoxn (se alterado), Q, S e W nessa ordem, usando as referencias atualizadas.
5. Publique as DLLs geradas no bin realmente utilizado pelo IIS.
6. Copie os nove arquivos de Blewmmxn_MensagemMassificada/link para o link servido pelo IIS
   (no ambiente informado: C:\soft\ble\link na VMFFAB3855).
   Build/Rebuild nao garante a copia desses arquivos.

## Comportamento esperado

- Novo consulta a sugestao de codigo via Obter com txtConsultarCodigo=S.
- Salvar chama Cadastro.asmx/Incluir; a Q calcula o identificador e faz o INSERT na transacao da S.
- Obter carrega a sugestao quando solicitado explicitamente; caso contrario, carrega o registro existente.
- Acentos dos XHTML usam entidades XML; scripts usam escapes Unicode.

## Conferencia da copia

Compare o SHA256 dos arquivos copiados com MANIFESTO-SHA256.csv, gerado junto ao pacote.
No PowerShell, Get-FileHash -Algorithm SHA256 -LiteralPath 'caminho-do-arquivo' mostra o hash.
O manifesto confere fontes e telas, nao as DLLs compiladas no seu ambiente.
No navegador, confira a resposta do script de Cadastro e se Novo chama Obter e preenche o codigo sugerido.

## Limites da revisao local

As verificacoes locais cobrem sintaxe C#, contratos de arquivos e testes com PWX/Q simulados.
Nao equivalem a compilacao com as DLLs corporativas nem a execucao no MM4/DB2.
A restricao de retorno XML observada no ambiente ainda requer validacao nas operacoes de cadastro.
Validar tambem o comando NVL/MAX e a execucao/retenção do bloqueio da tabela.
Codigos BTR/LogAuditoria, menu/permissoes PHA e a FK da agenda continuam dependentes do ambiente.

## Correcao do retorno da inclusao - 19/10/2026

A W Cadastro.Incluir passou a devolver diretamente o retorno de MensagemMassificada.IncluirRetornandoRegistro. A S monta o retorno tipado contendo o codigo efetivamente gravado, reaproveitando Incluir e sua transacao. A W nao chama mais RetornarSucesso, proibido pela Infra nessa camada.

Atualizar e compilar a S antes da W e publicar ambas as DLLs correspondentes. JavaScript, TO e Q nao mudaram nesta correcao. Consultar os registros antes de repetir uma inclusao que apresentou erro: a transacao pode ter sido efetivada antes da falha na montagem da resposta.
