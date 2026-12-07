# Integração da classe servidora com a consulta de limite contratado consolidado

## 1. Objetivo

Esta implementação disponibiliza, por meio da classe servidora `Blesxqxn`, a consulta do limite contratado consolidado criada no componente `Blessexn`.

O consumidor é um programa batch do BUX. Como o BUX trabalha com uma área de comunicação posicional, a classe servidora atua como adaptadora entre dois contratos:

- entrada e saída do BUX em um buffer fixo de 10.000 posições;
- entrada e saída da regra de negócio por meio de `TOConsultaLimiteContratadoConsolidado`.

O serviço consolida os limites dos seguintes produtos:

1. Cheque Especial;
2. Crédito 1 Minuto;
3. Cartão de Crédito;
4. Banricompras;
5. total consolidado dos quatro produtos.

## 2. Componentes envolvidos

| Componente | Responsabilidade |
|---|---|
| `Blesxqxn_Servidor.cs` | Receber a chamada do BUX, autenticar o chamador e encaminhar o buffer e o nome do programa cliente. |
| `Blesxqxn_RegraNegocio.cs` | Identificar a versão e o pedido, selecionar o pedido `05` e acionar seu tratador. |
| `Blesxqxn_PedidoLimiteContratadoConsolidado.cs` | Converter o buffer em TO, chamar a regra consolidada e converter o retorno novamente para o leiaute BUX. |
| `Blesxqxn_AreaControle.cs` | Definir a estrutura fixa de 10.000 posições da comunicação. Não precisou ser alterada. |
| `Blesxqxn_BufferVersao.cs` | Encapsular a `AreaControle`. Não precisou ser alterada. |
| `Blesxqxn_IBufferVersao.cs` | Definir o contrato do buffer. Não precisou ser alterada. |
| `Blessexn.ConsultaLimiteContratadoConsolidado` | Executar as consultas dos produtos e devolver os valores separados e consolidados. |
| `TOConsultaLimiteContratadoConsolidado` | Transportar CPF, agência, espécie, conta e os limites retornados. |

O código do novo tratador está em:

`pgm/Blesxqxn_PedidoLimiteContratadoConsolidado.cs`

## 3. Fluxo da chamada

```mermaid
sequenceDiagram
    participant BUX as Batch BUX
    participant SRV as Blesxqxn.Servidor
    participant RN as Blesxqxn.RegraNegocio
    participant PED as Pedido 05
    participant LIM as Blessexn.ConsultaLimiteContratadoConsolidado

    BUX->>SRV: buffer de 10.000 posições + xumspgmclientec08
    SRV->>RN: ReceptorBuffer(..., xumspgmclientec08)
    RN->>RN: identifica versão 01 e pedido 05
    RN->>PED: Executar(nome do batch, buffer, referências de retorno)
    PED->>PED: converte posições em TO
    PED->>LIM: Consultar(TOConsultaLimiteContratadoConsolidado)
    LIM-->>PED: Retorno<TOConsultaLimiteContratadoConsolidado>
    PED->>PED: formata cinco valores em campos de 15 posições
    PED-->>RN: buffer e códigos de retorno preenchidos
    RN-->>SRV: resultado processado
    SRV-->>BUX: área de comunicação atualizada
```

### 3.1 Nome do programa chamador

O nome real do batch não é gravado na área de dados. Ele já é recebido pela classe `Servidor` no parâmetro:

```csharp
String xumspgmclientec08
```

O parâmetro é encaminhado separadamente para `ReceptorBuffer`, depois para o processamento da versão e, por fim, para o pedido `05`.

Isso evita reservar posições do buffer para uma informação que já faz parte da assinatura da chamada e permite identificar nos logs qual programa consumiu o serviço.

## 4. Alteração na classe `Servidor`

A chamada de `ReceptorBuffer` passou a encaminhar também `xumspgmclientec08`:

```csharp
regraNegocio.ReceptorBuffer(
    ref xumsversaopgmsrvc02,
    ref xumsretusuc02,
    ref xumsdadosc10000,
    xumstamdadosb31,
    xumspgmclientec08);
```

A classe `Servidor` permanece responsável somente pela comunicação, autenticação e orquestração. A consulta e a transformação dos dados não foram colocadas nela.

## 5. Alteração na classe `RegraNegocio`

O método `ReceptorBuffer` passou a receber o nome do programa cliente:

```csharp
public void ReceptorBuffer(
    ref String xumsversaopgmsrvc02,
    ref String xumsretusuc02,
    ref String xumsdadosc10000,
    Int64 xumstamdadosb31,
    String xumspgmclientec08)
```

Esse parâmetro é encaminhado para o tratamento da versão `01`. No `switch` de pedidos, foi incluído o pedido `05`, responsável por:

- obter o nome do batch chamador;
- registrar o início da chamada;
- instanciar `PedidoLimiteContratadoConsolidado` pela infraestrutura;
- executar a adaptação e a consulta;
- devolver o buffer preenchido.

