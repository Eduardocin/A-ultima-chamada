# Variantes dos props — Implementation Plan

> Execução inline com as skills writing-plans e executing-plans. Reusar o worktree atual e o PR #8. Validação visual apenas, conforme pedido do usuário.

**Goal:** acrescentar versões restauradas dos barris, caixas e cercas existentes, vinculadas ao After.
**Spec:** `docs/specs/plaza-pair-audit.md`, VAR-01..03.
**Architecture:** três PNGs editados a partir das referências atuais; importação e referências serializadas pelo Unity Editor. Nenhuma alteração no comportamento runtime da transformação.

- [x] Gerar `Props/PlazaWoodenBarrelAfter.png`, `Props/PlazaWoodenCrateAfter.png` e `Structures/PlazaIronFenceAfter.png`, sem substituir os originais.
- [x] `AgentScripts/PlazaRestoredProps.cs`: preservar cena aberta em backup, importar com PPU/pivô proporcionais ao apoio e largura das peças, acrescentar pares à configuração e à apresentação da V2. Preservar alterações locais e stage do usuário.
- [x] Comparar visualmente Before/After dos três tipos; inspecionar todas as instâncias, referências e preservação física. Registrar capturas/limites em `docs/plaza-restored-props-evidence.md`; não executar testes ou percursos.
- [x] Atualizar documentação e PR #8 com os arquivos desta alteração e a cena aberta preservada, após conferir o diff. Não fazer merge remoto.

Evidência: oito instâncias pareadas nos dois estados, imagens de contexto e peças isoladas visualizadas, zero transforms/colisores/telhados alterados pela autoria. Commit de arte `27a2329`; envio para a branch do PR #8. Sem testes automatizados ou Play Mode nesta revisão.
