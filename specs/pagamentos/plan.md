# Plan: ordem de construcao

1. Fundacao: solucao .NET 10 e projeto de testes (T01).
2. Modelo de cliente com validacao de documento (T02).
3. Conta, deposito e extrato (T03).
4. Transferencia entre contas, recusa sem saldo e idempotencia (T04).
5. Limite diario e auditoria (T05).
6. Fechamento com README e modelo reutilizavel (T06).

Antifraude, Pix e notificacao estao fora do escopo deste estudo.

Cada fase so comeca quando a anterior tem teste passando e STATE
atualizado. A lista detalhada vive em tasks.md.