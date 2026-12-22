namespace SddEstudo;

public enum TipoMovimentacao
{
    Deposito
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
        long sequencia)
    {
        Id = id;
        Tipo = tipo;
        Origem = origem;
        Destino = destino;
        Valor = valor;
        DataHora = dataHora;
        Sequencia = sequencia;
    }

    public Guid Id { get; }

    public TipoMovimentacao Tipo { get; }

    public string Origem { get; }

    public string Destino { get; }

    public decimal Valor { get; }

    public DateTimeOffset DataHora { get; }

    internal long Sequencia { get; }
}
