using Auditoria.Dominio;

namespace Auditoria.Entradas;

public interface IFonteDuimp
{
    IReadOnlyList<RegistroFiscal> Ler(string caminho);
}

public interface IFonteErp
{
    IReadOnlyList<RegistroFiscal> Ler(string caminho);
}

public interface IFabricaDeFontes
{
    IFonteDuimp CriarFonteDuimp();
    IFonteErp CriarFonteErp();
}

internal interface ILeitorDeExportacao
{
    IReadOnlyList<LinhaExportada> Ler(string caminho);
}

internal sealed record LinhaExportada(string Identificador, decimal Base, decimal Tributo);

internal static class RegistroExportado
{
    public static RegistroFiscal Normalizar(LinhaExportada linha)
    {
        if (string.IsNullOrWhiteSpace(linha.Identificador))
            throw new InvalidDataException("Referência vazia.");
        if (linha.Base < 0 || linha.Tributo < 0)
            throw new InvalidDataException($"Valor negativo em {linha.Identificador}.");
        return new(linha.Identificador.Trim().ToUpperInvariant(), new(linha.Base, linha.Tributo));
    }
}
