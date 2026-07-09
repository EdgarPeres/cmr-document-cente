# Troubleshooting

## Integracao Clipp indisponivel

Sintomas:

- mensagem informando que a integracao com o Clipp nao esta disponivel;
- campos do emitente ficam editaveis;
- pedidos nao sao carregados.

Comportamento esperado:

- a aplicacao continua aberta;
- documentos podem ser gerados com preenchimento manual;
- a integracao e opcional.

Verificar:

- `cmr.ini` existe na pasta do executavel;
- secao `[FB]` existe;
- `Database` esta preenchido;
- host/porta respondem quando a conexao e remota;
- `FirebirdServico/isql.exe` e `FirebirdServico/fbclient.dll` existem na instalacao.

Sequencia recomendada:

1. Abrir o `cmr.ini` instalado.
2. Confirmar se a secao e `[FB]`.
3. Confirmar se o valor de `Database` esta no formato esperado.
4. Se remoto, testar host e porta.
5. Se remoto, testar com `FirebirdServico/isql.exe`.
6. Se autenticar mas nao abrir a base, revisar caminho do arquivo no servidor.
7. Se nao autenticar, ler `firebird.log`.

## Erro `No matching plugins on server`

Mensagem no `firebird.log`:

```text
Authentication error
No matching plugins on server
```

Causa confirmada:

- negociacao de autenticacao entre o cliente gerenciado `FirebirdSql.Data.FirebirdClient` e o servidor Firebird do Clipp configurado para aceitar somente `Legacy_Auth`.

Solucao atual:

- para conexoes remotas, usar adaptador nativo baseado em `isql.exe` e `fbclient.dll` incluidos em `FirebirdServico`;
- manter configuracao via `cmr.ini`;
- nao usar `settings.json`;
- nao mascarar conexao remota como local.

Nao corrigir tentando:

- trocar usuario/senha sem evidencia;
- trocar caminho da base aleatoriamente;
- converter para UNC;
- forcar `ServerType=Embedded` como se fosse remoto no provider gerenciado;
- voltar para `settings.json`.

## Caminho UNC em conexao remota

Exemplo problematico:

```ini
[FB]
Database=CMRSRV/3052:\\cmrsrv\CompuFour\Clipp\Base\CLIPP.FDB
```

Problema:

- o servidor Firebird tenta abrir o caminho UNC;
- o servico Firebird normalmente roda como `LocalSystem` ou `NetworkService`;
- essa conta pode nao ter permissao no compartilhamento;
- pode ocorrer `CreateFile failed - Acesso negado`.

Solucao:

```ini
[FB]
Database=CMRSRV/3052:C:\Program Files (x86)\CompuFour\Clipp\BASE\CLIPP.FDB
```

Ou usar alias configurado no servidor Firebird.

Regra geral para projetos futuros:

- o caminho remoto e sempre do ponto de vista do servidor Firebird;
- o compartilhamento Windows e irrelevante para o Firebird Server, a menos que o servico tenha permissao explicita, o que nao e a arquitetura recomendada.

## Valor do pedido retorna `0,00`

Causa ja encontrada em base real:

- a aplicacao antiga somava `TB_PED_VENDA_PARCELAS.VALOR`;
- algumas bases nao gravam parcelas detalhadas nessa tabela;
- o valor real fica em `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`.

Estado atual:

- a consulta usa `TB_PEDIDO_VENDA_TOT.VLR_TOTAL` como fonte principal;
- `SUM(TB_PED_VENDA_PARCELAS.VALOR)` fica como fallback.

## Pedido sem parcelas detalhadas

Causa:

- `TB_PED_VENDA_PARCELAS` esta vazia para o pedido;
- o pedido possui apenas `ID_PARCELA` e `ID_FMAPGTO`.

Estado atual:

- a consulta principal traz `N_PARCELAS`, `INTERVALO`, `INTERVALO_VAR`, `ENTRADA`, `DT_PEDIDO` e `DT_VALIDA`;
- a aplicacao monta as parcelas em memoria quando nao existem parcelas detalhadas.

Exemplo validado:

- pedido `415`;
- total em `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`;
- parcelamento `A prazo 3x`;
- `N_PARCELAS = 3`;
- `INTERVALO_VAR = 030 030 030`.

## Lentidao ao consultar pedidos

Causa encontrada:

- cada chamada ao `isql.exe` custa tempo fixo relevante;
- a versao anterior consultava parcelas e plano pedido por pedido;
- para 10 pedidos, o fluxo podia virar mais de 20 chamadas nativas.

Estado atual:

- a consulta principal foi enriquecida com dados de parcelamento;
- quando `QTD_PARCELAS = 0`, a aplicacao nao consulta plano por pedido;
- as parcelas sao calculadas em memoria.

Resultado medido em base `NOTEBOOKEDGAR`:

- fluxo antigo: cerca de 45 segundos para 10 pedidos;
- consulta consolidada: cerca de 2,1 segundos.

Ao criar novas funcionalidades:

- nao fazer uma consulta nativa por registro listado;
- preferir enriquecer a query principal;
- calcular em memoria quando os dados necessarios ja foram retornados;
- medir com uma base real antes de concluir que o problema e rede ou tamanho da base.

## Erro ao gerar PDF por bloqueio de `QuestPDF.dll`

Mensagem observada:

```text
Could not load file or assembly '...\QuestPDF.dll'.
Uma politica de Controle de Aplicativo bloqueou este arquivo. (0x800711C7)
```

Mitigacao aplicada:

- publicacao oficial single-file;
- `QuestPDF.dll` nao fica solto na pasta de instalacao;
- instalador remove DLLs antigas de publicacoes multi-file.

Se persistir:

- verificar AppLocker/WDAC/antivirus;
- liberar a pasta instalada;
- considerar assinatura digital do executavel em versao futura.
