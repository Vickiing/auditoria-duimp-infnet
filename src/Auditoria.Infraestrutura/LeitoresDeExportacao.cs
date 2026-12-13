using System.Globalization;
using System.Text.Json;

namespace Auditoria.Entradas;

internal sealed record Esquema(string Referencia, CamposMonetarios Campos)
{
    public static Esquema Duimp { get; } = new("referencia", new("valorAduaneiro", "impostoImportacao"));
    public static Esquema Erp { get; } = new("documento", new("baseImportacao", "iiPago"));

    public string Cabecalho => string.Join(';', Referencia, Campos.Base, Campos.Tributo);
}

internal sealed record CamposMonetarios(string Base, string Tributo);

internal sealed class ExportacaoJson(Esquema esquema) : ILeitorDeExportacao
{
    public IReadOnlyList<LinhaExportada> Ler(string caminho)
    {
        using var arquivo = File.OpenRead(caminho);
        return Ler(arquivo);
    }

    internal IReadOnlyList<LinhaExportada> Ler(Stream arquivo)
    {
        using var documento = JsonDocument.Parse(arquivo);
        if (documento.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("A exportação JSON deve ser uma lista.");
        return documento.RootElement.EnumerateArray().Select(Converter).ToArray();
    }

    private LinhaExportada Converter(JsonElement item)
    {
        var referencia = Campo(item, esquema.Referencia);
        if (referencia.ValueKind != JsonValueKind.String)
            throw new InvalidDataException($"Campo textual inválido: {esquema.Referencia}.");
        return new(referencia.GetString()!, new(LerValor(item, esquema.Campos.Base),
            LerValor(item, esquema.Campos.Tributo)));
    }

    private static JsonElement Campo(JsonElement item, string nome) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(nome, out var campo)
            ? campo : throw new InvalidDataException($"Campo JSON obrigatório: {nome}.");

    private static decimal LerValor(JsonElement item, string nome) =>
        Campo(item, nome) is { ValueKind: JsonValueKind.Number } valor && valor.TryGetDecimal(out var numero)
            ? numero : throw new InvalidDataException($"Campo monetário inválido: {nome}.");
}

internal sealed class ExportacaoCsv(Esquema esquema) : ILeitorDeExportacao
{
    public IReadOnlyList<LinhaExportada> Ler(string caminho)
    {
        using var arquivo = File.OpenText(caminho);
        if (arquivo.ReadLine()?.Trim() != esquema.Cabecalho)
            throw new InvalidDataException($"Cabeçalho CSV esperado: {esquema.Cabecalho}.");
        return LerLinhas(arquivo).Where(linha => !string.IsNullOrWhiteSpace(linha.Texto))
            .Select(Converter).ToArray();
    }

    private static IEnumerable<LinhaCsv> LerLinhas(StreamReader arquivo)
    {
        for (var numero = 2; arquivo.ReadLine() is { } texto; numero++)
            yield return new LinhaCsv(texto, numero);
    }

    private static LinhaExportada Converter(LinhaCsv linha)
    {
        var colunas = linha.Texto.Split(';', StringSplitOptions.TrimEntries);
        if (colunas.Length != 3 || linha.Texto.Contains('"'))
            throw new InvalidDataException($"CSV, linha {linha.Numero}: use três campos sem aspas.");
        return new(colunas[0], new(LerValor(colunas[1], linha.Numero), LerValor(colunas[2], linha.Numero)));
    }

    private sealed record LinhaCsv(string Texto, int Numero);

    private static decimal LerValor(string texto, int linha) =>
        decimal.TryParse(texto, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out var valor)
            ? valor : throw new InvalidDataException($"CSV, linha {linha}: valor decimal inválido.");
}
