namespace SddEstudo.Tests;

public class ClienteTests
{
    [Fact]
    public void Criar_com_documento_valido_aceita_cliente()
    {
        var cliente = Cliente.Criar("Ana Silva", "529.982.247-25");

        Assert.Equal("Ana Silva", cliente.Nome);
        Assert.Equal("529.982.247-25", cliente.Documento);
    }

    [Theory]
    [InlineData("123.456.789-00")]
    [InlineData("11111111111")]
    [InlineData("")]
    public void Criar_com_documento_invalido_recusa_com_motivo(string documento)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => Cliente.Criar("Ana Silva", documento));

        Assert.Contains("Documento inválido", exception.Message);
    }

    [Fact]
    public void TryCriar_retorna_motivo_quando_documento_invalido()
    {
        var aceito = Cliente.TryCriar(
            "Ana Silva",
            "123.456.789-00",
            out var cliente,
            out var motivo);

        Assert.False(aceito);
        Assert.Null(cliente);
        Assert.Equal("Documento inválido: informe um CPF válido.", motivo);
    }
}
