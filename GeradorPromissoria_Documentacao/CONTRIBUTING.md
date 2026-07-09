# Guia de contribuicao

## Antes de alterar

Leia:

1. `INDEX.md`
2. `ARCHITECTURE.md`
3. `DOMAIN.md`
4. documento especifico da area alterada

## Padroes de codigo

- Seguir MVVM.
- Manter ViewModels sem SQL.
- Manter SQL em `GeradorPromissoria.ClippIntegration/Queries`.
- Manter acesso Clipp somente leitura.
- Usar async/await em operacoes de I/O.
- Evitar consultas nativas em loop quando os dados puderem vir em uma unica query.
- Evitar caminhos absolutos para recursos da aplicacao; usar `AppContext.BaseDirectory`.
- Nao reintroduzir `settings.json`.
- Nao reintroduzir selecao manual de banco pela UI.
- Nao converter UNC para caminho fisico.

## Quando alterar integracao Clipp

Atualize:

- `CLIPP_INTEGRATION.md`;
- `DATABASE.md`;
- `DECISIONS.md`, se houver decisao nova ou mudanca de direcao;
- `TROUBLESHOOTING.md`, se houver novo erro conhecido.

Verifique:

- base local;
- base remota Firebird 2.5;
- base remota Firebird 5/Legacy_Auth;
- cenario sem conexao Clipp.

## Quando alterar PDF

Atualize:

- `DOMAIN.md`;
- `PRD.md`, se mudar escopo;
- `RELEASE.md`, se adicionar assets.

Verifique:

- nota promissoria;
- recibo;
- selo;
- valor por extenso;
- arquivo gerado em ambiente instalado.

## Quando alterar publicacao ou instalador

Atualize:

- `RELEASE.md`;
- `DECISIONS.md`;
- `TROUBLESHOOTING.md`, se mudar erro conhecido.

Verifique:

- `QuestPDF.dll` nao deve ficar solto na publicacao oficial;
- `FirebirdServico/isql.exe` deve existir;
- `FirebirdServico/fbclient.dll` deve existir;
- `FirebirdServico/plugins/legacy_auth.dll` deve existir;
- `Assets/SELO_PROMISSORIA.png` deve existir;
- `cmr.ini` deve existir e nao deve ser sobrescrito em upgrade.

## Build minima

```powershell
dotnet build GeradorPromissoria.sln -c Release --no-restore
```

## Publicacao minima

```powershell
dotnet publish GeradorPromissoria\GeradorPromissoria.csproj /p:PublishProfile=CMRDocumentCenter --no-restore
```

