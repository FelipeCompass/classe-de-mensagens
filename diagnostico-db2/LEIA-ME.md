# Diagnóstico da consulta de produtos — SQLSTATE 22001

Esta pasta contém uma cópia do fonte enviado, instrumentada para diagnosticar `ProdutoLimNegoc.Listar`. Não é um novo projeto: levar as alterações à classe existente no componente **Bleqplxn**, compilar no ambiente PWX e publicar sua DLL. Não adicionar essa classe ao projeto Blessexn.

O arquivo original da attachment não foi modificado. Os tipos, tamanhos, SQL e regras de paginação foram preservados. Há uma validação adicional para informar o nome do parâmetro caso o mapeamento retorne nulo em DEBUG.

## O que o fonte permite concluir

- O SELECT chama `MontarWhere`, que usa `MontarCamposChave` e `MontarCampos` e delega a criação dos parâmetros ao framework.
- A consulta recebe `TIPO_PESSOA` e `SIT_PRODUTO` com tamanho configurado 1. É necessário conhecer o valor efetivo recebido, não apenas o XML inicial: a regra copia tipo de pessoa do retorno da proposta.
- `DTHR_NEGOCIACAO_LG` tem `DbType.DateTime`, `Size=10`, assim como `ULT_ATUALIZACAO`. Isso, isoladamente, não prova truncamento: tamanho de um parâmetro temporal não pode ser interpretado automaticamente como limite do texto formatado. Se o provedor transformar a data em string, é preciso conferir seu parâmetro final.
- A consulta também seleciona representações CHAR dos timestamps. O fonte não estabelece buffer explícito para esses resultados; não há evidência suficiente para responsabilizar essas expressões.
- O stack passa pela execução DB2 antes de `PopularRetorno`. O erro não identifica a coluna/parâmetro nem comprova defeito na paginação. Trocar paginação ou aumentar tamanhos sem essa informação seria uma tentativa sem diagnóstico.
- Os nomes das colunas recebem alias `PLN.` na montagem. Sem o fonte do construtor PWX, não se deve assumir que o alias chega ao switch de `CriarParametro`; o novo log mostra o nome efetivamente recebido.

## Como coletar

Repetir em ambiente de testes com o mesmo XML, após compilar e publicar Bleqplxn. O encerramento altera dados se a consulta e as demais etapas funcionarem.

O helper já existente no fonte escreve em:

```text
<Infra.Produto.DiretorioFisico>\..\Ble\Log\<matricula>_LogBle_yyyyMMdd.log
```

Procurar o marcador `BLE-DB2-22001-20260909`. Haverá SQL, etapa, correlação, MVID, modo de paginação e uma linha para cada parâmetro criado durante Listar:

```text
Campo=TIPO_PESSOA; DbType=String; Size=1; ...; TipoCLR=System.String; Nulo=False; Comprimento=6; ALERTA=Comprimento maior que Size
```

Esse exemplo é ilustrativo, não é um resultado observado. Os valores dos parâmetros não são registrados; somente metadados e comprimento de strings. O SQL completo é registrado e deve permanecer nos logs internos. Se o arquivo não puder ser gravado, o código tenta `Trace`, cuja persistência depende da configuração do ambiente.

Se houver alerta, conferir o valor e o contrato do campo no depurador antes de corrigir. Não truncar silenciosamente nem aumentar um campo de domínio, como TIPO_PESSOA, para aceitar um valor inválido.

Se os parâmetros estiverem corretos aqui e o erro persistir, coletar no provedor PWX/DB2 os parâmetros finais (`DbType`, `Size`, tipo e comprimento do valor), incluindo os adicionados pela paginação, e os diagnósticos DB2 completos. Este log fica antes das conversões do provedor, portanto não substitui essa inspeção.

Sem as DLLs PWX e acesso ao banco neste ambiente, não foi possível compilar ou reproduzir o erro. O patch é diagnóstico; ainda não há causa exata comprovada nem correção funcional validada para o truncamento.
