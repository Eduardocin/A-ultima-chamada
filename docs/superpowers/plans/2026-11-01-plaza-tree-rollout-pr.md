# Árvores da Praça e encaminhamento dos PRs — Implementation Plan

> **For agentic workers:** execução inline com superpowers:executing-plans, no worktree atual. Reaproveitar testes já executados e fazer somente a verificação final afetada. O usuário autorizou push/PR para development e escolheu carta como fragmento + duas pistas. Merge remoto não autorizado.

**Goal:** Expandir o efeito aprovado às árvores existentes e publicar os PRs para a base confirmada.
**Architecture:** `TreeBreezeEffect` ganha fase/velocidade por instância e referência explícita à câmera para limitar pétalas. Autoria pelo Editor reaproveita o emissor/material da amostra e os pares de apresentação existentes.
**Tech Stack:** Unity 6000.5.9f1, URP 2D e ParticleSystem existentes, C#, Git e GitHub conectado.
**Spec:** [plaza-tree-rollout.md](../../specs/plaza-tree-rollout.md), ARV-01..04 e PR-01.

## Tarefas

- [x] `Assets/Scripts/World/TreeBreezeEffect.cs`: fase/velocidade e câmera explícitas, cache do renderer de partículas; limpeza fora da câmera e no Before/disable.
- [x] `AgentScripts/PlazaTreeRollout.cs`: inventário/baseline/backup, autoria apenas dos pares de árvores, emissores leves e materiais locais, salvar V2; observação final e relatório em `docs/evidence/plaza-tree-rollout/`.
- [x] `docs/plaza-tree-rollout-evidence.md`: contagens reais, resultados, limites e estado de entrega. Atualizar README e histórico da amostra sem apagar evidências anteriores.
- [x] Auditar arquivos do commit e base remota, excluir .vscode/ProjectSettings/cache/_Recovery e manter alterações do usuário. Incluir assets necessários com metas.
- [x] Preparar encaminhamento da FE-02 e PR da Praça para a base confirmada, resolver conflitos necessários preservando contratos aprovados e registrar checagem afetada. Push normal, sem força e sem merge de PR.

## Revisão final

Conferir que arbustos não receberam o efeito, árvores mantêm pés/colisão, fases diferem, partículas fora da câmera são limpas, não existem referências quebradas, a origem/base do PR está correta e o conteúdo acumulado não sobrescreve alterações já integradas pela equipe. Revisão focada; sem auditoria repetida das suítes antigas.

## Direcionamentos durante a execução

PR #6 revisado antes da publicação; compatibilidade registrada em `docs/pr-06-narrative-review.md`. Borboletas e vasos solicitados pelo usuário entraram no plano local de `docs/specs/plaza-restored-fauna.md`; concluídos e verificados em frames reais. A correção automática de telhados foi cancelada pelo usuário após seus próprios ajustes; preservar os assets/cena atuais, não retomar o helper experimental nem incluir seus relatórios como aceite desta entrega.

Verificação dirigida concluída: 1/1 conteúdo V2, 3/3 caminhada (medição de passos do teste corrigida), fluxo de interação e observação de árvores/borboletas/vasos. Revisão final focada não encontrou problemas importantes. Sem repetição das suítes gerais.

Pedido posterior: completar os pares de objetos duplicados. Plano `docs/specs/plaza-pair-audit.md` executado; 36 referências corrigidas e comparação visual Before/After sem problemas entre pares disponíveis. Não houve novo teste automatizado nem percurso em Play após esse pedido, conforme instrução do usuário.

Publicação: [FE-02 #7](https://github.com/Eduardocin/A-ultima-chamada/pull/7) e [Praça V2 #8](https://github.com/Eduardocin/A-ultima-chamada/pull/8), ambos para development. Snapshot do trabalho anterior em 800001d; integração de contratos/efeitos em 0ee2a05; base development registrada sem mudanças de conteúdo em 27911fd. Push normal realizado; nenhum merge remoto.
