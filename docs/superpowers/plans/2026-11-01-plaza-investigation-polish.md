# Praça — plano de implementação

> Execução nativa nesta sessão, conforme o fluxo já autorizado. Escopo aprovado no chat; sem nova rodada de aprovação para as escolhas rotineiras abaixo.

**Goal:** tornar as pistas legíveis, animar o aceno de Caio e reservar mais borboletas ao After.
**Architecture:** componentes de apresentação separados do estado da investigação; autoria de cena e assets exclusivamente pelas APIs do Unity Editor.
**Tech Stack:** Unity 6000.5.9f1, C#, URP 2D e ferramentas existentes.
**Spec:** `docs/superpowers/specs/2026-11-01-plaza-investigation-polish.md`.

## Restrições e decisões

- Preservar alterações locais, portão norte e telhados; publicação no PR #8 autorizada pelo usuário em 2026-11-02, sem merge.
- Preferência do usuário substitui bateria de testes por checagem visual dirigida, sem percorrer o mapa.
- Correção do usuário: o aceno é de Caio. A geração exploratória de Elias não será importada.
- Revisão local do diff e das evidências; sem subagentes nesta rodada para conter custo.

## Tarefa 1 — pistas (POL-01/02)

Arquivos: criar `Assets/Scripts/Investigation/ClueAura.cs`; alterar a cena V2 por `AgentScripts/PlazaInvestigationPolish.cs`; criar material/mesh de aura por APIs do Editor usando o shader unlit já existente.

- [x] Transferir `ClueObject` do banco do jardim para `InvestigationBench`, mantendo referências narrativas e substituindo somente seu renderer.
- [x] Posicionar carta na aproximação da entrada e foto junto à fonte; conservar os respectivos colliders e interação.
- [x] Adicionar halo pulsante e bilhete sobre o banco; ligar cada halo ao estado e `ClueData` explícitos.
- [x] Capturar os três pontos; observar o destaque desligar ao registrar cada pista.

## Tarefa 2 — borboletas (POL-04/05)

Arquivos: `Assets/Scripts/World/BlueButterflyFlight.cs`, helper e cena V2.

- [x] Fazer cache local de todos os renderers/asas, incluindo duplicatas; runtime usa estado/memória explícitos e Editor usa a prévia da fonte.
- [x] Configurar 8 grupos × 4 borboletas com malhas e material existentes.
- [x] Observar zero renderers no Before, voo no After e retorno a zero antes de recuperar Amizade numa partida nova.

## Tarefa 3 — aceno de Caio (POL-03)

Arquivos: `Assets/Art/Characters/Caio_Wave.png` e meta gerado pelo Editor; `Assets/Scripts/NPC/CaioIdleAnimator.cs`; `Assets/Prefabs/Narrative/CaioNarrative.prefab`.

- [x] Importar a folha gerada em quatro recortes; manter PPU 360 e pivot dos pés.
- [x] Configurar sequência de aceno com descanso entre ciclos no prefab narrativo, herdado pela V2.
- [x] Registrar frames reais do aceno sem deslocamento da raiz.
- [x] Corrigir o deslizamento visual dos desenhos com pivôs por quadro; observar os pés no mesmo ponto nos quatro sprites reais, preservando o quadro de descanso.

## Encerramento

- [x] Inspecionar Console, diff e capturas; registrar evidências/limites em `docs/plaza-investigation-polish-evidence.md`.
