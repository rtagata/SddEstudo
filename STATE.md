# STATE - onde paramos

Ultima atualizacao: 2026-12-22, decisao de requisitos da T02 registrada.

## Onde estamos

Criada a solucao .NET 10 `SddEstudo.slnx`, com a biblioteca
`src/SddEstudo` e o projeto de testes `tests/SddEstudo.Tests`.
O modelo `Cliente` valida CPF e rejeita documento invalido com
motivo explicito.
As regras de documento foram fechadas em 2026-12-22:
o documento sera guardado normalizado, apenas com digitos;
letras invalidam o documento mesmo se os digitos forem validos;
a recusa tera motivo especifico: vazio, tamanho errado,
digitos iguais ou digito verificador errado.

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