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

    [Fact]
    public void Transferir_atualiza_os_dois_saldos_e_os_dois_extratos()
    {
        var origem = CriarConta();
        var destino = CriarConta();
        origem.Depositar(200m);

        var movimentacao = origem.Transferir(destino, 75m, "transferencia-1");

        Assert.Equal(125m, origem.Saldo);
        Assert.Equal(75m, destino.Saldo);
        Assert.Equal(TipoMovimentacao.Transferencia, movimentacao.Tipo);
        Assert.Equal("transferencia-1", movimentacao.ChaveIdempotencia);
        Assert.Equal(2, origem.Extrato.Count);
        Assert.Single(destino.Extrato);
        Assert.Equal(75m, Assert.Single(destino.Extrato).Valor);
        Assert.Equal($"Conta {origem.Id:D}", Assert.Single(destino.Extrato).Origem);
        Assert.Equal($"Conta {destino.Id:D}", Assert.Single(destino.Extrato).Destino);
    }

    [Fact]
    public void Transferir_sem_saldo_recusa_sem_alterar_nenhuma_conta()
    {
        var origem = CriarConta();
        var destino = CriarConta();

        Assert.Throws<InvalidOperationException>(
            () => origem.Transferir(destino, 1m, "transferencia-sem-saldo"));

        Assert.Equal(0m, origem.Saldo);
        Assert.Equal(0m, destino.Saldo);
        Assert.Empty(origem.Extrato);
        Assert.Empty(destino.Extrato);
    }

    [Fact]
    public void Transferir_com_mesma_chave_nao_cobra_duas_vezes()
    {
        var origem = CriarConta();
        var destino = CriarConta();
        origem.Depositar(200m);

        var primeira = origem.Transferir(destino, 75m, "chave-unica");
        var repetida = origem.Transferir(destino, 75m, "chave-unica");

        Assert.Same(primeira, repetida);
        Assert.Equal(125m, origem.Saldo);
        Assert.Equal(75m, destino.Saldo);
        Assert.Equal(2, origem.Extrato.Count);
        Assert.Single(destino.Extrato);
    }

    [Fact]
    public void Transferir_com_mesma_chave_e_valor_diferente_recusa_com_motivo()
    {
        var origem = CriarConta();
        var destino = CriarConta();
        origem.Depositar(200m);
        origem.Transferir(destino, 75m, "chave-conflito");

        var erro = Assert.Throws<InvalidOperationException>(
            () => origem.Transferir(destino, 25m, "chave-conflito"));

        Assert.Equal(
            "A chave de idempotência já foi usada com dados diferentes.",
            erro.Message);
        Assert.Equal(125m, origem.Saldo);
        Assert.Equal(75m, destino.Saldo);
        Assert.Equal(2, origem.Extrato.Count);
        Assert.Single(destino.Extrato);
    }

    [Fact]
    public void Transferir_com_mesma_chave_e_destino_diferente_recusa_com_motivo()
    {
        var origem = CriarConta();
        var primeiroDestino = CriarConta();
        var segundoDestino = CriarConta();
        origem.Depositar(200m);
        origem.Transferir(primeiroDestino, 75m, "chave-destino");

        var erro = Assert.Throws<InvalidOperationException>(
            () => origem.Transferir(segundoDestino, 75m, "chave-destino"));

        Assert.Equal(
            "A chave de idempotência já foi usada com dados diferentes.",
            erro.Message);
        Assert.Equal(125m, origem.Saldo);
        Assert.Equal(75m, primeiroDestino.Saldo);
        Assert.Equal(0m, segundoDestino.Saldo);
        Assert.Equal(2, origem.Extrato.Count);
        Assert.Single(primeiroDestino.Extrato);
        Assert.Empty(segundoDestino.Extrato);
    }

    [Fact]
    public void Transferir_dentro_do_limite_diario_passa()
    {
        var relogio = new RelogioFalso(
            new DateTimeOffset(2026, 12, 22, 10, 0, 0, TimeSpan.Zero));
        var origem = new Conta(
            Cliente.Criar("Ana Silva", "52998224725"),
            relogio);
        var destino = CriarConta();
        origem.Depositar(2000m);

        origem.Transferir(destino, 600m, "limite-parte-1");
        origem.Transferir(destino, 400m, "limite-parte-2");

        Assert.Equal(1000m, origem.Saldo);
        Assert.Equal(1000m, destino.Saldo);
    }

    [Fact]
    public void Transferir_estourando_limite_recusa_sem_alterar_saldos()
    {
        var relogio = new RelogioFalso(
            new DateTimeOffset(2026, 12, 22, 10, 0, 0, TimeSpan.Zero));
        var origem = new Conta(
            Cliente.Criar("Ana Silva", "52998224725"),
            relogio);
        var destino = CriarConta();
        origem.Depositar(2000m);
        origem.Transferir(destino, 600m, "limite-ok");

        var erro = Assert.Throws<InvalidOperationException>(
            () => origem.Transferir(destino, 401m, "limite-estouro"));

        Assert.Equal("Limite diário de R$ 1.000,00 excedido.", erro.Message);
        Assert.Equal(1400m, origem.Saldo);
        Assert.Equal(600m, destino.Saldo);
        Assert.Equal(2, origem.Extrato.Count);
        Assert.Single(destino.Extrato);
    }

    [Fact]
    public void Transferir_no_dia_seguinte_libera_limite()
    {
        var relogio = new RelogioFalso(
            new DateTimeOffset(2026, 12, 22, 23, 0, 0, TimeSpan.Zero));
        var origem = new Conta(
            Cliente.Criar("Ana Silva", "52998224725"),
            relogio);
        var destino = CriarConta();
        origem.Depositar(2000m);
        origem.Transferir(destino, 1000m, "dia-22");

        relogio.AvancarPara(
            new DateTimeOffset(2026, 12, 23, 1, 0, 0, TimeSpan.Zero));
        origem.Transferir(destino, 1000m, "dia-23");

        Assert.Equal(0m, origem.Saldo);
        Assert.Equal(2000m, destino.Saldo);
    }

    [Fact]
    public void Deposito_e_transferencia_geram_auditoria()
    {
        var origem = CriarConta();
        var destino = CriarConta();
        origem.Depositar(500m);

        origem.Transferir(destino, 100m, "auditoria-1");

        Assert.Single(origem.Auditoria, auditoria =>
            auditoria.Tipo == TipoMovimentacao.Deposito);
        Assert.Single(origem.Auditoria, auditoria =>
            auditoria.Tipo == TipoMovimentacao.Transferencia);
        Assert.Single(destino.Auditoria, auditoria =>
            auditoria.Tipo == TipoMovimentacao.Transferencia);
        Assert.All(origem.Auditoria, auditoria =>
            Assert.Equal(origem.Id, auditoria.ContaId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Transferir_sem_chave_recusa(string chave)
    {
        var origem = CriarConta();
        var destino = CriarConta();

        Assert.Throws<ArgumentException>(
            () => origem.Transferir(destino, 1m, chave));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Transferir_valor_nao_positivo_recusa(decimal valor)
    {
        var origem = CriarConta();
        var destino = CriarConta();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => origem.Transferir(destino, valor, "chave-invalida"));

        Assert.Equal(0m, origem.Saldo);
        Assert.Equal(0m, destino.Saldo);
    }

    private static Conta CriarConta() =>
        Conta.Criar(Cliente.Criar("Ana Silva", "52998224725"));

    private sealed class RelogioFalso(DateTimeOffset dataAtual) : TimeProvider
    {
        private DateTimeOffset _dataAtual = dataAtual;

        public override DateTimeOffset GetUtcNow() => _dataAtual;

        public void AvancarPara(DateTimeOffset dataAtual) =>
            _dataAtual = dataAtual;
    }
}
