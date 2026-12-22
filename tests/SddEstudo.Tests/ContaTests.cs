namespace SddEstudo.Tests;

public class ContaTests
{
    [Fact]
    public void Criar_conta_comeca_com_saldo_zero()
    {
        var cliente = Cliente.Criar("Ana Silva", "52998224725");

        var conta = Conta.Criar(cliente);

        Assert.Same(cliente, conta.Titular);
        Assert.Equal(0m, conta.Saldo);
        Assert.Empty(conta.Extrato);
    }

    [Fact]
    public void Depositar_atualiza_saldo_e_registra_movimentacao()
    {
        var conta = CriarConta();

        conta.Depositar(125.50m);

        var movimentacao = Assert.Single(conta.Extrato);
        Assert.Equal(125.50m, conta.Saldo);
        Assert.Equal(TipoMovimentacao.Deposito, movimentacao.Tipo);
        Assert.Equal("Origem externa: depósito simulado", movimentacao.Origem);
        Assert.Equal($"Conta {conta.Id:D}", movimentacao.Destino);
        Assert.Equal(125.50m, movimentacao.Valor);
    }

    [Fact]
    public void Depositar_usa_data_fornecida_pelo_relogio()
    {
        var dataEsperada = new DateTimeOffset(2026, 12, 22, 15, 30, 0, TimeSpan.Zero);
        var relogio = new RelogioFalso(dataEsperada);
        var conta = new Conta(
            Cliente.Criar("Ana Silva", "52998224725"),
            relogio);

        conta.Depositar(25m);

        Assert.Equal(dataEsperada, Assert.Single(conta.Extrato).DataHora);
    }

    [Fact]
    public void Extrato_lista_movimentacoes_em_ordem_cronologica()
    {
        var conta = CriarConta();

        conta.Depositar(10m);
        conta.Depositar(20m);
        conta.Depositar(30m);

        var extrato = conta.Extrato;

        Assert.Equal(
            extrato.OrderBy(movimentacao => movimentacao.DataHora),
            extrato);
        Assert.Equal(3, extrato.Count);
        Assert.Equal(60m, conta.Saldo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Depositar_valor_nao_positivo_recusa_sem_alterar_conta(decimal valor)
    {
        var conta = CriarConta();

        Assert.Throws<ArgumentOutOfRangeException>(() => conta.Depositar(valor));

        Assert.Equal(0m, conta.Saldo);
        Assert.Empty(conta.Extrato);
    }

    private static Conta CriarConta() =>
        Conta.Criar(Cliente.Criar("Ana Silva", "52998224725"));

    private sealed class RelogioFalso(DateTimeOffset dataAtual) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => dataAtual;
    }
}
