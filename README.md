# CMR Document Center

Aplicacao Windows WPF/.NET 8 para gerar documentos comerciais em PDF, com integracao opcional ao ERP Clipp.

Estado atual: primeiro produto viavel implantado em cliente.

## O que a aplicacao faz

- Gera nota promissoria em PDF.
- Gera recibo em PDF.
- Permite preenchimento manual quando a integracao Clipp nao esta disponivel.
- Importa pedidos recentes do Clipp quando a conexao esta configurada e disponivel.
- Carrega dados do emitente automaticamente quando o Clipp responde.
- Mantem os dados do emitente somente leitura quando foram carregados do Clipp.
- Mantem os dados do emitente editaveis quando a integracao falha.

## Entrada principal de manutencao

A documentacao tecnica fica em:

```text
GeradorPromissoria_Documentacao/INDEX.md
```

Comece por esse arquivo antes de alterar regras de negocio, integracao Clipp, consultas SQL, publicacao ou instalador.

## Projetos principais

- `GeradorPromissoria`: aplicacao WPF, ViewModels, templates PDF, servicos de UI e publicacao.
- `GeradorPromissoria.ClippIntegration`: configuracao, repositorios, consultas SQL e adaptadores Firebird/Clipp.
- `installer`: script Inno Setup.
- `dist`: artefatos gerados de publicacao e instalador.
- `Tools`: utilitarios de validacao/inspecao usados durante diagnosticos.

## Build rapida

```powershell
dotnet build GeradorPromissoria.sln -c Release --no-restore
```

## Publicacao

```powershell
dotnet publish GeradorPromissoria\GeradorPromissoria.csproj /p:PublishProfile=CMRDocumentCenter --no-restore
```

A publicacao oficial usa `win-x86`, `self-contained` e `single-file`, gerando arquivos em:

```text
dist\publish-win-x86-single
```

## Instalador

O instalador e gerado pelo Inno Setup 6 usando:

```text
installer\CMRDocumentCenter.iss
```

Saida esperada:

```text
dist\installer\CMRDocumentCenter_Setup.exe
```

## Configuracao Clipp

A unica fonte de configuracao da integracao e o arquivo `cmr.ini`, secao `[FB]`.

Formato recomendado, igual ao `CLIPP.ini`:

```ini
[FB]
Database=SERVIDOR/3050:C:\Caminho\Do\Clipp\BASE\CLIPP.FDB
```

Nao usar caminho UNC como `Database` remoto.

