# STATE - onde paramos

Ultima atualizacao: 2026-12-22, T06 concluida.

Em 2026-12-22 foi registrada em AGENTS.md a regra de decisao:
quando a spec nao responder uma escolha que altera comportamento,
regra de negocio ou desenho, a assistente deve apresentar as opcoes
ao desenvolvedor com suas consequencias e parar para confirmar. Detalhes
internos sem efeito visivel podem ser decididos autonomamente.

## Onde estamos

Criada a solucao .NET 10 `SddEstudo.slnx`, com a biblioteca
`src/SddEstudo` e o projeto de testes `tests/SddEstudo.Tests`.
O modelo `Cliente` valida CPF e rejeita documento invalido com
motivo explicito.
`Conta` pertence a um cliente, inicia com saldo zero e registra
depositos positivos no extrato cronologico. A conta recebe um
`TimeProvider` opcional, padrao `TimeProvider.System`, para datar
movimentacoes.
T04 implementa transferencia atomica, recusa sem saldo e idempotencia.
A mesma chave devolve a transferencia original quando destino e valor
sao iguais; destino ou valor diferente recusa explicitamente.
T05 implementa o limite diario de R$ 1.000,00 por conta de origem,
somando transferencias enviadas no dia pelo relogio injetado.
Estouro recusa integralmente sem alterar saldos; virar o dia libera
novamente o limite. Depositos e transferencias geram auditoria imutavel.
As regras de documento foram fechadas em 2026-12-22:
o documento sera guardado normalizado, apenas com digitos;
letras invalidam o documento mesmo se os digitos forem validos;
a recusa tera motivo especifico: vazio, tamanho errado,
digitos iguais ou digito verificador errado.
Em 2026-12-22, o escopo foi reduzido para seis tarefas.
Antifraude, Pix e notificacoes foram retirados do escopo do estudo.
T03 agora agrupa conta, deposito e extrato; T04 agrupa transferencia,
recusa sem saldo e idempotencia; T05 agrupa limite diario e auditoria;
T06 e o fechamento com README e modelo reutilizavel.

## Proxima tarefa

Nenhuma. Todas as tarefas T01 a T06 foram concluídas.

## Evidencias

- T01 criada a solucao .NET 10 e os projetos de biblioteca/testes.
- `dotnet build SddEstudo.slnx --no-restore`: passou com 0 erros.
- `dotnet test SddEstudo.slnx --no-build --no-restore`: 1 teste aprovado.
- T02 criada a validacao de CPF no modelo `Cliente`.
- `dotnet test SddEstudo.slnx --no-restore`: passou com 5 testes aprovados.
- `dotnet build SddEstudo.slnx --no-restore`: passou com 0 erros.
- Em correção posterior à conferência, `Cliente.Documento` passou a guardar somente dígitos.
- Letras foram adicionadas ao conjunto de recusas, com motivo específico.
- Motivos específicos cobertos: vazio, tamanho errado, dígitos iguais e dígito verificador errado.
- `dotnet test SddEstudo.slnx --no-restore`: passou com 8 testes aprovados.
- T03 criou conta com saldo inicial zero, deposito validado e extrato cronologico.
- O teste com relogio falso confirma a data da movimentacao pelo `TimeProvider`.
- `dotnet test SddEstudo.slnx --no-restore`: passou com 14 testes aprovados.
- T04 criou transferencia atomica, recusa sem saldo e idempotencia.
- Mesma chave com mesmos dados devolve a movimentacao original.
- Mesma chave com valor ou destino diferente recusa explicitamente.
- `dotnet test SddEstudo.slnx --no-restore`: passou com 23 testes aprovados.
- T05 criou limite diario de R$ 1.000,00 e auditoria imutavel.
- Testes confirmam dentro do teto, estouro sem mudança de saldo,
  liberacao no dia seguinte pelo relogio falso e auditoria de
  deposito e transferencia.
- `dotnet test SddEstudo.slnx --no-restore`: passou com 27 testes aprovados.
- T06 fechou o estudo no README com o método SDD, ciclos de
  mando, interrupção comprovada, correções de requisito e modelo
  reutilizável da papelada.
- Ajustes finais de T06: comandos 2 a 7 registrados literalmente
  em blocos copiáveis, com os textos exatos dos comandos fornecidos,
  e seção de como rodar com estrutura src/tests e cobertura da suíte.
- README ganhou o "Comando zero: gerando a papelada", executado uma vez
  no nascimento do projeto; os comandos 1 a 7 pressupõem a papelada existente.

## Armadilhas conhecidas

- Nenhuma ainda. Quando uma sessao tropecar na retomada, a correcao
  entra aqui e no AGENTS.md.