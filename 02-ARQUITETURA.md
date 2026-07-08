# 02 — Arquitetura e Decisões (ADRs)

> Novas decisões arquiteturais DEVEM ser registradas aqui como ADRs numerados.
> Uma decisão só é revertida com um novo ADR que substitui o anterior.

## Stack

| Camada | Tecnologia |
|---|---|
| Backend | ASP.NET Core (.NET 8+), Minimal APIs |
| Identidade | ASP.NET Core Identity (customizado p/ multi-tenant) |
| Persistência | EF Core + PostgreSQL |
| Auth de API | JWT (access curto ~10min) + refresh token rotativo em cookie httpOnly |
| Frontend | React 18 + TypeScript + Vite, TanStack Query, React Router |
| Testes | xUnit + Testcontainers (integração), Vitest (front) |

## Organização do código (Vertical Slices + Domínio rico)

```
src/
  Sentinel.Api/
    Features/                  # Vertical slices
      Tenants/
        RegisterTenant/        # Command + Handler + Endpoint + Validator no mesmo lugar
      Users/
        InviteUser/
        AcceptInvitation/
      Roles/
        CreateRole/
        AssignRole/
      Audit/
        ListAuditEvents/
    Common/                    # Behaviors, resultados, middleware de tenant
  Sentinel.Domain/             # Aggregates, VOs, eventos de domínio, invariantes
    Tenants/                   # Tenant (aggregate root)
    Invitations/               # Invitation (aggregate root)
    Roles/                     # Role, Permission (VO)
    Audit/                     # AuditEvent
  Sentinel.Infrastructure/     # EF Core, Identity stores, email, migrations
tests/
  Sentinel.Domain.Tests/
  Sentinel.Api.IntegrationTests/
frontend/
  src/features/...             # espelha os slices do back
```

**Regra de ouro:** o slice orquestra, o domínio decide. Ex.: `Invitation.Accept(token, clock)`
valida expiração e status dentro do aggregate; o handler só carrega, chama e persiste.

**Honestidade sobre o Identity:** `ApplicationUser`, senha, lockout e tokens de reset são
território do ASP.NET Core Identity. Não tente envolver isso em aggregates — o domínio
rico se aplica a `Tenant`, `Invitation`, `Role` e `AuditEvent`.

## ADRs

### ADR-001 — Vertical Slice Architecture com camada de domínio compartilhada
**Decisão:** slices por caso de uso na API; domínio rico em projeto separado.
**Motivo:** VSA pura tende a domínio anêmico; camadas Clean completas são cerimônia
demais para um projeto solo. O híbrido dá coesão por feature sem sacrificar invariantes.
**Consequência:** disciplina para não deixar regra de negócio vazar para handlers.

### ADR-002 — Email único por tenant (não global)
**Decisão:** unicidade de email é `(TenantId, NormalizedEmail)`.
**Motivo:** modelo B2B realista (Slack, Azure DevOps). Demonstra customização não trivial
do Identity — bom para portfólio.
**Consequência:** login precisa resolver o tenant ANTES de autenticar (subdomínio em
produção; no dev, campo "empresa" na tela de login ou header). O `UserStore` e os
validators padrão do Identity precisam ser substituídos — isso é trabalho real e
está previsto na Sessão 3. Alternativa rejeitada: email global (mais simples, menos
interessante e limita o produto).

### ADR-003 — Isolamento por TenantId + Global Query Filters
**Decisão:** banco único, coluna `TenantId` em toda entidade tenant-scoped,
`HasQueryFilter` global no `DbContext`, `TenantId` resolvido por middleware a partir
do JWT (claim `tenant_id`) e injetado via `ITenantContext`.
**Motivo:** padrão dominante em SaaS; barato; testável.
**Consequência:** o filtro global é a ÚNICA linha de defesa consistente — testes de
integração DEVEM provar que um tenant não lê dados de outro. `IgnoreQueryFilters()`
só é permitido em código do Platform Owner e exige justificativa em comentário.

### ADR-004 — JWT + refresh token rotativo
**Decisão:** access token JWT de vida curta em memória no front; refresh token opaco,
rotativo, com detecção de reuso, em cookie `httpOnly`/`Secure`/`SameSite=Strict`.
**Motivo:** padrão de segurança aceitável sem a complexidade de um IdP completo.
**Consequência:** endpoint `/auth/refresh`; revogação = invalidar família de refresh tokens.

### ADR-005 — Autorização por permissões (policy-based)
**Decisão:** permissões são strings estáveis (`users.invite`), agrupadas em roles
customizáveis por tenant. No backend, `[Authorize]` com policies geradas dinamicamente
por `IAuthorizationPolicyProvider` + `PermissionRequirement`. As permissões do usuário
entram como claims no JWT.
**Motivo:** roles fixas no token não escalam para RBAC customizável.
**Consequência:** mudança de role só vale no próximo token (aceitável; documentar).
Lista canônica de permissões vive no domínio, não em strings soltas.

### ADR-006 — MediatR: não usar (por enquanto)
**Decisão:** handlers são classes simples invocadas direto pelos endpoints; cross-cutting
(validação, logging) via filtros de endpoint ou decorators manuais.
**Motivo:** MediatR virou dependência comercial e adiciona indireção que não paga o custo
num projeto solo. Se a repetição doer, revisitar com novo ADR.

## Riscos conhecidos (manter os olhos abertos)

1. **Vazamento entre tenants** — risco nº 1 do projeto. Mitigação: query filters +
   testes de integração dedicados + avaliação de sessão trata como [CRÍTICO].
2. **Customização do Identity subestimada** — ADR-002 mexe em índices, stores e
   validators. Reservar uma sessão inteira só para isso.
3. **Scope creep** — IAM é um poço sem fundo (SSO, SCIM, MFA...). O backlog existe
   para segurar; o roadmap manda.
