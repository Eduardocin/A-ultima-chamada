# Lista de bugs

Tarefa S5-MA-04 (Marcos, UI / Áudio / Integração). Aberta em 2026-11-06. Lista viva: cada eixo atualiza o status dos seus itens, e o Marcos revisa as prioridades na integração de cada semana.

## Prioridades

- **P0 — trava o jogo:** impede terminar (softlock, crash, objetivo impossível, personagem preso sem saída). Corrigir antes da próxima integração.
- **P1 — atrapalha:** dá para terminar, mas o jogador se perde, fica preso por um tempo ou algo importante não funciona como na spec. Corrigir na sprint.
- **P2 — estético ou interno:** visual, texto, som ou teste desatualizado que não afeta quem joga. Corrigir quando houver folga, ou até a Sprint 7.

## Como registrar

Uma linha por bug, com um ID novo (`BUG-NNN`), a prioridade, o eixo dono, o que acontece, a evidência (teste, captura, relato de playtest) e o status (`aberto`, `em andamento`, `corrigido em <PR>`, `não é bug`). Relatos do playtest com pessoas de fora (roteiro em [s3-playtest-roteiro.md](../sprints/s3-playtest-roteiro.md)) entram aqui. Não marque como corrigido sem a evidência da correção.

## Situação em 2026-11-06

