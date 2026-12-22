# SddEstudo

Este projeto usa Spec-Driven Development (SDD) para estudar uma plataforma
ficticia de pagamentos em .NET 10.

## Metodo SDD usado

O desenvolvimento foi separado em papelada, execucao e aprovacao:

1. A **constitution** fixa regras que nunca podem ser quebradas.
2. A **spec** define requisitos e criterios de aceite observaveis.
3. O **plan** registra a ordem das fases.
4. O **tasks** transforma o plano em uma tarefa por vez.
5. O **STATE** permite retomar o projeto sem depender do contexto da conversa.
6. O codigo só é alterado depois da especificacao necessária estar registrada.
7. O teste confirma o criterio da tarefa.
8. `tasks.md` e `STATE.md` registram a evidencia.
9. O desenvolvedor aprova antes da próxima tarefa.

O ciclo usado foi **mandar-fazer-conferir-aprovar**. Uma instrução mandava
a IA executar uma tarefa; a IA implementava e testava; o resultado era
conferido pelo desenvolvedor; somente com aprovação a sessão avançava.

## Interrupcao forçada comprovada

A retomada foi exercitada explicitamente. Ao iniciar uma nova sessão,
a IA recebeu o comando de ler `AGENTS.md` e `STATE.md`, reconferir a
spec e os testes, e identificar a próxima tarefa. A sessão confirmou
que havia parado em T03 e continuou em T04. Isso provou que o estado
de retomada funciona independentemente da conversa anterior.

## Comando zero: gerando a papelada

```text
Quero iniciar um projeto usando Spec-Driven Development.
Crie a papelada de retomada antes de qualquer código:
1. AGENTS.md: manual de retomada — ordem de leitura
(STATE.md, constitution, spec, tasks), conferir git status e
testes com o repositório vencendo sobre o STATE, dizer onde
parou antes de codar; regras de trabalho: uma tarefa por vez
na ordem das dependências, done só com evidência, atualizar
tasks.md e STATE.md no mesmo commit do código, decisão
técnica vira arquivo em docs/decisions/, dúvida de requisito
volta para a spec, segredo nunca no repositório; em ponto de
decisão em aberto que muda comportamento, regra de negócio ou
desenho, pare e pergunte ao desenvolvedor com opções e
consequências.
2. docs/constitution.md: regras invioláveis do projeto.
3. specs/<nome>/spec.md: requisitos com IDs, fora de escopo e
critérios de aceite observáveis.
4. specs/<nome>/plan.md: fases em ordem, com dependências.
5. specs/<nome>/tasks.md: uma tarefa por linha, com status,
dependência, critério de aceite e evidência exigida.
6. STATE.md: onde parou, próxima tarefa, evidências e
decisões fechadas.
Não escreva código nesta etapa, só a papelada. Commit ao
final e pare para minha aprovação.
```

Este comando roda uma vez, no nascimento do projeto, e os comandos 1 a 7
pressupõem que a papelada já exista.

## Comandos usados no estudo

### 1. Execução controlada de tarefas

Este comando foi usado em T01, T02, T03 e na retomada da T04:

```text
Leia AGENTS.md e STATE.md. Execute a próxima tarefa de
specs/pagamentos/tasks.md seguindo a spec e a constitution.
Ao terminar, rode os testes, atualize tasks.md e STATE.md
com a evidência, e me diga o que fez e qual é a próxima
tarefa. Não avance para a tarefa seguinte sem minha
aprovação.
```

### 2. Registro de documento antes da correção

```text
Na conferência da T02 surgiram três decisões em aberto.
Registre na spec, em specs/pagamentos/spec.md, como requisitos:
1. Documento é guardado normalizado, só dígitos, sem máscara.
2. Documento com letras é recusado, mesmo que os dígitos fechem.
3. Motivo de recusa é específico: vazio, tamanho errado,
dígitos iguais ou dígito verificador errado.
Atualize também STATE.md registrando a decisão e a data.
Não altere código nesta tarefa, só a papelada. Commit ao final
e pare para minha aprovação.
```

```text
A spec ganhou os requisitos R1.1, R1.2 e R1.3 na
conferência da T02. Antes de avançar para a T03, corrija o
código para obedecer os três, adicione testes provando cada
regra, rode a suíte inteira, atualize tasks.md e STATE.md com
a evidência, commit ao final e pare para minha aprovação.
Não execute a T03 ainda.
```

### 3. Enxugamento do escopo

```text
Vamos enxugar o escopo do estudo para 6 tarefas no total.
Atualize specs/pagamentos/tasks.md, plan.md e spec.md:
T01 fundação e T02 cliente ficam como estão, concluídas.
T03 conta, depósito e extrato. T04 transferência entre contas,
recusa sem saldo e idempotência. T05 limite diário e auditoria.
T06 fechamento com README e modelo reutilizável. Registre em
spec.md que antifraude, Pix e notificação saíram do escopo do
estudo. Atualize STATE.md com a decisão, a data e a próxima
tarefa T03. Não altere código. Commit ao final e pare para
minha aprovação.
```

