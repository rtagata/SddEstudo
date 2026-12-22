# Tasks: Plataforma de Pagamentos

Status possiveis: todo, doing, done, blocked.
Done exige evidencia: teste passando ou commit.

| ID | Tarefa | Depende de | Status | Criterio de aceite | Evidencia |
|----|--------|-----------|--------|--------------------|-----------|
| T01 | Criar solucao .NET 10 e projeto de testes | - | done | build e teste vazio passam | `dotnet build SddEstudo.slnx --no-restore`: 0 erros; `dotnet test SddEstudo.slnx --no-build --no-restore`: 1 aprovado |
| T02 | Modelo de cliente com validacao de documento | T01 | done | documento invalido recusado com motivo; documento normalizado; letras recusadas; motivo especifico | `dotnet test SddEstudo.slnx --no-restore`: 8 aprovados |
| T03 | Conta com saldo inicial zero | T02 | todo | conta nova nasce com saldo 0 | |
| T04 | Deposito simulado aumenta saldo | T03 | todo | saldo sobe e extrato registra | |
| T05 | Extrato lista movimentacoes em ordem | T04 | todo | extrato bate com as movimentacoes | |
| T06 | Transferencia entre contas | T05 | todo | A1 da spec | |
| T07 | Transferencia sem saldo recusada | T06 | todo | A2 da spec | |
| T08 | Idempotencia na transferencia | T06 | todo | A3 da spec | |
| T09 | Limite diario por conta | T06 | todo | A4 da spec | |
| T10 | Antifraude segura valor suspeito | T09 | todo | transferencia segurada nao move saldo | |
| T11 | Chave Pix simulada por e-mail | T03 | todo | chave acha a conta certa | |
| T12 | Pix simulado transfere por chave | T06, T11 | todo | A1 via chave | |
| T13 | Auditoria de toda movimentacao | T06 | todo | A5 da spec | |
| T14 | Notificacao ao cliente | T13 | todo | cliente recebe aviso da movimentacao | |
| T15 | README e modelo reutilizavel | T14 | todo | retomada provada por sessao nova | |