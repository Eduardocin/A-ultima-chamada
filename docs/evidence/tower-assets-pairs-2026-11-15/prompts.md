# Geração de assets pareados da Torre (Before/After)

Data: 2026-11-15. Branch: `codex/torre`.
Escopo: 15 pranchas pareadas completas (`TOW-01` a `TOW-15`, totalizando 34 pares = 68 sprites individuais) inspiradas nas referências visuais (`reference-before.jpg` e `reference-after.jpg`), com fundo transparente `RGBA` e recorte alinhado em `Assets/Art/Environment/Tower/{Before,After}/`.

## Resumo do lote completo (`TOW-01` a `TOW-15`)

| ID | Família / Item | Arquivo | Grade (Cols×Linhas) | Dimensões (px) | Pares recortados |
| --- | --- | --- | --- | --- | --- |
| `TOW-01` | Piso de pedra | `TOW-01-StoneFloor-BeforeAfter-Candidate01.png` | 2x1 | 1774×887 | `StoneFloor` |
| `TOW-02` | Módulos de parede, pilar e parapeito (ortográfico) | `TOW-02-WallModules-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `StoneWallPanel`, `TimberPillar`, `ParapetWallSegment` |
| `TOW-03` | Janela gótica arqueada | `TOW-03-GothicWindow-BeforeAfter-Candidate01.png` | 2x1 | 1774×887 | `GothicWindow` |
| `TOW-04` | Grande Sino e altar com degraus | `TOW-04-GreatBellAltar-BeforeAfter-Candidate01.png` | 2x1 | 1774×887 | `GreatBellAltar` |
| `TOW-05` | Estandarte, engrenagem e aura do sino | `TOW-05-BellBannersAndAura-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `TowerBanner`, `BellGearWheel`, `BellResonanceAura` |
| `TOW-06` | Mandala / Rosa-dos-Ventos central | `TOW-06-CentralCompassDais-BeforeAfter-Candidate01.png` | 2x1 | 1774×887 | `CentralCompassDais` |
| `TOW-07` | Escadaria curva e soleira sul | `TOW-07-StaircaseAndEntrance-BeforeAfter-Candidate01.png` | 2x2 | 1536×1024 | `SpiralStaircase`, `EntranceThreshold` |
| `TOW-08` | Estantes antigas da Torre | `TOW-08-TowerBookcases-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `TallArchedBookcase`, `WideBookcaseWithLadder`, `LowCornerBookcase` |
| `TOW-09` | Mesa de cartografia, banquinho e ampulheta | `TOW-09-CartographyTableSet-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `CartographyTable`, `RoundWoodenStool`, `HourglassAndQuillClue` |
| `TOW-10` | Bancada e mural de investigação | `TOW-10-InvestigationBoardDesk-BeforeAfter-Candidate01.png` | 2x1 | 1774×887 | `InvestigationBoardDesk` |
| `TOW-11` | Canto astronômico (luneta, esfera armilar, tapete) | `TOW-11-AstronomyCornerSet-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `BrassTelescope`, `ArmillarySphere`, `AstrologyRoundRug` |
| `TOW-12` | Mesas de relíquias esquerdas e cúpula com flor | `TOW-12-LeftRelicTables-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `GlassDomeFlowerTable`, `PhotoMemoryChestTable`, `EnchantedFlowerCloche` |
| `TOW-13` | Pistas e pergaminhos isolados da Torre | `TOW-13-TowerClueItems-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `TreeOfLifeParchment`, `FramedTowerPhotos`, `StarryScrollCase` |
| `TOW-14` | Lanterna, pilhas de tomos e notas espalhadas | `TOW-14-LanternsBooksAndPapers-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `TowerLantern`, `TomeStack`, `ScatteredNotes` |
| `TOW-15` | Glicínias, vasos de canto e floreiras | `TOW-15-FoliageAndWallDressing-BeforeAfter-Candidate01.png` | 3x2 | 1536×1024 | `WisteriaWallGarland`, `CornerFlowerPlanter`, `WindowSillFlowerBox` |

## Personagem da Torre

- Folha de idle de 4 quadros disponível em `Assets/Art/Characters/Helena_Idle.png` (mesma base de `DonaMarta_Idle.png`).

## Conferência técnica

- Total de pranchas `RGBA` salvas em `docs/evidence/tower-assets-pairs-2026-11-15/`: 15 (todas em modo `RGBA`, `alpha` mínimo `0`).
- Total de pares `Before`/`After` recortados em `Assets/Art/Environment/Tower/Before/` e `Assets/Art/Environment/Tower/After/`: 34 pares (68 arquivos PNG) com dimensões idênticas por par.
- Bounding boxes por célula, contagem de pixels transparentes e hashes SHA-256 registrados em `image-checks.json` e `sliced-pairs.json`.
- Em `TOW-02` e `TOW-07`, `StoneWallPanel` e os módulos de parede foram regenerados em vista ortográfica frontal plana, e `TOW-07` combina `SpiralStaircase` alinhada (arco de 90°) com `EntranceThreshold` ortográfica.
