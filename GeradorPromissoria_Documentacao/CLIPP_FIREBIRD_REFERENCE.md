# Referencia Clipp + Firebird para projetos futuros

Este documento resume as descobertas tecnicas reutilizaveis em outras integracoes com bancos Clipp/Firebird.

## Principio mais importante

Em Firebird remoto, o caminho do banco e interpretado pelo servidor Firebird, nao pela maquina cliente.

Portanto:

- `Database=C:\...\CLIPP.FDB` em conexao remota deve ser um caminho existente no servidor;
- `Database=\\servidor\share\CLIPP.FDB` nao e recomendado;
- alias em `databases.conf` e a forma mais limpa quando houver controle do servidor.

## Formatos de connection string comuns

Formato parecido com `CLIPP.ini`:

```ini
[FB]
Database=SERVIDOR/3050:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Formato separado:

```ini
[FB]
Host=SERVIDOR
Port=3050
Database=C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Alias:

```ini
[FB]
Database=SERVIDOR/3050:CLIPP
```

No servidor:

```text
CLIPP = C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

## Portas observadas

- Firebird 2.5 normalmente usa `3050`.
- Ambiente Clipp com Firebird 5 foi observado em `3052`.
- Nao assumir porta: usar o que esta no `CLIPP.ini` ou no ambiente do cliente.

## Autenticacao

Credenciais usadas neste projeto:

- usuario: `SYSDBA`;
- senha: `masterkey`.

Problema observado em Firebird 5 do Clipp:

```text
Authentication error
No matching plugins on server
```

Interpretacao:

- usuario/senha/porta/caminho podem estar corretos;
- a falha ocorre antes da abertura da base;
- causa: incompatibilidade de plugins de autenticacao entre cliente e servidor.

## Provider .NET x cliente nativo

Provider .NET usado:

```text
FirebirdSql.Data.FirebirdClient 10.3.4
```

Ele continua util para cenarios locais/gerenciados, mas falhou no handshake remoto contra servidor Clipp aceitando somente `Legacy_Auth`.

Cliente nativo validado:

- `isql.exe`;
- `fbclient.dll`;
- plugins `legacy_auth.dll` e `srp.dll`.

Para servidores Clipp com `Legacy_Auth`, preferir cliente nativo quando o provider gerenciado nao autenticar.

## Diagnostico recomendado

1. Confirmar host e porta.
2. Confirmar formato do `Database`.
3. Testar com `isql.exe` nativo.
4. Ler `firebird.log` no servidor.
5. Diferenciar erro de autenticacao de erro de abertura de arquivo.

Exemplos:

- `No matching plugins on server`: autenticacao/plugin.
- `CreateFile failed - Acesso negado`: caminho/permissao do arquivo no servidor.
- `Unable to complete network request`: host/porta/rede/firewall.

## Variações entre bases Clipp

Nao assumir que todas as bases preenchem as mesmas tabelas auxiliares.

Variação real encontrada:

- `TB_PED_VENDA_PARCELAS` vazia;
- valor correto em `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`;
- plano em `TB_PARCELAMENTO`.

Regra recomendada:

1. usar total de `TB_PEDIDO_VENDA_TOT`;
2. usar parcelas detalhadas se existirem;
3. calcular parcelas por plano quando nao existirem.

## Cuidados de performance

Se usar `isql.exe` como adaptador:

- evite uma chamada por pedido;
- traga o maximo de dados na consulta principal;
- calcule em memoria quando for seguro;
- use `FIRST N` para limitar listagens.

## Cuidados de seguranca e operacao

- Nao escrever no banco do Clipp sem contrato claro.
- Nao abrir `.FDB` ativo por compartilhamento SMB.
- Nao codificar caminhos fisicos de clientes no codigo.
- Nao mapear `\\servidor\share` para `C:\...` no codigo.
- Nao sobrescrever configuracao local do cliente durante upgrade.

