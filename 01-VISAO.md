# 01 — Visão do Produto: Sentinel IAM

## Resumo

SaaS de gerenciamento de identidade e acesso (IAM) multi-tenant. Empresas se cadastram
como tenants; cada tenant tem pelo menos um **Admin** que gerencia toda a segurança da
sua organização: usuários, roles, permissões, políticas de senha, MFA e auditoria.

Objetivo primário: **portfólio** — demonstrar domínio de .NET, segurança, multi-tenancy,
modelagem de domínio rica e um frontend React profissional.

## Personas

| Persona | Descrição |
|---|---|
| **Platform Owner** | Dono do SaaS. Vê tenants, planos, métricas globais. (escopo reduzido no MVP) |
| **Tenant Admin** | Admin da empresa. Gerencia usuários, roles, permissões, políticas e auditoria do seu tenant. |
| **Membro** | Usuário comum do tenant. Faz login, gerencia o próprio perfil e MFA. |

## Escopo do MVP (Fases 1–3 do roadmap)

1. **Onboarding de tenant** — empresa se registra, primeiro usuário vira Admin.
2. **Autenticação** — login com email/senha (Identity), JWT access token + refresh token
   rotativo, lockout, confirmação de email.
3. **Gestão de usuários** — Admin convida usuários por email (fluxo de convite com token
   e expiração), ativa/desativa, remove.
4. **RBAC** — roles customizadas por tenant, permissões granulares (ex.: `users.read`,
   `users.invite`, `roles.manage`), atribuição de roles a usuários, autorização por
   permission no backend (policy-based).
5. **Auditoria** — log imutável de eventos de segurança (login, falha de login,
   mudança de role, convite, etc.) consultável pelo Admin.
6. **Frontend** — painel do Admin (usuários, roles, auditoria) + telas de auth
   (login, aceitar convite, esqueci senha) + perfil do membro.

## Pós-MVP (backlog, não prometer antes da hora)

- MFA (TOTP) obrigatório por política do tenant
- Política de senha configurável por tenant
- API Keys / service accounts por tenant
- SSO (OIDC como identity provider externo — Google/Microsoft login)
- Webhooks de eventos de segurança
- Sessões ativas do usuário (listar/revogar dispositivos)
- Billing/planos (provavelmente fake para portfólio)

## Decisões de produto já tomadas

- **Email é único por tenant, não globalmente.** O mesmo email pode existir em dois
  tenants distintos (como no Slack). Consequência: login exige identificar o tenant
  (subdomínio ou campo no login). Ver ADR-002 em `02-ARQUITETURA.md`.
- **Isolamento: banco compartilhado, discriminado por `TenantId`.** Suficiente para
  portfólio e é o modelo mais comum em SaaS reais de porte pequeno/médio.
- **O Platform Owner NÃO acessa dados internos dos tenants** no MVP — apenas metadados
  (nome, plano, contagem de usuários).

## O que este projeto NÃO é

- Não é um servidor OAuth2/OIDC completo (não vamos reimplementar o IdentityServer).
  Se SSO entrar, será via OpenIddict e como fase avançada, documentada à parte.
- Não é um produto para produção real — mas o código deve ser escrito como se fosse.
