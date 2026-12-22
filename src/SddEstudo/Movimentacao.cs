namespace SddEstudo;

public enum TipoMovimentacao
{
    Deposito,
    Transferencia
}

public sealed record Movimentacao
{
    internal Movimentacao(
        Guid id,
        TipoMovimentacao tipo,
        string origem,
        string destino,
        decimal valor,
        DateTimeOffset dataHora,
        long sequencia,
        string? chaveIdempotencia = null)
    {
        Id = id;
        Tipo = tipo;
        Origem = origem;
        Destino = destino;
        Valor = valor;
        DataHora = dataHora;
        Sequencia = sequencia;
        ChaveIdempotencia = chaveIdempotencia;
    }

    public Guid Id { get; }

    public TipoMovimentacao Tipo { get; }

    public string Origem { get; }

    public string Destino { get; }

    public decimal Valor { get; }

    public DateTimeOffset DataHora { get; }

    public string? ChaveIdempotencia { get; }

    internal long Sequencia { get; }
}
