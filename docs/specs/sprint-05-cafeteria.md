# S05 — Cena jogável da Cafeteria

Data: 2026-11-11.
Status: decisões de escopo e design alinhadas com o usuário via `/grill-me` em 2026-11-11.
Fonte: `docs/product/vision.md` (Sprint 5 — Cafeteria: segunda área conectada à progressão; Memória: Música), `docs/evidence/cafeteria-assets-pairs-2026-11-10/` e `docs/evidence/character-idle-generation-2026-11-10/`.

## Fatos verificados

- As 25 pranchas pareadas `Before`/`After` da Cafeteria (`CAF-01` a `CAF-25`) estão geradas em `docs/evidence/cafeteria-assets-pairs-2026-11-10/` em formato PNG `RGBA` com transparência real.
- A folha de idle de 4 quadros da Dona Marta (`DonaMartaIdle-Candidate01.png`) está gerada em `docs/evidence/character-idle-generation-2026-11-10/`.
- Os contratos de gameplay existentes (`PlayerMovement`, `EliasWalkAnimator`, `PlayerInteraction`, `FoundationInputRouter`, `DialogueController`, `DialogueView`, `InteractionPromptView`, `InvestigationState`, `ClueManager`, `MemoryPickup`, `ClueInteractable`, `InvestigationNpc`, `MemoryGate`, `InvestigationHudView`, `NotificationView`, `ObjectiveView`, `PlazaNarrativePresentation`, `CaioIdleAnimator`, `WorldDepthOrder`) já atendem ao ciclo completo na Praça V2.

## Decisões aprovadas pelo usuário (`/grill-me`)

1. **Escopo da entrega**: cena jogável completa (`Assets/Scenes/Cafeteria.unity`) contendo o ambiente modular `Before`/`After`, Elias, Dona Marta com o novo idle de 4 quadros, as 3 pistas e a memória "Música" (`Memory_music`), transformação visual para `After`, notas musicais na vitrola e desbloqueio da porta de saída.
2. **Pistas da memória "Música" (`Memory_music`)**:
   - **Partitura dobrada (`Clue_sheet_music`)**: fragmento inicial coletável (`MemoryPickup`) na mesinha/escrivaninha lateral, que descobre a memória `Memory_music` e registra a primeira pista.
   - **Fotografia da Cafeteria (`Clue_cafe_photo`)**: pista coletável (`ClueInteractable`, `collectOnExamine = true`) sobre a mesa redonda inferior direita.
   - **Vitrola / Disco de vinil (`Clue_gramophone`)**: pista examinável (`ClueInteractable`, `collectOnExamine = false`) no conjunto da vitrola sobre o tapete à direita.
3. **Estrutura da cena e saída**: cena dedicada `Assets/Scenes/Cafeteria.unity`, jogável diretamente para teste e preparada para transição; recuperar "Música" transforma a Cafeteria em `After`, ativa as notas musicais na vitrola e destranca a porta (`CAF-04`) via `MemoryGate`.
4. **Posicionamento na cena**:
   - **Elias**: nasce perto da porta de entrada (canto superior esquerdo / corredor de entrada).
   - **Dona Marta**: posicionada ao lado direito da extremidade curva do balcão, com acesso livre.
   - **Pistas**: Partitura na escrivaninha/mesinha lateral, Fotografia na mesa redonda inferior direita e Vitrola sobre o tapete à direita.
5. **Diálogos e textos**: usar textos mínimos provisórios de uma linha em português nos `DialogueData` da Dona Marta (4 estágios: `MartaNoClues`, `MartaPartial`, `MartaReady`, `MartaRecovered`), das 3 pistas (`SheetMusicExamine`, `CafePhotoExamine`, `GramophoneExamine`) e da porta trancada (`CafeDoorLocked`), deixando a redação narrativa final para revisão posterior.
6. **Transformação `Before`/`After`**: trocar todos os pares `Before`/`After` da Cafeteria via `PlazaNarrativePresentation` (ou `StateSpriteSwap`), exibir as notas musicais animadas sobre a vitrola no estado `After` e manter os componentes de SFX/música existentes compatíveis sem criar novos arquivos de áudio.

## Requisitos e critérios de aceite