### 4. Correção do relógio

```text
Na conferência da T03, o relógio está direto no código
(DateTimeOffset.UtcNow). Antes de fechar a T03, corrija:
a Conta recebe um TimeProvider opcional no construtor, usando
TimeProvider.System como padrão, e a data da movimentação vem
dele. Adicione um teste com relógio falso provando que a
movimentação guarda a data controlada. Rode a suíte inteira,
atualize tasks.md e STATE.md com a evidência, commit ao final
e pare para minha aprovação. Não avance para a T04.
```

### 5. Idempotência igual produção

```text
Na conferência da T04 surgiu uma decisão em aberto sobre
idempotência. Registre na spec, em specs/pagamentos/spec.md:
reusar a mesma chave de idempotência com valor ou conta de
destino diferente da transferência original é erro explícito,
não repetição silenciosa. Depois corrija o código para
obedecer: mesma chave e mesmos dados devolve a transferência
original; mesma chave com dados diferentes recusa com motivo.
Adicione testes provando os dois casos, rode a suíte inteira,
atualize tasks.md e STATE.md com a evidência, commit ao final
e pare para minha aprovação. Não avance para a T05.
```

### 6. Regra de ponto de decisão

```text
Adicione ao AGENTS.md uma regra de trabalho: em ponto de
decisão em aberto, onde a spec não diz o que fazer e a escolha
muda comportamento, regra de negócio ou desenho, pare e
pergunte ao desenvolvedor antes de implementar, apresentando
as opções e a consequência de cada uma. Só decida sozinha o
que for detalhe interno sem efeito visível. Registre a regra
no STATE.md com a data, commit ao final e pare para aprovação.
```

### 7. Mudança do limite diário

```text
Mudança de requisito antes da T05. Registre primeiro na spec,
em specs/pagamentos/spec.md, com data e motivo: o limite
diário é de R$ 1.000 por conta de origem, somando as
transferências enviadas no dia pelo relógio injetado;
transferência que estoura o teto é recusada inteira, sem
valor parcial e sem mudar saldo, com motivo; toda
movimentação gera registro de auditoria imutável. Depois
execute a T05 obedecendo a regra nova, com testes provando:
dentro do teto passa, estourando recusa sem mudar saldo,
virando o dia pelo relógio falso o limite libera, e auditoria
existe para depósito e transferência. Rode a suíte inteira,
atualize tasks.md e STATE.md com a evidência, commit ao final
e pare para minha aprovação. Não avance para a T06.
```

## Modelo reutilizável da papelada

Copie esta estrutura para iniciar outro projeto:

```text
AGENTS.md
STATE.md
docs/
  constitution.md
specs/
  <nome-do-estudo>/
    spec.md
    plan.md
    tasks.md
```

### `AGENTS.md`

Instrui a retomada: ordem de leitura, regras permanentes, confirmação do
estado real e regra de interromper para decisão aberta.

### `docs/constitution.md`

Lista regras que nenhuma tarefa pode quebrar. Mudanças de regra de
negócio devem começar na spec.

### `specs/<nome>/spec.md`

Define o problema, requisitos com IDs, regras detalhadas, fora do escopo
e critérios de aceite. Toda mudança de requisito deve ser registrada aqui
antes do código.

### `specs/<nome>/plan.md`

Ordena as fases e declara dependências.

### `specs/<nome>/tasks.md`

Mantém uma linha por tarefa com status, dependência, critério de aceite
e evidência executável.

### `STATE.md`

Resume o estado atual, próxima tarefa, progresso, decisões fechadas e
evidências. Deve ser corrigido pela realidade do repositório em retomadas.

## Como rodar

Na raiz do projeto, execute:

```text
dotnet test SddEstudo.slnx
```

A biblioteca fica em `src/` e os testes ficam em `tests/`.
A solução contém o projeto da biblioteca `SddEstudo` e o projeto de testes
`SddEstudo.Tests`.

A suíte prova:

- criação da solução e o projeto de testes;
- cadastro de cliente com documento válido, normalização e recusas
  específicas;
- conta com saldo zero, depósitos positivos e extrato cronológico;
- transferência válida entre contas, recusa sem saldo e idempotência;
- limite diário de R$ 1.000 por conta de origem com reset ao virar o dia;
- auditoria de depósitos e transferências;
- uso de `TimeProvider` injetado para testar data e virada do dia.

## Comandos de retomada

No início de uma sessão, use:

```text
Leia AGENTS.md e STATE.md. Execute a próxima tarefa de
<arquivo-de-tasks> seguindo a spec e a constitution.
Ao terminar, rode os testes, atualize tasks.md e STATE.md
com a evidência, e me diga o que fez e qual é a próxima
tarefa. Não avance para a tarefa seguinte sem minha
aprovação.
```

No final de uma sessão, a evidência mínima é o teste ou build aprovado,
o diff conferido e o commit com `tasks.md` e `STATE.md` atualizados.
