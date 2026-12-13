using Auditoria.Aplicacao.Portas;
using Auditoria.Dominio;

namespace Auditoria.Entradas;

public interface IFabricaDeFontes
{
    IFonteDuimp CriarFonteDuimp();
    IFonteErp CriarFonteErp();
}

internal interface ILeitorDeExportacao
{
    IReadOnlyList<LinhaExportada> Ler(string caminho);
}

internal sealed record LinhaExportada(string Identificador, ValoresFiscais Valores);

internal static class RegistroExportado
{
    public static RegistroFiscal Normalizar(LinhaExportada linha)
    {
        if (string.IsNullOrWhiteSpace(linha.Identificador))
            throw new InvalidDataException("Referência vazia.");
        if (linha.Valores.ValorAduaneiro < 0 || linha.Valores.ImpostoImportacao < 0)
            throw new InvalidDataException($"Valor negativo em {linha.Identificador}.");
        return new(linha.Identificador.Trim().ToUpperInvariant(), linha.Valores);
    }
}
