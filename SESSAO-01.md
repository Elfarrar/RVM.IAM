# Sessão 01 — Setup e Esqueleto do Domínio

## Objetivo

Sair do zero para uma solução .NET que compila, testa e sobe Postgres localmente,
com o primeiro aggregate (`Tenant`) modelado com comportamento real — não uma
classe de propriedades públicas.

## Pré-requisitos (verificar antes de começar)

- .NET SDK 8+ instalado (`dotnet --version`)
- Docker rodando (`docker ps`)
- Decidir: nome do projeto (Sentinel?) e versão do .NET → registrar no STATE.md

## Entregas (critérios de aceite)

1. **Solução e projetos**
   - `Sentinel.Domain`, `Sentinel.Infrastructure`, `Sentinel.Api`,
     `Sentinel.Domain.Tests`, `Sentinel.Api.IntegrationTests`
   - `Directory.Build.props` com `Nullable`, `ImplicitUsings`,
     `TreatWarningsAsErrors=true`
2. **Infra local**
   - `docker-compose.yml` com PostgreSQL
   - `DbContext` na Infrastructure, migration inicial aplicando
3. **Aggregate `Tenant` (domínio rico de verdade)**
   - VOs: `TenantId` (strongly-typed id), `TenantName` (validação no construtor),
     `Slug` (normalizado, usado futuramente para subdomínio)
   - Fábrica `Tenant.Create(...)` que impõe invariantes; construtor privado
   - Estado: `Active | Suspended`, com métodos `Suspend()`/`Reactivate()` que
     protegem transições inválidas
   - Coleção de eventos de domínio (base `Entity`/`AggregateRoot` em `Common`)
   - **Setters privados. Nenhuma propriedade pública mutável.**
4. **Testes de domínio**
   - Criação válida, nome inválido, slug normalizado, transições de estado
     inválidas lançando exceção de domínio (`DomainException` própria)
5. **CI** — GitHub Actions: restore, build, test em PR e push na main

## Fora do escopo (NÃO fazer nesta sessão)

- Identity, usuários, login — nada disso ainda
- Endpoints além de um health check
- Frontend

## Armadilhas previstas

- **Strongly-typed IDs + EF Core** exigem `ValueConverter`. Configurar já na
  migration inicial para não retrabalhar.
- Não usar `record` com setters públicos no aggregate "porque é rápido" —
  quebra o propósito do domínio rico.
- Resistir à tentação de já criar `ApplicationUser`. O Identity entra na Sessão 03
  com a atenção que o ADR-002 exige.

## Ao encerrar

Seguir o protocolo de encerramento do `CLAUDE.md`: avaliação crítica,
atualizar STATE.md, gerar `SESSAO-02.md` detalhado com base no que realmente
foi construído (o esboço da 02 está no roadmap).
