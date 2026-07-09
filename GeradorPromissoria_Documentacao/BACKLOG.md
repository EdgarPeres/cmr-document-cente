# Backlog

## Concluido

- [x] Aplicacao WPF para geracao de documentos.
- [x] Nota promissoria em PDF.
- [x] Recibo em PDF.
- [x] Valor por extenso.
- [x] Selo da nota promissoria publicado em `Assets`.
- [x] Icone personalizado do executavel.
- [x] Integracao Clipp por `cmr.ini`.
- [x] Secao `[FB]`.
- [x] Suporte a formato `Database=HOST/PORT:C:\...\CLIPP.FDB`.
- [x] Suporte a formato separado `Host`, `Port`, `Database`.
- [x] Bloqueio de caminho UNC remoto.
- [x] Adaptador nativo remoto para Firebird com `Legacy_Auth`.
- [x] Integracao opcional com preenchimento manual quando Clipp falha.
- [x] Carregamento automatico do emitente.
- [x] Campos de emitente somente leitura quando carregados do Clipp.
- [x] Listagem de pedidos recentes.
- [x] Consulta de pedidos por numero ou cliente.
- [x] Importacao de devedor, CPF/CNPJ, RG e endereco.
- [x] Valor total por `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`.
- [x] Fallback por soma de parcelas.
- [x] Fallback de parcelas por `TB_PARCELAMENTO`.
- [x] Otimizacao para evitar consultas nativas por pedido quando nao ha parcelas detalhadas.
- [x] Publicacao single-file self-contained.
- [x] Instalador Inno Setup validado.
- [x] Primeira implantacao em cliente.

## Proximas melhorias tecnicas

- [ ] Reduzir o pacote `FirebirdServico` para incluir apenas arquivos realmente necessarios ao adaptador nativo.
- [ ] Criar versionamento semantico formal para builds entregues.
- [ ] Criar changelog por release.
- [ ] Considerar assinatura digital do executavel/instalador.
- [ ] Melhorar logs de diagnostico da integracao Clipp.
- [ ] Criar testes automatizados para calculo de parcelas.

## Proximas funcionalidades

- [ ] Historico local de documentos gerados.
- [ ] Numeracao automatica configuravel.
- [ ] Impressao direta.
- [ ] Tela de diagnostico tecnico da integracao.
- [ ] Exportar pacote de suporte com `cmr.ini` sanitizado e logs.

