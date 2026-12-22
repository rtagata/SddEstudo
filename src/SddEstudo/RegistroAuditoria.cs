namespace SddEstudo;

public sealed record RegistroAuditoria
{
    internal RegistroAuditoria(
        Guid movimentacaoId,
        Guid contaId,
        TipoMovimentacao tipo,
        string origem,
        string destino,
        decimal valor,
        DateTimeOffset dataHora,
        string? chaveIdempotencia)
    {
        MovimentacaoId = movimentacaoId;
        ContaId = contaId;
        Tipo = tipo;
        Origem = origem;
        Destino = destino;
        Valor = valor;
        DataHora = dataHora;
        ChaveIdempotencia = chaveIdempotencia;
    }

    public Guid MovimentacaoId { get; }

    public Guid ContaId { get; }

    public TipoMovimentacao Tipo { get; }

    public string Origem { get; }

    public string Destino { get; }

    public decimal Valor { get; }

    public DateTimeOffset DataHora { get; }

    public string? ChaveIdempotencia { get; }
}
