# Spec: Plataforma de Pagamentos (simulacao)

## 1. O que e

Plataforma ficticia de pagamentos para estudo de SDD: cliente com
conta, saldo, extrato, transferencia entre contas, Pix simulado,
limites, antifraude simples, notificacoes e auditoria.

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
- R4. Pix simulado usa chave (e-mail ou telefone) para achar a conta.
- R5. Limite diario por conta barra transferencia acima do teto.
- R6. Antifraude simples segura transferencia suspeita para revisao.
- R7. Toda movimentacao gera auditoria e notificacao ao cliente.

## 3. Fora do escopo

- Dinheiro real, integracao com banco central, cartao de credito.
- Aplicativo movel. A plataforma e API e biblioteca.

## 4. Criterios de aceite gerais

- A1. Transferencia valida muda os dois saldos e aparece nos dois
  extratos.
- A2. Transferencia sem saldo e recusada sem mudar saldo nenhum.
- A3. Repetir a mesma transferencia com a mesma chave de
  idempotencia nao cobra duas vezes.
- A4. Transferencia acima do limite diario e recusada com motivo.
- A5. Toda movimentacao tem auditoria correspondente.