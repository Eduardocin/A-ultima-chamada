# Central Borders Implementation Plan

> **For agentic workers:** superpowers:executing-plans inline, autorizado «vamos terminar a task» após o recorte central. Uma revisão independente ao final. Não pausar novamente para aprovação do plano.

**Goal:** Ornamentar e orientar os caminhos centrais com pequenas barreiras físicas e plantio, mantendo as laterais e regiões abertas.

**Architecture:** Novos grupos sob VillageDressing/CentralRouteBorders com WorldDepthOrder e colliders somente nas bases. Acrescentar pares ao VillageDecorPresentation existente. Ferramenta Editor autossuficiente protege/valida a cena; zero runtime novo.

**Tech Stack:** Unity6000.5.9f1, URP2D, Pipeline CLI e Unity Test Framework existentes.

**Spec:** docs/superpowers/specs/2026-10-27-aurora-central-borders-design.md

## Global constraints / review focus

- Só V2, piso e objetos atuais intactos, zero nova geração/pacote/configuração. Sem cercar periferia ou pátio. Pares antigos153preservados, novosBefore/After explícitos.
- Posições saem das40bordas auditadas, sem coordenadas históricas aplicadas. Rejeitar candidatos conflitantes, sem deslocar originais.
- Verificar especialmente: largura integral do piso claro, acesso lateral nas lacunas, bases que realmente bloqueiam sem halo invisível, flora apoiada no pavimento e persistência das153ligações anteriores.

### Task1 — integração e prova

**Files:** AgentScripts/CentralRouteBorders.cs; Assets/Tests/PlayMode/CentralRouteBordersTests.cs; cenaV2 editada só pelo Editor; docs/evidence/village-route-borders e evidências/handoff.

**Interfaces:** helper Backup(), Integrate(), Validate(); componente existente Binding(renderer,before,after,light) e RefreshPresentation(). Proposta JSON contém16runs/40edges, sem alteração de piso.

- [x] Backup atual, hashes/snapshot das cores e poses; esperadoBefore/EditMode, proteção antes dos testes.
- [x] Criar2testes salvos: conjuntos nos4braços e novos sólidos fora das806células caminháveis/rotas2×2; transição completa/reversão/contato e afastamento. Rodar CentralRouteBorders: esperadoRED ausência do grupo.
- [x] Criar grupos, muretas/floreiras e plantas apoiadas usando arte aprovada; verificar colisão antes de criar, rejeitar conflito. Anexar pares preservando153antigos; salvarBefore.
- [x] Rodar CentralRouteBordersGREEN e Village+Central com filtros explícitos, sem outros mapas. Capturar Before/After em Play com frames avançando e overview. Verificar piso e originais preservados; deixar salvoBefore.
- [x] Revisão final independente, evidências e handoff; manter tudo local. Percurso histórico anterior continua separado.