- **P0:** nenhum conhecido. O Marcos jogou o fluxo inteiro no build de macOS sem travar (ver [ui-04-progress.md](../sprints/ui-04-progress.md)). O playtest com pessoas de fora (S3-MA-06) ainda não foi feito, e é a fonte mais provável de P0.
- **Evidência:** rodada completa no Unity 6000.5.9f1, na branch `feature/ui-s4-memorias` (development + PR #11 + PR #12): EditMode 123/126, PlayMode 264/281 (15 falhas, 2 ignorados). Todas as falhas já existiam na `development` antes da UI04 (base registrada em [ui-04-progress.md](../sprints/ui-04-progress.md)).

## Consolidação de cenas e testes — 2026-11-12

`Foundation` e `NarrativaTeste` foram removidas do projeto após auditoria de dependências serializadas no Unity Editor, sem referências de assets apontando para elas. Build Settings permanece `Title`, `PlazaTerrainV2Prototype`, `CafeteriaEmBreve`; `SampleScene` e `Title` foram preservadas. Não havia teste ou fixture com referência direta a `NarrativaTeste`.

Foram retirados os oito casos de `FoundationSceneTests`, os três casos de `FoundationRoomTests` e a assertion `FoundationSceneRetainsPrefabSources`. Os três casos de contrato reutilizável de prefab/entrada/diálogo foram mantidos em `ReusablePrefabTests`; `FoundationInputTests` e testes de câmera, física, diálogo e interação independentes da cena também foram mantidos. O caminho de autoria que recriava `NarrativaTeste` foi removido; os utilitários de diálogo e importação de sprites foram preservados.

O Test Runner não foi executado nesta consolidação; os resultados de 2026-11-06 e anteriores permanecem evidência histórica. BUG-014 e BUG-015 foram encerrados como verificações exclusivas da cena aposentada, não como bugs de gameplay corrigidos.

## Mundo (Eduardo)

A maioria destes testes confere números aprovados em specs antigas (quantidade de canteiros, arbustos, árvores, móveis). A cena V2 evoluiu depois. Para cada um, o dono decide se a cena está certa (atualiza a spec e o teste) ou se o teste está certo (corrige a cena). Os dois primeiros podem afetar quem joga e por isso são P1.

| ID | P | O que acontece | Evidência | Status |
| --- | --- | --- | --- | --- |
| BUG-001 | P1 | No XML de 2026-11-13, o corredor do Jardim está bloqueado pelo collider sólido de Caio em (-20; 3,5); uma falha anterior apontava a fotografia na Saída | PlayMode `AuroraTerrainV2IntegrationTests.ApprovedRoutesRemainPavedAndTwoUnitsWide`; collider de Caio confirmado no Editor | rota aprovada passou no XML de 17:48 após corrigir Caio e a jardineira |
| BUG-002 | P1 | O passeio automático pela V2 fica preso perto de (-22,03; 10,03); o collider de `VillagePlanter0 (2)` cruza a rota | PlayMode `AuroraTerrainV2VisualTests.TerrainV2LiveWalksRegionsAndCaptures`: "Live route blocked at 5"; diagnóstico de collider pelo Editor | passeio e largura livre da rota passaram no XML de 17:48 |
| BUG-003 | P2 | Grama sobre o caminho do Jardim em (-22, 0) | PlayMode `AuroraGroundHierarchyTests.GreenCellsStayOutOfPavedFootprints` | corrigido e verificado no XML de 17:48 |
| BUG-004 | P2 | A V2 tem 9 canteiros, e a spec pede 7 conectados | PlayMode `AuroraTerrainV2IntegrationTests.FullMapHasSevenConnectedBedsAndPavedFountain` | teste passou no XML de 17:24 após alinhamento ao estado aprovado |
| BUG-005 | P2 | A V2 tem 116 arbustos fora da lista aprovada (a spec admite 2) | PlayMode `AuroraTerrainV2IntegrationTests.OnlyApprovedShrubsAndProtectedPlayerReferencesRemain` | teste passou no XML de 17:24 após limitar a verificação ao escopo da expansão V2 |
| BUG-006 | P2 | A restauração troca 63 árvores, e a spec conta 60 depois das seis remoções aprovadas | PlayMode `AuroraTerrainV2VisualTests.RestorationChangesFountainAndEveryTree` | teste passou no XML de 17:24 com cobertura das árvores em toda a praça |
| BUG-007 | P2 | O teste de troca incluía nove renderers de outro apresentador, entre eles `Wall3 (1)` | PlayMode `CentralRouteBordersTests.DecorationsRoundTripAndSolidBasesBlockAndRelease`; bindings inspecionados no Editor | passou no XML de 17:24 após limitar ao apresentador correto |
| BUG-008 | P2 | `East3/Wall3 (1)` ocupa a abertura leste–oeste em x=11,5 | PlayMode `CentralRouteBordersTests.FourCentralArmsKeepPavementAndWideSideOpenings`; collider confirmado no Editor | passou no XML de 17:24 após remover mureta e binding indevidos |
| BUG-009 | P2 | Vãos entre prédios abaixo de 0,1 e larguras de collider fora de BLD-03 | PlayMode `PlazaBuildingsTests.NoOverlapAndInsideMap` e `OnlyBaseCollides` | corrigido no Editor; ambos os testes passaram no XML de 17:48 |
| BUG-010 | P2 | Baseline de `VillageDressing` divergente da composição aprovada e base de `FloralBorders/BedTree60` acima de 0,3 | PlayMode `VillageDressingTests` (2 testes); cena e baseline inspecionados no Editor | baseline atualizado por decisão do usuário; ambos os testes passaram no XML de 17:48 |
| BUG-011 | P2 | Faltavam quatro muretas e seus bindings da baseline | PlayMode `VillageFurnitureTests` (2 testes) | quatro muretas e bindings restaurados; os dois testes passaram no XML de 17:24 |
| BUG-012 | P2 | O helper de teste da apresentação acessava `isRootCanvas` ao percorrer objetos sem Canvas; também pressupunha uma única raiz e comparava posições de UI recalculadas pelo Unity | EditMode `PlazaPresentationTests`: três falhas no XML de 2026-11-13; após correção, execução dirigida no Editor 4/4 | corrigido; suíte EditMode completa 125/125 no XML de 17:49 |
| BUG-013 | P2 | O poste aceso mantém um halo escuro do recorte automático | [sprint-04-progress.md](../sprints/sprint-04-progress.md) | aberto, arte da Sprint 6 |

## Gameplay (Fernanda)

| ID | P | O que acontece | Evidência | Status |
| --- | --- | --- | --- | --- |
| BUG-014 | P2 | A câmera da `Foundation` ficava em profundidade -1,44, e o teste esperava -3,26 | PlayMode histórico `FoundationSceneTests.CameraFollowsScenePlayerAndKeepsDepth` | aposentado em 2026-11-12: cena e verificação específica removidas; não é correção de gameplay |
| BUG-015 | P2 | Testes de teclado da `FoundationSceneTests` falhavam de forma intermitente e dependiam do foco do Editor | [ui-01-progress.md](../sprints/ui-01-progress.md), [ui-04-progress.md](../sprints/ui-04-progress.md) | aposentado em 2026-11-12: cena e suíte específica removidas; comportamento reutilizável continua coberto por testes independentes |
| BUG-016 | P2 | No espelhamento da caminhada do Elias, a tira da bolsa troca de lado | [sprint-02-03-progress.md](../sprints/sprint-02-03-progress.md) | aberto, arte da Sprint 6 |

## UI / Áudio / Integração (Marcos)

| ID | P | O que acontece | Evidência | Status |
| --- | --- | --- | --- | --- |
| BUG-017 | P1 | O build de Windows nunca foi aberto, porque a máquina do Marcos é macOS. A entrega final é um build de PC | [ui-04-progress.md](../sprints/ui-04-progress.md) | aberto: pedir a alguém com Windows para abrir o build |
| BUG-018 | P2 | O volume dos sons de pista e interação ainda não foi conferido contra a música da S3 | Revisão da UI02 ([ui-02-progress.md](../sprints/ui-02-progress.md)) | corrigido em 2026-12-01 (`feature/ui-s7-mixagem`): o clique subiu 6 dB, e pista nunca toca com música ([UI11](../specs/ui-11-mixagem.md)); Marcos, 2026-12-01: "ouvi e está bom" |
| BUG-019 | P2 | Pendências menores da revisão da UI02: a revelação do diálogo não tem limite de tempo depois de um travamento, `Hide()` deixa a revelação parcial, `InvestigationSfx.Configure` não reassina eventos com o componente ativo, e o `PlayOneShot` roda com `AudioSource` desabilitado. Nenhuma aparece no jogo hoje | [ui-02-progress.md](../sprints/ui-02-progress.md) | corrigido em 2026-11-30 (`feature/ui-s7-ajustes`); três testes novos, que falham sem a correção e passam com ela. O limite de tempo da revelação (0,1 s por quadro) não tem teste próprio |
| BUG-020 | P2 | O cartão de memória (UI01) pode ficar preso em "recolhendo" se o diálogo for desativado sem `Close()`. O cartão não está ligado em nenhuma cena (ADR-011) | [ui-01-progress.md](../sprints/ui-01-progress.md) | aberto, só se o cartão voltar |
| BUG-021 | P2 | A `RenderTexture` do vídeo tem o tamanho do primeiro vídeo tocado. Só importa se a mesma cena tocar vídeos de resoluções diferentes | Revisão da UI04 ([ui-04-progress.md](../sprints/ui-04-progress.md)) | corrigido em 2026-11-30 (`feature/ui-s7-ajustes`); teste novo falha sem a correção e passa com ela |
| BUG-022 | P1 | O Editor Unity 6000.5.9f1 no Linux não importa os MP4 H.264 provisórios como `VideoClip`; introdução e interlúdios de memória não iniciam nesse ambiente | XML PlayMode de 2026-11-13: dez falhas relacionadas a vídeo; `AssetDatabase.LoadAssetAtPath<VideoClip>` nulo e Console `Can't create LinuxVideoMedia, format 0 not supported`. O WebM/VP8 de diagnóstico importou como `VideoClip` | corrigido na branch `feature/ui-video-webm` (Marcos, 2026-11-16): os vídeos provisórios passaram para WebM/VP8, com os mesmos GUIDs; validar no Editor Linux depois do merge |
| BUG-023 | P2 | O teste de caminhada livre do Elias atravessava um sólido da praça ao seguir para a esquerda, desviando o corpo para cima | Test Runner isolado: passo 12, posição (-3,26; -13,91), velocidade (-3,56; 1,48); após mover o ponto inicial para área livre, usuário informou `EliasWalkTests` 3/3 | corrigido; passou também na suíte PlayMode completa de 17:48 |
| BUG-024 | P1 | Os builds de 26/11 saíram sem a cena `Tower`: a lista `BuildScenes` do `Ui02Setup` não a incluía, e o `BuildMac`/`BuildWindows` usam essa lista, não o Build Settings. O jogo não chegava à Torre nem ao Ending no build | Cenas listadas em `globalgamemanagers` do build de 26/11 | `Tower` incluída na lista em 2026-11-30 (`feature/ui-s7-ajustes`); as listas dos builds novos de macOS e Windows contêm a Torre |
| BUG-025 | P1 | O app de macOS saía com a assinatura inválida, o que pode fazer o sistema recusar um app baixado. O `codesign` não reconhece como principal um executável com acento no nome (`Última Chamada`, do `productName`) | `codesign --verify --deep --strict` nos builds `bb6ea6a` e `81d934a`: "a sealed resource is missing or invalid" | Em 2026-11-30, o `BuildMac` troca o nome interno para `UltimaChamada`, reassina (ad hoc) e falha se a assinatura não conferir. O nome exibido não muda. O zip `81d934a` foi corrigido à mão |
