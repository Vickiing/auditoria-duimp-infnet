using System.Text.Json;
using Auditoria.Aplicacao;
using Auditoria.Dominio;
using Auditoria.Entradas;

namespace Auditoria.Cli;

internal static class Programa
{
    private static int Main(string[] argumentos)
    {
        try
        {
            var entrada = EntradaCli.Ler(argumentos);
            var resultado = Executar(entrada);
            RelatorioConsole.Exibir(resultado);
            return 0;
        }
        catch (Exception erro) when (erro is ArgumentException or IOException or
            InvalidDataException or UnauthorizedAccessException or JsonException)
        {
            Console.Error.WriteLine(erro.Message);
            return 2;
        }
    }

    private static ResultadoAuditoria Executar(EntradaCli entrada)
    {
        var lote = new LoteDeAuditoria(entrada.Fontes.CriarFonteDuimp().Ler(entrada.Duimp),
            entrada.Fontes.CriarFonteErp().Ler(entrada.Erp));
        IRegraDeConferencia[] regras = [new ConferenciaValorAduaneiro(), new ConferenciaImpostoImportacao()];
        return new AuditarImportacoes(regras).Executar(lote);
    }
}

internal sealed record EntradaCli(IFabricaDeFontes Fontes, string Duimp, string Erp)
{
    public static EntradaCli Ler(string[] argumentos) => argumentos is [var formato, var duimp, var erp]
        ? new(EscolherFormato(formato), duimp, erp)
        : throw new ArgumentException("Uso: Auditoria.Cli <json|csv> <ficheiro-duimp> <ficheiro-erp>");

    private static IFabricaDeFontes EscolherFormato(string formato) => formato.ToLowerInvariant() switch
    {
        "json" => new FabricaJson(),
        "csv" => new FabricaCsv(),
        _ => throw new ArgumentException("Formato inválido. Use json ou csv.")
    };
}

internal static class RelatorioConsole
{
    public static void Exibir(ResultadoAuditoria resultado)
    {
        Console.WriteLine($"Registros comparados: {resultado.Comparados}");
        Console.WriteLine($"Divergências: {resultado.Divergencias.Count}");
        foreach (var divergencia in resultado.Divergencias)
            Console.WriteLine(Formatar(divergencia));
    }

    private static string Formatar(Divergencia divergencia) =>
        divergencia.Diferenca is { } valores
            ? FormattableString.Invariant(
                $"{divergencia.Referencia} | {divergencia.Campo} | DUIMP {valores.Declarado:F2} | ERP {valores.Lancado:F2} | Δ {valores.Delta:+0.00;-0.00;0.00}")
            : $"{divergencia.Referencia} | {divergencia.Campo}";
}
