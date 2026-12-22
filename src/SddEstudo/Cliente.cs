namespace SddEstudo;

public sealed class Cliente
{
    public Cliente(string nome, string documento)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome do cliente é obrigatório.", nameof(nome));
        }

        var validacao = ValidadorDocumento.Validar(documento);
        if (!validacao.Valido)
        {
            throw new ArgumentException(validacao.Motivo, nameof(documento));
        }

        Nome = nome.Trim();
        Documento = validacao.Normalizado!;
    }

    public string Nome { get; }

    public string Documento { get; }

    public static Cliente Criar(string nome, string documento) =>
        new(nome, documento);

    public static bool TryCriar(
        string nome,
        string documento,
        out Cliente? cliente,
        out string? motivo)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            cliente = null;
            motivo = "Nome do cliente é obrigatório.";
            return false;
        }

        var validacao = ValidadorDocumento.Validar(documento);
        if (!validacao.Valido)
        {
            cliente = null;
            motivo = validacao.Motivo;
            return false;
        }

        cliente = Criar(nome, documento);
        motivo = null;
        return true;
    }
}