### S05-ENV — Ambiente modular `32 × 24` tiles (`Grid` + `Tilemap`) e colisões da Cafeteria

- O mapa da Cafeteria possui **`32 × 24` tiles** (`x ∈ [-16, 15]`, `y ∈ [-12, 11]`, equivalente a 1/4 da área de `64 × 48` da Praça V2), estruturado sobre `Grid` + `Tilemap` (`CafeteriaGround`) com assets `Tile` pareados (`Assets/Tiles/Cafeteria/Before/WoodFloor.asset` e `Assets/Tiles/Cafeteria/After/WoodFloor.asset`).
- As peças recortadas de `CAF-01` a `CAF-25` compõem o interior da Cafeteria em `Assets/Scenes/Cafeteria.unity` seguindo a disposição das imagens de referência (`Before` como estado inicial de partida): piso de madeira em `Tilemap` `32 × 24`, paredes com pilares e cantos, janelas arqueadas, porta, balcão modular com vitrine, cafeteira, cúpula de doces, sino e renda, estantes de louças e livros, quatro mesas redondas com cadeiras e detalhes de mesa, três banquetas, tapete com vitrola, poltrona, luminárias, plantas/flores, quadros, baú, móveis laterais e props de canto.
- Limites perimetrais e colisores 2D nos móveis impedem atravessamento indevido e preservam circulação livre entre entrada, balcão, mesas, vitrola e escrivaninha lateral.
- Ordenação de profundidade (`WorldDepthOrder` / `sortingOrder`) coerente para personagem e mobiliário.

### S05-NPC — Dona Marta com idle de 4 quadros e 4 estágios

- Os 4 quadros de `DonaMartaIdle-Candidate01.png` são importados em `Assets/Art/Characters/DonaMarta_Idle.png` com pivô nos pés e animados por `CaioIdleAnimator`.
- `InvestigationNpc` (`npcId = "marta"`) associa Dona Marta à memória `Memory_music` com os 4 diálogos provisórios (`MartaNoClues`, `MartaPartial`, `MartaReady`, `MartaRecovered`).

### S05-CLUES — Fragmento e pistas da memória "Música"

- `Memory_music` exige as 3 pistas (`Clue_sheet_music`, `Clue_cafe_photo`, `Clue_gramophone`).
- Coletar a Partitura (`MemoryPickup`) descobre `Memory_music` e registra `Clue_sheet_music`.
- Examinar a Fotografia (`ClueInteractable`, coletável) e a Vitrola (`ClueInteractable`, permanece no cenário) registra `Clue_cafe_photo` e `Clue_gramophone`.
- HUD de investigação, notificações e linha de objetivo funcionam em todos os estágios.

### S05-TRANS — Transformação `Before`/`After` e notas na vitrola

- Iniciar Play Mode apresenta a Cafeteria em `Before`.
- Ao reconstruir `Memory_music` com a Dona Marta (com as 3 pistas descobertas), todos os sprites pareados da Cafeteria trocam para `After` e as notas musicais (`CAF-22` coluna 3) aparecem/flutuam sobre a vitrola.

### S05-EXIT — Porta de saída controlada por `MemoryGate`

- A porta (`CAF-04`) bloqueia a passagem e exibe `CafeDoorLocked` enquanto `Memory_music` não for recuperada.
- Após recuperar `Memory_music`, `MemoryGate` desativa o colisor de bloqueio e libera a saída.

### S05-INTG — Integração e verificação no Unity

- Cena `Assets/Scenes/Cafeteria.unity` sem scripts ausentes (`missing scripts`), sem referências obrigatórias nulas nos componentes narrativos e sem erros no Console durante o ciclo completo em Play Mode.

## Animações ambientais — 2026-11-17

Revisão aprovada: [CAF-A01 a CAF-A07](../superpowers/specs/2026-11-17-cafeteria-after-animation-design.md). Novos movimentos somente após recuperar Música: notas individuais, vapor da máquina e da única xícara avulsa, rotação visual do disco e folhagem discreta. Layout, pistas, idles existentes, áudio e colisões permanecem preservados. O usuário aprovou a intensidade V2 do primeiro lote e dispensou reviews por subagentes; o aceite visual final da integração é separado. [Evidências e limitações](../evidence/cafeteria-after-animation-2026-11-17/README.md).
