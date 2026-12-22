namespace SddEstudo;

public sealed class Conta
{
    private sealed record TransferenciaIdempotente(
        Movimentacao Movimentacao,
        Guid ContaDestinoId,
        decimal Valor);

    private readonly TimeProvider _timeProvider;
    private readonly List<Movimentacao> _movimentacoes = [];
    private readonly Dictionary<string, TransferenciaIdempotente> _transferenciasPorChave = [];
    private readonly object _syncRoot = new();
    private long _proximaSequencia;

    public Conta(Cliente titular, TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(titular);

        Id = Guid.NewGuid();
        Titular = titular;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public Guid Id { get; }

    public Cliente Titular { get; }

    public decimal Saldo { get; private set; }

    public IReadOnlyList<Movimentacao> Extrato =>
        _movimentacoes
            .OrderBy(movimentacao => movimentacao.DataHora)
            .ThenBy(movimentacao => movimentacao.Sequencia)
            .ToArray();

    public static Conta Criar(Cliente titular) => new(titular);

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(valor),
                valor,
                "O valor do depósito deve ser maior que zero.");
        }

        lock (_syncRoot)
        {
            var novoSaldo = Saldo + valor;
            var movimentacao = new Movimentacao(
                Guid.NewGuid(),
                TipoMovimentacao.Deposito,
                "Origem externa: depósito simulado",
                $"Conta {Id:D}",
                valor,
                _timeProvider.GetUtcNow(),
                _proximaSequencia++);

            _movimentacoes.Add(movimentacao);
            Saldo = novoSaldo;
        }
    }

    public Movimentacao Transferir(
        Conta destino,
        decimal valor,
        string chaveIdempotencia)
    {
        ArgumentNullException.ThrowIfNull(destino);

        if (valor <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(valor),
                valor,
                "O valor da transferência deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(chaveIdempotencia))
        {
            throw new ArgumentException(
                "A chave de idempotência é obrigatória.",
                nameof(chaveIdempotencia));
        }

        if (ReferenceEquals(this, destino))
        {
            throw new ArgumentException(
                "A conta de destino deve ser diferente da conta de origem.",
                nameof(destino));
        }

        var chaveNormalizada = chaveIdempotencia.Trim();
        var primeiraConta = Id.CompareTo(destino.Id) <= 0 ? this : destino;
        var segundaConta = ReferenceEquals(primeiraConta, this) ? destino : this;

        lock (primeiraConta._syncRoot)
        {
            lock (segundaConta._syncRoot)
            {
                if (_transferenciasPorChave.TryGetValue(
                        chaveNormalizada,
                        out var transferenciaExistente))
                {
                    if (transferenciaExistente.ContaDestinoId != destino.Id ||
                        transferenciaExistente.Valor != valor)
                    {
                        throw new InvalidOperationException(
                            "A chave de idempotência já foi usada com dados diferentes.");
                    }

                    return transferenciaExistente.Movimentacao;
                }

                if (Saldo < valor)
                {
                    throw new InvalidOperationException("Saldo insuficiente.");
                }

                var dataHora = _timeProvider.GetUtcNow();
                var idTransferencia = Guid.NewGuid();
                var origem = $"Conta {Id:D}";
                var destinoTexto = $"Conta {destino.Id:D}";

                var movimentacaoOrigem = new Movimentacao(
                    idTransferencia,
                    TipoMovimentacao.Transferencia,
                    origem,
                    destinoTexto,
                    valor,
                    dataHora,
                    _proximaSequencia++,
                    chaveNormalizada);

                var movimentacaoDestino = new Movimentacao(
                    idTransferencia,
                    TipoMovimentacao.Transferencia,
                    origem,
                    destinoTexto,
                    valor,
                    dataHora,
                    destino._proximaSequencia++,
                    chaveNormalizada);

                Saldo -= valor;
                destino.Saldo += valor;
                _movimentacoes.Add(movimentacaoOrigem);
                destino._movimentacoes.Add(movimentacaoDestino);
                _transferenciasPorChave.Add(
                    chaveNormalizada,
                    new TransferenciaIdempotente(
                        movimentacaoOrigem,
                        destino.Id,
                        valor));

                return movimentacaoOrigem;
            }
        }
    }

    public Movimentacao Transferir(
        Conta destino,
        decimal valor,
        Guid chaveIdempotencia)
    {
        if (chaveIdempotencia == Guid.Empty)
        {
            throw new ArgumentException(
                "A chave de idempotência é obrigatória.",
                nameof(chaveIdempotencia));
        }

        return Transferir(destino, valor, chaveIdempotencia.ToString("D"));
    }
}