O código `05` deve permanecer reservado para esta operação no contrato da classe servidora.

## 6. Estrutura da área de comunicação

A estrutura existente foi reaproveitada sem alterações:

| Campo | Tamanho | Posição absoluta | Descrição |
|---|---:|---:|---|
| Versão | 2 | 0 a 1 | Versão do contrato. Para este fluxo, `01`. |
| Pedido | 2 | 2 a 3 | Operação solicitada. Para esta consulta, `05`. |
| Código de retorno | 3 | 4 a 6 | Resultado interno do pedido. |
| Área de dados | 9.993 | 7 a 9.999 | Entrada ou saída específica do pedido. |
| **Total** | **10.000** | **0 a 9.999** | Tamanho completo da comunicação. |

## 7. Leiaute de entrada do pedido 05

O novo pedido lê os dados de identificação do cliente nas posições abaixo:

| Campo | Posição absoluta inicial | Posição absoluta final | Tamanho | Conversão para o TO |
|---|---:|---:|---:|---|
| CPF | 7 | 17 | 11 | `String` |
| Agência | 18 | 21 | 4 | `Int16` |
| Espécie | 22 | 23 | 2 | `Int16` |
| Conta | 24 | 31 | 8 | `Int32` |

Não existem separadores entre os campos.

Exemplo apenas para visualização:

```text
Versão Pedido Retorno CPF         Agência Espécie Conta
01     05     ---     12345678901 0100    01      00123456
```

Representação efetivamente enviada no buffer:

```text
0105---1234567890101000100123456
```

### 7.1 Validações de entrada

Antes da consulta, o pedido verifica:

- se `BufferVersao` foi informado;
- se `AreaControle` foi criada;
- se o buffer possui tamanho suficiente para alcançar o fim do campo conta;
- se o nome do programa batch foi informado;
- se os campos numéricos podem ser convertidos para seus respectivos tipos.

Falhas de conversão ou estrutura são tratadas como exceção geral do pedido.

## 8. Transformação do buffer em TO

O método `MontarEntrada` extrai cada campo com `Substring`, remove espaços laterais e preenche o TO:

```csharp
TOConsultaLimiteContratadoConsolidado entrada =
    new TOConsultaLimiteContratadoConsolidado();

entrada.Cpf = cpf;
entrada.Agencia = Convert.ToInt16(agencia, CultureInfo.InvariantCulture);
entrada.Especie = Convert.ToInt16(especie, CultureInfo.InvariantCulture);
entrada.Conta = Convert.ToInt32(conta, CultureInfo.InvariantCulture);
```

O CPF é necessário para consultar os limites dos produtos BLE. Agência, espécie e conta identificam a conta corrente e são utilizadas na consulta de Banricompras.

Após a montagem, a chamada é feita pela infraestrutura:

```csharp
Blessexn.ConsultaLimiteContratadoConsolidado rnConsulta =
    this.Infra.InstanciarRN<Blessexn.ConsultaLimiteContratadoConsolidado>();

Retorno<TOConsultaLimiteContratadoConsolidado> retorno =
    rnConsulta.Consultar(entrada);
```

## 9. Dados retornados pela regra consolidada

Em caso de sucesso, o mesmo tipo de TO contém:

| Propriedade | Conteúdo |
|---|---|
| `LimiteChequeEspecial` | Limite contratado vigente de Cheque Especial. |
| `LimiteCreditoUmMinuto` | Limite contratado vigente de Crédito 1 Minuto. |
| `LimiteCartaoCredito` | Limite contratado vigente de Cartão de Crédito. |
| `LimiteBanricompras` | Limite devolvido pelo canal BQI de Banricompras. |
| `LimiteTotalConsolidado` | Soma consolidada dos quatro limites. |

Quando um produto não possui limite contratado, sua regra de origem devolve zero para esse produto. Assim, o campo continua presente no buffer com quinze zeros.

## 10. Transformação do TO para o leiaute BUX

O método `MontarSucesso` lê os cinco valores decimais do TO, formata cada um em um campo fixo de 15 posições e concatena os resultados na ordem contratada.

### 10.1 Regra monetária

Cada valor possui:

- exatamente 15 caracteres;
- somente algarismos;
- duas casas decimais implícitas;
- zeros à esquerda;
- nenhum ponto ou vírgula.

Exemplos:

| Valor decimal | Valor enviado ao BUX |
|---:|---|
| `0,00` | `000000000000000` |
| `1,00` | `000000000000100` |
| `100,00` | `000000000010000` |
| `1234,56` | `000000000123456` |

Para realizar a conversão, o valor é multiplicado por 100, arredondado com `MidpointRounding.AwayFromZero`, convertido sem separadores e completado com zeros à esquerda.

Valores negativos não são aceitos. Valores cujo resultado ultrapasse 15 posições também causam falha, impedindo truncamento silencioso.

### 10.2 Leiaute de saída

