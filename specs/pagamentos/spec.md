# Spec: Plataforma de Pagamentos (simulacao)

## 1. O que e

Plataforma ficticia de pagamentos para estudo de SDD: cliente com
conta, saldo, extrato, transferencia entre contas, limites e auditoria.

## 2. Requisitos

- R1. Cliente se cadastra com documento valido e ganha uma conta.
  - R1.1. O documento e guardado normalizado, contendo somente os digitos,
    sem pontuacao ou mascara.
  - R1.2. Documento com letras e recusado, ainda que seus digitos atendam
    aos calculos de validacao.
  - R1.3. Documento recusado informa um motivo especifico: vazio, tamanho
    errado, digitos iguais ou digito verificador errado.
- R2. Conta tem saldo e extrato de movimentacoes.
- R3. Transferencia move valor entre contas de forma atomica:
  ou sai de uma e entra na outra, ou nao acontece nada.
  - R3.1. Repetir a mesma chave de idempotencia somente devolve a
    transferencia original quando conta de destino e valor forem iguais.
    Reusar a chave com destino ou valor diferente e erro explicito.
- R4. Limite diario por conta barra transferencia acima do teto.
- R5. Toda movimentacao gera registro de auditoria.

## 3. Fora do escopo

- Dinheiro real, integracao com banco central, cartao de credito.
- Aplicativo movel. A plataforma e API e biblioteca.
- Antifraude, Pix (incluindo busca por chave) e notificacoes ao cliente
  estao fora do escopo deste estudo.

## 4. Criterios de aceite gerais

- A1. Transferencia valida muda os dois saldos e aparece nos dois
  extratos.
- A2. Transferencia sem saldo e recusada sem mudar saldo nenhum.
- A3. Repetir a mesma transferencia com a mesma chave de
  idempotencia nao cobra duas vezes.
- A4. Transferencia acima do limite diario e recusada com motivo.
- A5. Toda movimentacao tem auditoria correspondente.