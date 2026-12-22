# Tasks: Plataforma de Pagamentos

Status possiveis: todo, doing, done, blocked.
Done exige evidencia: teste passando ou commit.

| ID | Tarefa | Depende de | Status | Criterio de aceite | Evidencia |
|----|--------|-----------|--------|--------------------|-----------|
| T01 | Criar solucao .NET 10 e projeto de testes | - | done | build e teste vazio passam | `dotnet build SddEstudo.slnx --no-restore`: 0 erros; `dotnet test SddEstudo.slnx --no-build --no-restore`: 1 aprovado |
| T02 | Modelo de cliente com validacao de documento | T01 | done | documento invalido recusado com motivo; documento normalizado; letras recusadas; motivo especifico | `dotnet test SddEstudo.slnx --no-restore`: 8 aprovados |
| T03 | Conta, deposito e extrato | T02 | done | conta nasce com saldo 0; deposito atualiza saldo e extrato; extrato lista movimentacoes em ordem | `dotnet test SddEstudo.slnx --no-restore`: 14 aprovados, incluindo data controlada por TimeProvider falso |
| T04 | Transferencia, recusa sem saldo e idempotencia | T03 | done | A1, A2 e A3 da spec | `dotnet test SddEstudo.slnx --no-restore`: 23 aprovados; cobertura inclui repeticao fiel e conflito de chave |
| T05 | Limite diario e auditoria | T04 | done | A4 e A5 da spec | `dotnet test SddEstudo.slnx --no-restore`: 27 aprovados; cobertura inclui teto, dia novo e auditoria |
| T06 | Fechamento com README e modelo reutilizavel | T05 | done | README e modelo permitem retomar o estudo em nova sessao | `dotnet test SddEstudo.slnx --no-restore`: 27 aprovados; README documenta método SDD, os comandos exatos, como rodar e modelo reutilizável |