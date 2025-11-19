# TesteVerFlow

Sistema simples em C# usando DDD para auxiliar um comerciante a controlar o fluxo de caixa diário e consultar o consolidado de saldos.

## Como executar localmente
1. **Restaurar dependências**
   ```bash
   dotnet restore
   ```
2. **Rodar os testes**
   ```bash
   dotnet test
   ```
3. **Subir a API**
   ```bash
   dotnet run --project src/TesteVerFlow.Api
   ```
4. Acesse `https://localhost:5001/swagger` (ou a porta exibida no console) para usar o Swagger UI.

## Estrutura em camadas (DDD)
- `TesteVerFlow.Domain`: Entidades (`CashFlowEntry`), agregados de valor (`DailyBalance`), enumerações e contratos (`ICashFlowEntryRepository`). Também expõe o serviço de domínio `DailyBalanceCalculator` que conhece as regras de consolidação.
- `TesteVerFlow.Application`: Define contratos de entrada/saída e serviços de aplicação (`CashFlowEntryAppService` e `DailyConsolidatedAppService`). O objetivo é orquestrar casos de uso, validar dados e converter entidades para DTOs.
- `TesteVerFlow.Infrastructure`: Implementa a porta de saída usando um repositório em memória (`InMemoryCashFlowEntryRepository`) e compõe as dependências via extensions methods.
- `TesteVerFlow.Api`: Minimal API que injeta os serviços e disponibiliza endpoints REST para lançamentos e consolidados.
- `TesteVerFlow.Tests`: Testes com xUnit garantindo o registro de lançamentos e o cálculo consolidado.

Cada camada conhece apenas a imediatamente inferior, mantendo baixo acoplamento e respeitando SOLID.

## Endpoints principais
- `POST /api/lancamentos`: cria um lançamento. Exemplo de corpo:
  ```json
  {
    "date": "2024-05-10",
    "description": "Venda cartão",
    "amount": 320.50,
    "type": 1
  }
  ```
- `GET /api/lancamentos?date=2024-05-10`: lista lançamentos (todos ou por data específica).
- `GET /api/consolidados`: retorna o saldo diário consolidado para todas as datas cadastradas.
- `GET /api/consolidados/{date}`: retorna o consolidado de uma data.

## Padrões e boas práticas aplicadas
- Separação de camadas com DDD e injeção de dependências.
- Serviços de domínio para encapsular regras de cálculo.
- DTOs específicos para requests/responses, evitando vazamento de entidades.
- Testes unitários para validar regras críticas.

## Próximos passos sugeridos
- Persistir dados em banco relacional ou NoSQL.
- Adicionar autenticação e autorização para separar permissões.
- Criar observabilidade (logs estruturados e métricas) para operação em produção.

Para detalhes visuais da arquitetura consulte `docs/desenho-da-solucao.md`.