| Campo | Posição absoluta inicial | Posição absoluta final | Tamanho |
|---|---:|---:|---:|
| Limite de Cheque Especial | 7 | 21 | 15 |
| Limite de Crédito 1 Minuto | 22 | 36 | 15 |
| Limite de Cartão de Crédito | 37 | 51 | 15 |
| Limite de Banricompras | 52 | 66 | 15 |
| Limite total consolidado | 67 | 81 | 15 |

Os primeiros 75 caracteres da `AreaControle.Dados` são ocupados pelos valores. O restante da área de 9.993 posições é preenchido com espaços.

Exemplo com os valores `100,00`, `200,00`, `300,00`, `400,00` e total `1.000,00`:

```text
000000000010000000000000020000000000000030000000000000040000000000000100000
```

## 11. Códigos de retorno

### 11.1 Sucesso

No sucesso:

```text
xumsretusuc02            = 00
AreaControle.RetCod      = 000
AreaControle.Dados       = cinco valores formatados + espaços
```

### 11.2 Falha devolvida pela regra de negócio

O identificador da mensagem é normalizado para três posições numéricas. Caso seja inválido, vazio, negativo ou superior a 999, utiliza-se `999`.

```text
AreaControle.RetCod = código com 3 posições
xumsretusuc02       = duas últimas posições do código
AreaControle.Dados  = mensagem para o usuário, limitada a 9.993 posições
```

Exemplo para o código `123`:

```text
AreaControle.RetCod = 123
xumsretusuc02       = 23
```

### 11.3 Exceção não prevista

Em uma exceção geral:

```text
xumsretusuc02       = 99
AreaControle.RetCod = 999
AreaControle.Dados  = ERRO GERAL NO PEDIDO DE LIMITE CONSOLIDADO
```

## 12. Conversão final da estrutura

Após preencher `BufferVersao.AreaControle`, a estrutura é convertida para a representação ANSI esperada pelo chamador.

O método utiliza `Marshal.StructureToPtr` e `Marshal.PtrToStringAnsi`, respeitando o `StructLayout` definido pelas classes existentes. A memória não gerenciada é liberada em um bloco `finally`.

Essa conversão preserva o contrato legado de tamanho fixo e permite devolver ao BUX a estrutura completa em formato textual.

## 13. Logs operacionais

O pedido utiliza `Blesrgxn.RotinasGenericas.GravaLogBle` com a chave:

```text
Blesxqxn_Pedido_Limite_Contratado_Consolidado
```

Pontos registrados:

| Ponto | Informação |
|---|---|
| `00` | Início e nome do programa batch. |
| `10` | Entrada: CPF mascarado, agência, espécie e conta. |
| `20` | Falha devolvida pela regra de negócio. |
| `30` | Sucesso e valor total consolidado. |
| `40` | Finalização normal. |
| `99` | Exceção não prevista. |

O CPF é parcialmente mascarado antes da gravação:

```text
12345678901 -> 123*****901
```

O nome do batch usado no log vem de `xumspgmclientec08`; ele não é fixado no código.

## 14. Dependências do projeto

O projeto servidor precisa referenciar as DLLs que disponibilizam a regra e o TO:

```text
Blessexn.dll
Blebtoxn.dll
```

Em projetos antigos que não incluem arquivos automaticamente, o `.csproj` deve conter:

```xml
<Compile Include="pgm\Blesxqxn_PedidoLimiteContratadoConsolidado.cs" />
```

## 15. Pontos para validação integrada

Antes da publicação, devem ser validados:

1. reserva definitiva do pedido `05` no contrato da classe servidora;
2. montagem do buffer de entrada sem separadores;
3. encaminhamento de `xumspgmclientec08` até o novo pedido;
4. consulta com CPF, agência, espécie e conta reais do ambiente de teste;
5. retorno individual de cada produto;
6. soma do limite total consolidado;
7. formatação de todos os valores em 15 posições;
8. retorno de zero para produtos sem limite;
9. tratamento de falha funcional e exceção geral;
10. existência dos logs nos pontos `00`, `10`, `20`, `30`, `40` e `99`;
11. tamanho final de 10.000 posições após a serialização da estrutura;
12. disponibilidade das versões corretas de `Blessexn.dll` e `Blebtoxn.dll` no ambiente.

## 16. Resumo da solução

O desenvolvimento preservou a estrutura legada da classe servidora e isolou a nova funcionalidade em um tratador próprio. O BUX continua consumindo um contrato posicional, enquanto a regra de negócio trabalha com um TO tipado.

A adaptação ocorre em duas direções:

```text
Buffer BUX -> campos posicionais -> TO -> regra consolidada
regra consolidada -> TO de retorno -> campos monetários -> Buffer BUX
```

Com isso, não foi necessário alterar `AreaControle`, `BufferVersao` ou `IBufferVersao`, e a nova consulta ficou separada das responsabilidades de transporte e autenticação da classe `Servidor`.
