# Amostra de vida na Praça — Implementation Plan

> **For agentic workers:** executar inline com superpowers:executing-plans. O usuário autorizou a amostra; não abrir novo worktree nem repetir gates de aprovação. Validação reduzida substitui TDD por etapa nesta sessão. Não fazer commit/push.

**Goal:** Demonstrar uma árvore com vento/pétalas e melhorar a leitura do Elias com visual 35% maior.
**Architecture:** Material local URP 2D e componente de apresentação da árvore com ParticleSystem; sprites nativos derivados para Elias usando as mesmas texturas e pivôs.
**Tech Stack:** Unity 6000.5.9f1, URP 2D instalada, C#, HLSL, ParticleSystem e UnityEditor.
**Spec:** [plaza-life-sample.md](../../specs/plaza-life-sample.md), VIDA-01..04.

## Global Constraints

Preservar o worktree `codex/aurora-large-map`, edições/stage do usuário, câmera size 7,5, física, controles, animação do Elias, arte original, mapa e narrativa. Autoria de assets/cena pelo Editor. Sem pacotes novos, alteração do renderer global, geração de imagens, áudio, commit ou push.

## Arquivos e tarefas

- [x] `Assets/Shaders/Environment/TreeBreeze.shader`: adaptação local do Sprite-Lit da URP instalada; amostragem deslocada apenas na copa nos passes lit/normal/fallback.
- [x] `Assets/Shaders/Environment/Petal.shader`: pétala simples procedural para partículas pequenas, sem textura nova gerada.
- [x] `Assets/Scripts/World/TreeBreezeEffect.cs`: referências explícitas de renderer, sprites e partículas; vento mais fraco no Before, pétalas somente After; reset ao desativar. Sem buscas globais.
- [x] `AgentScripts/PlazaLifeSample.cs`: baseline/backup da cena aberta, sprites derivados em `Assets/Art/Characters/Elias/Presentation/EliasVisual135.asset`, materiais em `Assets/Materials/PlazaLifeSample`, referências e emissor apenas na árvore selecionada; salvar a V2 pelo Editor.
- [x] Verificação final curta e evidências em `docs/evidence/plaza-life-sample/`; relatório em `docs/plaza-life-sample-evidence.md`. Não criar fixtures que apenas espelhem o código.

## Review Focus

O shader mantém a iluminação e o tronco inferior sem movimento; o recorte UV acompanha o sprite atual e não amostra outros assets; nenhuma física é ampliada junto com Elias; os 20 sprites conservam o apoio e nomes de idle; pétalas param/limpam ao sair do After ou desativar. Avaliar esses pontos em uma única revisão final e na observação Play.
