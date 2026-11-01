# Árvores da Praça e encaminhamento dos PRs — Implementation Plan

> **For agentic workers:** execução inline com superpowers:executing-plans, no worktree atual. Reaproveitar testes já executados e fazer somente a verificação final afetada. O usuário já autorizou push/PR; não autorizou merge. A escolha da base está pendente de esclarecimento factual.

**Goal:** Expandir o efeito aprovado às árvores existentes e publicar os PRs para a base confirmada.
**Architecture:** `TreeBreezeEffect` ganha fase/velocidade por instância e referência explícita à câmera para limitar pétalas. Autoria pelo Editor reaproveita o emissor/material da amostra e os pares de apresentação existentes.
**Tech Stack:** Unity 6000.5.9f1, URP 2D e ParticleSystem existentes, C#, Git e GitHub conectado.
**Spec:** [plaza-tree-rollout.md](../../specs/plaza-tree-rollout.md), ARV-01..04 e PR-01.

## Tarefas

- [ ] `Assets/Scripts/World/TreeBreezeEffect.cs`: fase/velocidade e câmera explícitas, cache do renderer de partículas; limpeza fora da câmera e no Before/disable.
- [ ] `AgentScripts/PlazaTreeRollout.cs`: inventário/baseline/backup, autoria apenas dos pares de árvores, emissores leves e materiais locais, salvar V2; observação final e relatório em `docs/evidence/plaza-tree-rollout/`.
- [ ] `docs/plaza-tree-rollout-evidence.md`: contagens reais, resultados, limites e estado de entrega. Atualizar README e histórico da amostra sem apagar evidências anteriores.
- [ ] Auditar arquivos do commit e base remota, excluir .vscode/ProjectSettings/cache/_Recovery e manter alterações do usuário. Incluir assets necessários com metas.
- [ ] Preparar encaminhamento da FE-02 e PR da Praça para a base confirmada, resolver conflitos necessários preservando contratos aprovados e registrar checagem afetada. Push normal, sem força e sem merge de PR.

## Revisão final

Conferir que arbustos não receberam o efeito, árvores mantêm pés/colisão, fases diferem, partículas fora da câmera são limpas, não existem referências quebradas, a origem/base do PR está correta e o conteúdo acumulado não sobrescreve alterações já integradas pela equipe. Revisão focada; sem auditoria repetida das suítes antigas.
