# Template — Avaliação de Sessão XX

> Copiar para `docs/sessions/SESSAO-XX-AVALIACAO.md` ao fim da sessão.
> Regras: sem elogio vazio; todo apontamento cita arquivo/trecho; severidades
> obrigatórias; vazamento entre tenants = [CRÍTICO] e bloqueia a próxima sessão.

## Escopo

- **Objetivo da sessão:** (copiar do guia)
- **Cumprido?** Sim / Parcial / Não — e por quê, sem rodeios.

## Problemas encontrados

### [CRÍTICO]
> Bugs, falhas de segurança, qualquer chance de vazamento entre tenants,
> dados sensíveis logados, autenticação/autorização contornável.

- `arquivo.cs:linha` — descrição do problema, impacto, correção proposta.

### [IMPORTANTE]
> Design que vai custar caro: regra de negócio em handler, acoplamento errado,
> ausência de teste em fluxo crítico, invariante não protegida no aggregate.

- ...

### [MENOR]
> Nomenclatura, estilo, oportunidades pequenas.

- ...

## Aderência à arquitetura

- Slices respeitados? Regra de negócio vazou para handlers?
- ADRs violados? Quais e onde?
- Query filters cobrindo todas as entidades tenant-scoped novas?

## O que está tecnicamente sólido

> Somente com justificativa técnica concreta. Se não houver nada digno de nota,
> escrever "nada excepcional a registrar" — isso é uma resposta válida.

- ...

## Dívidas geradas nesta sessão

(registrar também no `04-BACKLOG.md`)

## Veredito

Uma frase honesta sobre a qualidade da sessão e se a próxima pode começar.
Ex.: "Sessão cumpriu o escopo, mas o item [CRÍTICO] nº 1 precisa ser resolvido
antes da Sessão 05 começar."
