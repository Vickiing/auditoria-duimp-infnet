using System.Globalization;
using System.Text.Json;

namespace Auditoria.Entradas;

internal sealed record Esquema(string Referencia, string Base, string Tributo)
{
    public static Esquema Duimp { get; } = new("referencia", "valorAduaneiro", "impostoImportacao");
    public static Esquema Erp { get; } = new("documento", "baseImportacao", "iiPago");

    public string Cabecalho => string.Join(';', Referencia, Base, Tributo);
}

internal sealed class ExportacaoJson(Esquema esquema) : ILeitorDeExportacao
{
    public IReadOnlyList<LinhaExportada> Ler(string caminho)
    {
        using var arquivo = File.OpenRead(caminho);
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
        return new(referencia.GetString()!, LerValor(item, esquema.Base), LerValor(item, esquema.Tributo));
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
        return LerLinhas(arquivo).ToArray();
    }

    private static IEnumerable<LinhaExportada> LerLinhas(StreamReader arquivo)
    {
        for (var numero = 2; arquivo.ReadLine() is { } linha; numero++)
            if (!string.IsNullOrWhiteSpace(linha))
                yield return Converter(linha, numero);
    }

    private static LinhaExportada Converter(string linha, int numero)
    {
        var colunas = linha.Split(';', StringSplitOptions.TrimEntries);
        if (colunas.Length != 3 || linha.Contains('"'))
            throw new InvalidDataException($"CSV, linha {numero}: use três campos sem aspas.");
        return new(colunas[0], LerValor(colunas[1], numero), LerValor(colunas[2], numero));
    }

    private static decimal LerValor(string texto, int linha) =>
        decimal.TryParse(texto, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out var valor)
            ? valor : throw new InvalidDataException($"CSV, linha {linha}: valor decimal inválido.");
}
