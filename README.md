# Auditoria DUIMP

Projeto acadêmico de Clean Code e Padrões de Projeto. Uma aplicação console em C#/.NET 10 compara exportações fictícias da DUIMP e do ERP. O exemplo não acessa sistemas reais por padrão, não calcula tributos legais e não altera os arquivos de entrada. O modo opcional `api` demonstra a integração HTTP com um ERP fictício.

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
- [Fábricas de fontes e Adapter](src/Auditoria.Infraestrutura/FabricasDeFontes.cs): Abstract Factory seleciona uma família JSON ou CSV; Adapter traduz o contrato do ERP simulado para o modelo fiscal.
- [Programa e saída](src/Auditoria.Cli/Program.cs): seleção da família e apresentação do resultado.
- [Testes](tests/Auditoria.Testes/Program.cs): divergências, equivalência entre formatos, dados inválidos e regra adicional sem alterar o auditor.
- [Integração HTTP](src/Auditoria.Infraestrutura/ExportacaoErpHttp.cs): a entrada do ERP pode vir de uma API sem mudar a regra de auditoria.
- [Decisões e evidências](docs/evidencias.md): como os critérios discutidos em aula aparecem no projeto.

## Demonstração da API do ERP

Em um primeiro terminal, sirva os exemplos no seu computador:

```sh
python -m http.server 8000 --bind 127.0.0.1 --directory samples
```

Em outro, rode `dotnet run --project src/Auditoria.Cli -- api samples/duimp.json http://127.0.0.1:8000/erp.json`. A saída é igual à das entradas locais. Use uma URL HTTP(S) sem credenciais. O teste de transporte usa uma resposta HTTP simulada e verifica o tratamento de 503. Não há autenticação, conexão governamental nem webhook de produção.
