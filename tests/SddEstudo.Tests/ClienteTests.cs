namespace SddEstudo.Tests;

public class ClienteTests
{
    [Fact]
    public void Criar_com_documento_valido_aceita_cliente()
    {
        var cliente = Cliente.Criar("Ana Silva", "529.982.247-25");

        Assert.Equal("Ana Silva", cliente.Nome);
        Assert.Equal("52998224725", cliente.Documento);
    }

    [Theory]
    [InlineData("", "Documento vazio.")]
    [InlineData("529982247", "Tamanho do documento errado: informe 11 dígitos.")]
    [InlineData("11111111111", "Documento com dígitos iguais.")]
    [InlineData("52998224724", "Documento com dígito verificador errado.")]
    [InlineData("5299822472A", "Documento contém letras.")]
    [InlineData("529982247A25", "Documento contém letras.")]
    public void Criar_com_documento_invalido_recusa_com_motivo(
        string documento,
        string motivoEsperado)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => Cliente.Criar("Ana Silva", documento));

        Assert.Contains(motivoEsperado, exception.Message);
    }

    [Fact]
    public void TryCriar_retorna_motivo_especifico_quando_documento_invalido()
    {
        var aceito = Cliente.TryCriar(
            "Ana Silva",
            "52998224724",
            out var cliente,
            out var motivo);

        Assert.False(aceito);
        Assert.Null(cliente);
        Assert.Equal("Documento com dígito verificador errado.", motivo);
    }
}
