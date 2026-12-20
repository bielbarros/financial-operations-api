# Parte 4 — Application

Português · [English](04-application.en.md)

Registro dos casos de uso em `src/FinancialOperations.Application`. Cada operação tem entrada, saída e uma classe com `ExecuteAsync`. A Application referencia o Domain e não referencia `DbContext`.

Contexto da trilha: [ROADMAP.md](ROADMAP.md).

## Contratos

| Interface | Para que serve |
| --- | --- |
| `ICustomerRepository` | Buscar cliente por `Id` e marcar cliente novo. |
| `IAccountRepository` | Buscar conta, contar contas, marcar conta nova e listar o extrato paginado. |
| `IUnitOfWork` | Confirmar, num único `SaveChangesAsync`, o que a sessão observou. |

`AddAsync` não grava. Ele só marca o objeto como novo. A gravação é o `SaveChangesAsync`. Por isso a transferência debita, credita e confirma uma vez.

## Casos de uso

| Classe | O que faz |
| --- | --- |
| `RegisterCustomer` | Cria o cliente no Domain e pede para salvar. |
| `OpenAccount` | Busca o cliente, gera o número com 8 dígitos a partir da contagem de contas e abre a conta. |
| `CreditAccount` | Busca a conta, chama `Credit` e confirma. |
| `DebitAccount` | Busca a conta, chama `Debit` e confirma. Saldo insuficiente sai do Domain. |
| `TransferBetweenAccounts` | Recusa a mesma conta, debita a origem, credita o destino e confirma uma vez. |
| `GetAccountStatement` | Valida página e período e pede o recorte ao repositório. Não chama `SaveChangesAsync`. |

A página do extrato começa em 1. O tamanho máximo é 100. `Skip` e `Take` são calculados no caso de uso. Filtro de data e de direção é opcional. A ordem combinada, da data mais recente para a mais antiga, é responsabilidade da implementação do repositório.

Cliente ou conta inexistente lança `CustomerNotFoundException` ou `AccountNotFoundException`, na Application. O Domain não sabe que uma busca voltou vazia.

## O que esta parte deixou para depois

As interfaces ganharam implementação na parte 5. A Api ainda não chama estes casos de uso. A unicidade do CPF no cadastro fica com o índice único do banco, criado na parte 5.
