# Auditoria DUIMP

Projeto acadêmico de Clean Code e Padrões de Projeto. Uma aplicação console em C#/.NET 10 compara exportações fictícias da DUIMP e do ERP. O exemplo não acessa sistemas reais, não calcula tributos legais e não altera os arquivos de entrada.

## Executar

Com o SDK .NET 10 ou compatível, a partir da raiz:

```sh
dotnet build Auditoria.DUIMP.sln -c Release
dotnet run --project src/Auditoria.Cli -- json samples/duimp.json samples/erp.json
dotnet run --project src/Auditoria.Cli -- csv samples/duimp.csv samples/erp.csv
dotnet run --project tests/Auditoria.Testes
```

JSON e CSV são duas famílias de leitores. O CSV usa ponto e vírgula, ponto decimal e exatamente os cabeçalhos dos exemplos. A referência é normalizada antes do cruzamento. Duplicidades interrompem a auditoria em vez de escolher um lançamento arbitrariamente. Divergências são resultados válidos; entrada inválida retorna código 2.

A amostra compara 2 registros: um sem diferença, outro com diferença de +100,00 no valor aduaneiro e de −5,00 no Imposto de Importação (ERP menos DUIMP). Há ainda uma referência exclusiva de cada fonte: 4 divergências no total.

## Código

- [Domínio e estratégias](src/Auditoria/Dominio): registros fiscais e regras independentes para valor aduaneiro e Imposto de Importação.
- [AuditarImportacoes](src/Auditoria/Aplicacao/AuditarImportacoes.cs): cruza as referências e aplica as regras, sem depender de arquivos ou console.
- [Fábricas de fontes e Adapter](src/Auditoria/Entradas/FabricasDeFontes.cs): Abstract Factory seleciona uma família JSON ou CSV; Adapter traduz o contrato do ERP simulado para o modelo fiscal.
- [Programa e saída](src/Auditoria.Cli/Program.cs): seleção da família e apresentação do resultado.
- [Testes](tests/Auditoria.Testes/Program.cs): divergências, equivalência entre formatos, dados inválidos e regra adicional sem alterar o auditor.
- [Decisões e evidências](docs/evidencias.md): como os critérios discutidos em aula aparecem no projeto.
