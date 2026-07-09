# PRD - CMR Document Center

## Objetivo

Fornecer uma aplicacao Windows simples para gerar notas promissorias e recibos em PDF, reduzindo retrabalho por meio de integracao opcional com o ERP Clipp.

## Publico-alvo

- clientes que usam Clipp;
- equipes administrativas que precisam gerar documentos de cobranca;
- usuarios que precisam continuar trabalhando mesmo sem conexao com o banco Clipp.

## Escopo atual

- Geracao de nota promissoria em PDF.
- Geracao de recibo em PDF.
- Preenchimento manual dos dados.
- Integracao opcional com Clipp via Firebird.
- Leitura de configuracao em `cmr.ini`.
- Carregamento automatico do emitente.
- Bloqueio dos campos do emitente quando os dados vem do Clipp.
- Liberação dos campos do emitente quando a integracao falha.
- Listagem de pedidos recentes.
- Pesquisa de pedidos por numero ou cliente.
- Importacao de devedor, CPF/CNPJ, RG, endereco, numero do pedido, valor total e parcelas.
- Calculo de parcelas quando o Clipp nao possui registros detalhados em `TB_PED_VENDA_PARCELAS`.
- Instalador para Windows 10/11.

## Fora de escopo

- Alterar dados no Clipp.
- Cadastrar clientes.
- Cadastrar pedidos.
- Controle financeiro completo.
- Sincronizacao bidirecional.
- Descoberta automatica de servidor/porta.
- Edicao da configuracao Clipp pela interface.
- Uso de caminho UNC para abrir base Firebird remota.

## Criterios de aceite atuais

- Aplicacao abre mesmo sem integracao Clipp.
- Usuario consegue gerar documentos manualmente.
- Com Clipp configurado, pedidos recentes carregam.
- Pedido importado preenche dados do documento.
- Valor do pedido nao deve ficar zerado quando `TB_PEDIDO_VENDA_TOT.VLR_TOTAL` contem valor.
- Parcelamento deve funcionar mesmo quando `TB_PED_VENDA_PARCELAS` esta vazia.
- Instalador inclui assets, `cmr.ini`, runtime Firebird nativo e icone.

