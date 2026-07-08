# 03 — Roadmap por Sessões

> Cada sessão deve caber em um bloco de trabalho focado (2–4h de CLI).
> A instância CLI pode dividir uma sessão em duas se o escopo estourar —
> registrando isso no STATE.md. Nunca o contrário (juntar sessões).

## Fase 1 — Fundação

- [ ] **Sessão 01 — Setup e esqueleto do domínio**
  Solução .NET, projetos, EF Core + Postgres via docker-compose, aggregate `Tenant`,
  primeiros testes de domínio, CI básico (build + test).
- [ ] **Sessão 02 — Multi-tenancy de infraestrutura**
  `ITenantContext`, middleware de resolução de tenant, Global Query Filters,
  testes de integração provando isolamento (Testcontainers).
- [ ] **Sessão 03 — Identity multi-tenant**
  `ApplicationUser` com `TenantId`, índice único composto, `UserStore`/validators
  customizados (ADR-002), registro do tenant + primeiro admin (slice `RegisterTenant`).

## Fase 2 — Autenticação e usuários

- [ ] **Sessão 04 — Login e tokens**
  Slice de login (resolução de tenant → autenticação), emissão de JWT com claims de
  tenant e permissões, refresh token rotativo (ADR-004), lockout.
- [ ] **Sessão 05 — Convites**
  Aggregate `Invitation` (token, expiração, status), slices `InviteUser` e
  `AcceptInvitation`, envio de email (fake/console no dev).
- [ ] **Sessão 06 — Gestão de usuários**
  Listar/ativar/desativar/remover usuários do tenant, regras no domínio
  (ex.: não desativar o último admin — invariante do `Tenant`).

## Fase 3 — RBAC e auditoria

- [ ] **Sessão 07 — Roles e permissões (domínio + API)**
  Catálogo canônico de `Permission`, aggregate `Role` por tenant, CRUD de roles,
  atribuição a usuários.
- [ ] **Sessão 08 — Autorização por policy**
  `IAuthorizationPolicyProvider` dinâmico (ADR-005), proteger todos os endpoints
  existentes, testes de autorização (403 vs 404 entre tenants).
- [ ] **Sessão 09 — Auditoria**
  `AuditEvent` imutável, captura via eventos de domínio + interceptor,
  endpoint de consulta com filtros e paginação.

## Fase 4 — Frontend

- [ ] **Sessão 10 — Setup React + auth flow**
  Vite + TS, roteamento, cliente HTTP com refresh automático, telas de login e
  aceitar convite, guarda de rotas.
- [ ] **Sessão 11 — Painel de usuários**
  Listagem, convite, ativação/desativação, atribuição de roles.
- [ ] **Sessão 12 — Roles e auditoria na UI**
  Editor de roles com checklist de permissões, tela de auditoria com filtros.
- [ ] **Sessão 13 — Polimento e UX de segurança**
  Estados de erro, loading, empty states, feedback de permissões negadas,
  revisão de acessibilidade básica.

## Fase 5 — Portfólio-ready

- [ ] **Sessão 14 — Qualidade e segurança**
  Revisão de segurança guiada (OWASP ASVS nível 1 como checklist), rate limiting
  em endpoints de auth, headers de segurança, cobertura dos fluxos críticos.
- [ ] **Sessão 15 — README, deploy e demo**
  README com arquitetura e screenshots, docker-compose completo, seed de demo,
  deploy (Fly.io/Render/Azure), roteiro de demonstração para entrevistas.

## Pós-MVP (puxar do backlog quando o MVP fechar)

MFA (TOTP) → Política de senha por tenant → Sessões ativas/revogação →
API Keys → SSO externo (OpenIddict) → Webhooks.
