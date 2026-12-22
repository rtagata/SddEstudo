# Constitution - Plataforma de Pagamentos (simulacao)

Regras que nenhuma tarefa, prazo ou pedido pode quebrar:

1. Dinheiro nunca some nem aparece: toda movimentacao tem origem,
   destino e valor, e a soma fecha.
2. Toda transferencia gera registro de auditoria imutavel.
3. Saldo nunca fica negativo por transferencia comum.
4. Operacao repetida com a mesma chave de idempotencia nao cobra
   duas vezes.
5. Segredo, senha e dado pessoal real nunca entram no repositorio.
6. Mudanca de regra de negocio primeiro muda a spec, depois o codigo.