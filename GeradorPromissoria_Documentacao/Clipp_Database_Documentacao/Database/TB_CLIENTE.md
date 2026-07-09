# TB_CLIENTE

## Campos principais
- ID_CLIENTE
- NOME
- CONTATO
- END_CEP
- END_TIPO
- END_LOGRAD
- END_NUMERO
- END_COMPLE
- END_BAIRRO
- ID_CIDADE

Utilizacao:
- Preencher automaticamente o devedor.

## Pessoa fisica
Tabela:
- TB_CLI_PF

Relacionamento:
- TB_CLI_PF.ID_CLIENTE = TB_CLIENTE.ID_CLIENTE

Campos relevantes:
- CPF
- IDENTIDADE
- NOME_PAI
- NOME_MAE
- PROFISSAO

## Pessoa juridica
Tabela:
- TB_CLI_PJ

Relacionamento:
- TB_CLI_PJ.ID_CLIENTE = TB_CLIENTE.ID_CLIENTE

Campos relevantes:
- CNPJ
- NOME_FANTA
- INSC_ESTAD
- INSC_MUNIC
