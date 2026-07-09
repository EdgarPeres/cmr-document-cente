# Release, publicacao e instalador

## Objetivo

Gerar uma distribuicao compativel com Windows 10 e Windows 11, sem exigir instalacao previa do .NET Runtime no cliente.

## Perfil oficial de publicacao

Arquivo:

```text
GeradorPromissoria/Properties/PublishProfiles/CMRDocumentCenter.pubxml
```

Configuracao atual:

- `RuntimeIdentifier`: `win-x86`
- `SelfContained`: `true`
- `PublishSingleFile`: `true`
- `PublishTrimmed`: `false`
- `PublishReadyToRun`: `true`
- `PublishDir`: `dist\publish-win-x86-single`

Motivos:

- `win-x86` mantem compatibilidade com o runtime Firebird nativo embarcado.
- `self-contained` evita dependencia de .NET instalado no cliente.
- `single-file` evita DLLs .NET soltas, especialmente `QuestPDF.dll`, que ja foi bloqueada por politica de controle de aplicativo em ambiente cliente.
- `PublishTrimmed=false` reduz risco de quebra por reflexao em WPF/QuestPDF.

## Arquivos que devem ser publicados

Obrigatorios:

- `CMRDocumentCenter.exe`
- `cmr.ini`
- `Assets/SELO_PROMISSORIA.png`
- `FirebirdServico/isql.exe`
- `FirebirdServico/fbclient.dll`
- `FirebirdServico/firebird.msg`
- `FirebirdServico/plugins/legacy_auth.dll`
- `FirebirdServico/plugins/srp.dll`
- demais DLLs e arquivos exigidos pelo runtime Firebird nativo

O arquivo `QuestPDF.dll` nao deve existir solto na pasta final quando a publicacao oficial single-file for usada.

## Comandos

Build:

```powershell
dotnet build GeradorPromissoria.sln -c Release --no-restore
```

Publicacao:

```powershell
dotnet publish GeradorPromissoria\GeradorPromissoria.csproj /p:PublishProfile=CMRDocumentCenter --no-restore
```

Geracao do instalador:

```powershell
& 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe' installer\CMRDocumentCenter.iss
```

Saida:

```text
dist\installer\CMRDocumentCenter_Setup.exe
```

## Instalador

Arquivo:

```text
installer/CMRDocumentCenter.iss
```

Caracteristicas atuais:

- instala em `{autopf}\CMR Informatica\CMR Document Center`;
- cria atalho no menu iniciar;
- opcionalmente cria atalho na area de trabalho;
- preserva `cmr.ini` existente com `onlyifdoesntexist` e `uninsneveruninstall`;
- remove DLLs antigas de publicacoes multi-file antes de instalar nova versao;
- usa icone do executavel nos atalhos.

## Validacao minima apos gerar instalador

Instalar em pasta de teste e verificar:

- `CMRDocumentCenter.exe` existe;
- `QuestPDF.dll` nao existe solto;
- `Assets/SELO_PROMISSORIA.png` existe;
- `cmr.ini` existe;
- `FirebirdServico/isql.exe` existe;
- `FirebirdServico/fbclient.dll` existe;
- `FirebirdServico/plugins/legacy_auth.dll` existe;
- `FirebirdServico/plugins/srp.dll` existe.

## Observacoes de distribuicao

- O instalador nao assina digitalmente o executavel. Em ambientes com AppLocker, WDAC, antivirus corporativo ou politica restritiva, pode ser necessario liberar o fornecedor, a pasta instalada ou assinar o binario.
- O erro `0x800711C7` ao carregar `QuestPDF.dll` foi mitigado ao publicar single-file, removendo a DLL solta da instalacao final.

