# AGENTS.md - Manual de retomada

Voce esta entrando neste projeto sem contexto da conversa anterior.
Siga esta ordem antes de codar qualquer coisa:

1. Leia `STATE.md`: onde o trabalho parou e qual e a proxima tarefa.
2. Leia `docs/constitution.md`: regras que nunca podem ser quebradas.
3. Leia `specs/pagamentos/spec.md`: o que o sistema tem que fazer.
4. Leia `specs/pagamentos/tasks.md`: a tarefa atual, dependencias e
   criterio de aceite.
5. Confira a realidade: `git status` e os testes. Se o STATE disser
   uma coisa e o repositorio mostrar outra, o repositorio vence e o
   STATE deve ser corrigido.
6. Diga em voz alta onde parou e qual e a proxima tarefa. So entao code.

## Regras de trabalho

- Uma tarefa por vez, na ordem das dependencias.
- Em ponto de decisao em aberto, quando a spec nao define o que fazer
  e a escolha altera comportamento, regra de negocio ou desenho, pare
  e pergunte ao desenvolvedor antes de implementar. Apresente as opcoes e a
  consequencia de cada uma. Somente detalhes internos sem efeito
  visivel podem ser decididos pela assistente.
- Tarefa so vira `done` com evidencia: teste passando ou commit.
  Checkbox marcado sem evidencia nao conta.
- Ao terminar uma tarefa, atualize `tasks.md` e `STATE.md` no mesmo
  commit do codigo.
- Decisao tecnica importante vira arquivo em `docs/decisions/`.
- Duvida de requisito volta para a spec antes de virar codigo.
- Segredo nunca entra no repositorio.