# STATE - onde paramos

Ultima atualizacao: 2026-12-22, T02 concluida.

## Onde estamos

Criada a solucao .NET 10 `SddEstudo.slnx`, com a biblioteca
`src/SddEstudo` e o projeto de testes `tests/SddEstudo.Tests`.
O modelo `Cliente` valida CPF e rejeita documento invalido com
motivo explicito.

## Proxima tarefa

T03: conta com saldo inicial zero.

## Evidencias

- T01 criada a solucao .NET 10 e os projetos de biblioteca/testes.
- `dotnet build SddEstudo.slnx --no-restore`: passou com 0 erros.
- `dotnet test SddEstudo.slnx --no-build --no-restore`: 1 teste aprovado.
- T02 criada a validacao de CPF no modelo `Cliente`.
- `dotnet test SddEstudo.slnx --no-restore`: passou com 5 testes aprovados.
- `dotnet build SddEstudo.slnx --no-restore`: passou com 0 erros.

## Armadilhas conhecidas

- Nenhuma ainda. Quando uma sessao tropecar na retomada, a correcao
  entra aqui e no AGENTS.md.