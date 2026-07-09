# Dominio

## Produto

CMR Document Center gera documentos comerciais a partir de dados manuais ou importados do ERP Clipp.

## Entidades

### Emitente

Empresa que emite o documento.

Origem:

- Clipp, quando a integracao funciona;
- preenchimento manual, quando a integracao esta indisponivel.

Regra:

- emitente carregado do Clipp fica somente leitura;
- emitente manual fica editavel.

### Devedor/Cliente

Pessoa fisica ou juridica associada ao pedido.

Origem:

- Clipp, ao importar pedido;
- preenchimento manual.

Campos usados:

- nome;
- CPF/CNPJ;
- RG quando pessoa fisica;
- endereco.

### Pedido

Origem dos dados comerciais importados do Clipp.

Regras:

- `ID_PEDIDO` preenche o numero do documento;
- valor total vem de `TB_PEDIDO_VENDA_TOT.VLR_TOTAL`;
- pedido pode ter parcelas detalhadas ou apenas plano de parcelamento.

### Parcela

Representa uma cobranca individual.

Origem:

- `TB_PED_VENDA_PARCELAS`, quando existe;
- calculada a partir de `TB_PARCELAMENTO`, quando nao existe detalhe.

Regras:

- se houver mais de uma parcela, nota promissoria gera um documento por parcela no mesmo PDF;
- recibo permite selecionar parcelas importadas;
- valor da ultima parcela absorve diferencas de arredondamento.

### Nota promissoria

Documento PDF gerado com:

- emitente;
- devedor;
- numero;
- valor;
- valor por extenso;
- emissao;
- vencimento;
- local de pagamento;
- observacoes;
- selo em `Assets/SELO_PROMISSORIA.png`.

### Recibo

Documento PDF gerado com:

- pagador;
- CPF/CNPJ;
- valor;
- valor por extenso;
- referencia;
- local;
- data;
- observacoes;
- parcela selecionada, quando veio de pedido parcelado.

## Regras de negocio principais

- A integracao com Clipp e opcional.
- Falha de conexao nao impede uso manual.
- Banco Clipp nunca e alterado.
- Geracao de PDF nao depende de integracao ativa, desde que dados obrigatorios sejam preenchidos.
- Dados importados podem preencher nota promissoria e recibo.

