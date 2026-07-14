# Tarefas e Instruções para Implementação

Resumo: este documento descreve o que precisa ser feito para atender aos critérios de aceite relacionados a mensagens (BLE) e ao serviço de encerramento de limite de cartão.

**Critérios de Aceite (resumo)**
- Criar serviço para cadastrar e obter mensagens do sistema (tabela BLE.MENSAGEM).
- Criar serviço para encerramento do limite de cartão conforme regras de negócio descritas.

1) Tabela BLE.MENSAGEM (DDL sugerida)

```sql
CREATE TABLE BLE.MENSAGEM (
  COD_MENSAGEM SMALLINT NOT NULL,
  DESCR_MENSAGEM VARCHAR(300) NOT NULL,
  ULT_ATUALIZACAO TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
  COD_OPERADOR CHAR(6) NOT NULL,
  DESCR_ARGUMENTO VARCHAR(300)
);
```

2) Serviço de mensagens
- Implementar endpoint/serviço para cadastrar mensagens na tabela `BLE.MENSAGEM`.
- Implementar serviços Q e S para obtenção das mensagens (conforme convenção do projeto):
  - Q: serviço para consulta/obtenção (sugestão de MS: `Bleqmsxn`, classe `Mensagens` no plural).
  - S: serviço para envio/servidor (verificar se já existe MS similar, ajustar conforme padrão).
- Usar gerador e inclusão de código BTR conforme padrões do projeto.

3) Regras do serviço de encerramento de limite de cartão
- Verificar se existe limite de cartão ativo para o Cliente, conforme a conta BIB.
- Se não encontrar limite ativo, devolver sucesso com a Mensagem de identificador específico (ex.: 691 - "Não foi encontrada proposta ATIVA para o cliente {0}") — substituir {0} pelo CPF do cliente formatado.
- Se encontrar, encerrar o limite de cartão com o código 108 (encerramento) sem chamar o BSS.
- Em seguida, verificar se ainda existem outros limites ativos; se não houver, encerrar a concessão de limites.

4) Integração com código existente
- Revisar código em [pgm/](pgm/) — arquivos relevantes: [pgm/bjusrnxn_Mensagens.cs](pgm/bjusrnxn_Mensagens.cs), [pgm/bjusrnxn_MensagemGenerica.cs](pgm/bjusrnxn_MensagemGenerica.cs), [pgm/bjusrnxn_MensagemInativo.cs](pgm/bjusrnxn_MensagemInativo.cs), [pgm/bjusrnxn_MensagemSituacaoInvalida.cs](pgm/bjusrnxn_MensagemSituacaoInvalida.cs).
- Ajustar ou adicionar classes que encapsulem a lógica de persistência e de regras de negócio (ex.: repositório para `BLE.MENSAGEM`, serviços de domínio para encerramento de limites).

5) Testes e documentação
- Criar testes unitários para as regras de negócio (cenários: não há limite, há limite e é encerrado, últimos limites encerrados).
- Documentar endpoints/serviços e exemplos de payloads e respostas.

6) Cronograma e próximos passos (sugestão)
- Passo 1: Revisar código em `pgm/` e confirmar pontos de integração.
- Passo 2: Criar DDL e script de migração para `BLE.MENSAGEM`.
- Passo 3: Implementar serviço de mensagens (cadastro + consulta).
- Passo 4: Implementar serviço de encerramento de limite e integrar com repositório.
- Passo 5: Escrever testes e ajustar documentação.

Observações:
- Mantenha logs claros ao executar operações que alteram limites.
- Valide formatos (CPF) antes de compor mensagens com argumentos.

Se quiser, eu já posso: revisar o código em `pgm/` para apontar exatamente onde inserir as mudanças, gerar o script de migração DDL, ou implementar os serviços básicos e testes. Diga qual desses passos quer que eu execute em seguida.
