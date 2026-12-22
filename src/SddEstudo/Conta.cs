namespace SddEstudo;

public sealed class Conta
{
    private readonly TimeProvider _timeProvider;
    private readonly List<Movimentacao> _movimentacoes = [];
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
