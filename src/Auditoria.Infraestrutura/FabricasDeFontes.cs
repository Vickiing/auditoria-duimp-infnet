using Auditoria.Aplicacao.Portas;
using Auditoria.Dominio;

namespace Auditoria.Entradas;

public sealed class FabricaJson : IFabricaDeFontes
{
    public IFonteDuimp CriarFonteDuimp() => new FonteDuimp(new ExportacaoJson(Esquema.Duimp));
    public IFonteErp CriarFonteErp() => new AdaptadorErp(new ExportacaoErp(new ExportacaoJson(Esquema.Erp)));
}

public sealed class FabricaCsv : IFabricaDeFontes
{
    public IFonteDuimp CriarFonteDuimp() => new FonteDuimp(new ExportacaoCsv(Esquema.Duimp));
    public IFonteErp CriarFonteErp() => new AdaptadorErp(new ExportacaoErp(new ExportacaoCsv(Esquema.Erp)));
}

public sealed class FabricaErpHttp(HttpClient clienteHttp) : IFabricaDeFontes
{
    public IFonteDuimp CriarFonteDuimp() => new FonteDuimp(new ExportacaoJson(Esquema.Duimp));
    public IFonteErp CriarFonteErp() => new AdaptadorErp(new ExportacaoErpHttp(clienteHttp));
}

internal sealed class FonteDuimp(ILeitorDeExportacao leitor) : IFonteDuimp
{
    public IReadOnlyList<RegistroFiscal> Ler(string caminho) =>
        leitor.Ler(caminho).Select(RegistroExportado.Normalizar).ToArray();
}

internal sealed class AdaptadorErp(IExportacaoErp exportacao) : IFonteErp
{

    public IReadOnlyList<RegistroFiscal> Ler(string caminho) =>
        exportacao.CarregarLancamentos(caminho).Select(ConverterLancamento).ToArray();

    private static RegistroFiscal ConverterLancamento(LancamentoExportado lancamento) =>
        RegistroExportado.Normalizar(new(lancamento.Documento, lancamento.Valores));
}

internal interface IExportacaoErp
{
    IEnumerable<LancamentoExportado> CarregarLancamentos(string origem);
}

internal sealed class ExportacaoErp(ILeitorDeExportacao leitor) : IExportacaoErp
{
    public IEnumerable<LancamentoExportado> CarregarLancamentos(string caminho) =>
        leitor.Ler(caminho).Select(Mapear);

    internal static LancamentoExportado Mapear(LinhaExportada linha) =>
        new(linha.Identificador, linha.Valores);
}

internal sealed record LancamentoExportado(string Documento, ValoresFiscais Valores);
