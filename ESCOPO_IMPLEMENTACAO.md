# Escopo de Implementacao

Este documento traduz os criterios de aceite da imagem para um plano objetivo de execucao dentro deste projeto.

## O que precisa ser feito

Existem duas entregas principais:

1. Criar o servico de mensagens para cadastrar e consultar mensagens do sistema.
2. Criar o servico de encerramento do limite de cartao com as validacoes descritas.

## Entrega 1: Servico de mensagens

### Objetivo

Permitir o cadastro e a consulta de mensagens na tabela `BLE.MENSAGEM`.

### Estrutura da tabela

```sql
CREATE TABLE BLE.MENSAGEM (
  COD_MENSAGEM SMALLINT NOT NULL,
  DESCR_MENSAGEM VARCHAR(300) NOT NULL,
  ULT_ATUALIZACAO TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  COD_OPERADOR CHAR(6) NOT NULL,
  DESCR_ARGUMENTO VARCHAR(300)
);
```

### Regras dessa entrega

- Criar o servico para incluir novas mensagens na tabela.
- Criar servicos `Q` e `S` para obtencao/manutencao das mensagens.
- Usar o gerador e a inclusao de codigo BTR, conforme o padrao do projeto.
- Criar a classe `Mensagens` no plural, conforme a observacao do criterio.

### O que ja existe no projeto

Os arquivos abaixo mostram que o projeto ja possui uma estrutura de mensagens:

- `pgm/bjusrnxn_Mensagens.cs`
- `pgm/bjusrnxn_MensagemGenerica.cs`
- `pgm/bjusrnxn_MensagemInativo.cs`
- `pgm/bjusrnxn_MensagemSituacaoInvalida.cs`

### Como isso se conecta com o codigo atual

O arquivo `pgm/bjusrnxn_Mensagens.cs` ja possui:

- o enum `TipoMensagem`
- a classe `Mensagem`
- construtores que consultam mensagens por codigo
- chamada para `infra.InstanciarRN<Bjusmsxn.Mensagem>()`

Isso indica que a consulta de mensagem por codigo ja segue um padrao de RN/infraestrutura, e a nova implementacao deve respeitar esse modelo.

### Resultado esperado

Ao final dessa entrega, deve ser possivel:

- cadastrar uma mensagem no cadastro central
- consultar uma mensagem por codigo
- retornar a descricao com substituicao de argumentos, quando houver placeholders como `{0}`

## Entrega 2: Encerramento do limite de cartao

### Objetivo

Criar um servico que encerre o limite de cartao do cliente seguindo exatamente as regras informadas.

### Regras de negocio

1. Verificar se existe limite de cartao ativo para o cliente com base na conta BIB.
2. Se nao existir limite ativo, retornar sucesso com a mensagem identificadora `691`.
3. A mensagem deve seguir o texto:

```text
Nao foi encontrada proposta ATIVA para o cliente {0}
```

4. O `{0}` deve ser substituido pelo CPF formatado do cliente.
5. Se existir limite ativo, encerrar o limite com codigo `108`.
6. Esse encerramento deve ocorrer sem chamar o BSS.
7. Depois disso, verificar se ainda restam outros limites ativos.
8. Se nao restar nenhum, encerrar a concessao de limites.

### Ponto de atencao

O passo mais sensivel dessa entrega nao e o retorno da mensagem, e sim identificar corretamente:

- onde consultar o limite ativo
- onde registrar o encerramento com codigo `108`
- onde encerrar a concessao quando nao houver mais limites

Esses pontos provavelmente dependem de outras classes/servicos fora deste repositorio ou de geracao por padrao interno.

## Ordem sugerida de implementacao

1. Criar a tabela `BLE.MENSAGEM` ou o script correspondente.
2. Implementar a manutencao/cadastro das mensagens.
3. Implementar os servicos `Q` e `S` de mensagens.
4. Cadastrar a mensagem `691` no repositorio de mensagens.
5. Implementar o servico de encerramento do limite.
6. Tratar o retorno da mensagem `691` com CPF formatado.
7. Implementar a verificacao final para encerrar a concessao de limites.

## Definicoes que precisam ser confirmadas pelo time

Antes de codificar a regra completa, o time precisa confirmar:

- qual MS sera criado para os servicos `Q` e `S`
- onde fica a rotina de consulta de limite ativo por conta BIB
- onde fica a rotina que efetiva o encerramento com codigo `108`
- como deve ser feito o encerramento da concessao de limites
- se a mensagem `691` sera criada neste sistema ou ja existe em outro cadastro central

## Resumo pratico

Em termos simples, a tarefa e:

- criar o cadastro/consulta de mensagens do sistema
- garantir que a mensagem `691` exista e possa receber o CPF como parametro
- retornar essa situacao como sucesso com o codigo da mensagem, e nao como falha
- implementar a regra de encerramento de limite de cartao
- encerrar a concessao quando o cliente nao tiver mais nenhum limite ativo

## Proximo passo tecnico mais seguro

O caminho mais seguro para continuar a implementacao e:

1. mapear onde este projeto conversa com o cadastro central de mensagens
2. localizar a rotina de limite de cartao e concessao
3. so depois escrever o servico final de encerramento
