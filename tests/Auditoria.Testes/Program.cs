using Auditoria.Aplicacao;
using Auditoria.Dominio;
using Auditoria.Entradas;

var testes = new Action[]
{
    AuditaDivergencias, ConfereSemDiferencas, RejeitaDuplicados, NormalizaErp,
    EquivalenciaDeFormatos, RejeitaValoresInvalidos, AceitaNovaRegra
};
var falhas = 0;
foreach (var teste in testes)
{
    try { teste(); Console.WriteLine($"OK {teste.Method.Name}"); }
    catch (Exception erro) { falhas++; Console.Error.WriteLine($"FALHA {teste.Method.Name}: {erro.Message}"); }
}
Console.WriteLine($"{testes.Length - falhas}/{testes.Length} testes passaram.");
return falhas == 0 ? 0 : 1;

static void AuditaDivergencias()
{
    var resultado = Auditar(new FabricaJson(), "json");
    Igual(2, resultado.Comparados);
    Igual(4, resultado.Divergencias.Count);
    var dois = resultado.Divergencias.Where(item => item.Referencia == "DEMO-002").ToArray();
    Igual(100m, dois[0].Diferenca!.Delta);
    Igual(-5m, dois[1].Diferenca!.Delta);
    Igual("Sem lançamento no ERP", resultado.Divergencias[2].Campo);
    Igual("Sem declaração na DUIMP", resultado.Divergencias[3].Campo);
}

static void ConfereSemDiferencas()
{
    RegistroFiscal[] registros = [new("DEMO-001", new(20m, 2m))];
    var resultado = Auditor().Executar(new(registros, registros));
    Igual(1, resultado.Comparados);
    Igual(0, resultado.Divergencias.Count);
}

static void RejeitaDuplicados()
{
    var registro = new RegistroFiscal("DUP", new(20m, 2m));
    FalhaDeDados(() => Auditor().Executar(new([registro, registro], [])));
    FalhaDeDados(() => Auditor().Executar(new([], [registro, registro])));
}

static void NormalizaErp()
{
    var registro = new FabricaJson().CriarFonteErp().Ler("samples/erp.json").First();
    Igual("DEMO-001", registro.Referencia);
    Igual(1000m, registro.Valores.ValorAduaneiro);
    Igual(100m, registro.Valores.ImpostoImportacao);
}

static void EquivalenciaDeFormatos()
{
    var json = Auditar(new FabricaJson(), "json");
    var csv = Auditar(new FabricaCsv(), "csv");
    Igual(json.Comparados, csv.Comparados);
    Igual(true, json.Divergencias.SequenceEqual(csv.Divergencias));
}

static void RejeitaValoresInvalidos()
{
    var caminho = Path.GetTempFileName();
    try
    {
        File.WriteAllText(caminho, """[{"referencia":"X","valorAduaneiro":-1,"impostoImportacao":0}]""");
        FalhaDeDados(() => new FabricaJson().CriarFonteDuimp().Ler(caminho));
        File.WriteAllText(caminho, "referencia;valorAduaneiro;impostoImportacao\nX;1,90;0");
        FalhaDeDados(() => new FabricaCsv().CriarFonteDuimp().Ler(caminho));
    }
    finally { File.Delete(caminho); }
}

static void AceitaNovaRegra()
{
    RegistroFiscal[] registros = [new("DEMO-001", new(20m, 2m))];
    var auditor = new AuditarImportacoes([new RegraDeTeste()]);
    Igual("Regra de teste", auditor.Executar(new(registros, registros)).Divergencias.Single().Campo);
}

static ResultadoAuditoria Auditar(IFabricaDeFontes fabrica, string extensao)
{
    var declaracoes = fabrica.CriarFonteDuimp().Ler($"samples/duimp.{extensao}");
    var lancamentos = fabrica.CriarFonteErp().Ler($"samples/erp.{extensao}");
    return Auditor().Executar(new(declaracoes, lancamentos));
}

static AuditarImportacoes Auditor() =>
    new([new ConferenciaValorAduaneiro(), new ConferenciaImpostoImportacao()]);

static void FalhaDeDados(Action acao)
{
    try { acao(); }
    catch (InvalidDataException) { return; }
    throw new Exception("Esperava InvalidDataException.");
}

static void Igual<T>(T esperado, T obtido)
{
    if (!EqualityComparer<T>.Default.Equals(esperado, obtido))
        throw new Exception($"Esperado: {esperado}. Obtido: {obtido}.");
}

sealed class RegraDeTeste : IRegraDeConferencia
{
    public Divergencia Conferir(ParDeRegistros registros) =>
        new(registros.Declaracao.Referencia, "Regra de teste", null);
}
