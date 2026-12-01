# S06 — Idle da Helena, Animações da Torre e Cena jogável da Torre

Data: 2026-11-15.
Status: decisões de escopo e design alinhadas com o usuário via `/brainstorming` em 2026-11-15.
Revisão visual aprovada em 2026-11-16: [TOW-R01 a TOW-R06](../superpowers/specs/2026-11-16-tower-visual-revision-design.md) e [ADR-013](../decisions/ADR-013-tower-visual-revision.md). Essa revisão substitui os critérios de movimento horizontal e pulsação como animação principal; preserva assets, base 32 × 24 e gameplay existente. Implementação aplicada localmente; pickup/UI e vínculos órfãos corrigidos, com validação e aceite visual registrados separadamente. Ver [preparação do commit](../sprints/sprint-06-commit-preparation.md).
Correção de acesso aprovada em 2026-11-25: [S06-ENTRY](../superpowers/specs/2026-11-25-plaza-tower-passage-design.md) e [ADR-014](../decisions/ADR-014-plaza-tower-passage.md). Esta decisão adiciona uma passagem independente no sul da Praça e desloca o spawn inicial da Praça; não altera a porta Praça ↔ Cafeteria nem a soleira interna da Torre.
Fonte: `docs/product/vision.md` (Sprint 6 — Torre do Sino: terceira e última área conectada do MVP; Memória: A Última Chamada), `docs/evidence/tower-assets-pairs-2026-11-15/` e `docs/evidence/character-idle-generation-2026-11-10/`.

## Fatos verificados

- As 15 pranchas pareadas `Before`/`After` da Torre (`TOW-01` a `TOW-15`) e os 34 pares recortados (`68` PNGs `RGBA` com dimensões idênticas por par) estão salvos em `docs/evidence/tower-assets-pairs-2026-11-15/` e `Assets/Art/Environment/Tower/{Before,After}/`.
- A folha de idle de 4 quadros da Helena (`Helena_Idle.png`, `1254 × 1254` `RGBA` em grade `2 × 2` de `627 × 627`) está disponível em `Assets/Art/Characters/Helena_Idle.png`.
- O projeto utiliza Unity `6000.5.9f1` com URP 2D, Input System, uGUI e Unity Test Framework.
- A cena anterior (`Assets/Scenes/Cafeteria.unity`) usa `Grid` + `Tilemap` de **`32 × 24` tiles** (`x ∈ [-16, 15]`, `y ∈ [-12, 11]`, `768` células, `mapBounds = Rect(-16, -10, 32, 19.5)`) com os contratos runtime de investigação e troca de apresentação (`PlazaCameraFollow`, `PlayerMovement`, `EliasWalkAnimator`, `PlayerInteraction`, `FoundationInputRouter`, `DialogueController`, `InvestigationState`, `ClueManager`, `MemoryPickup`, `ClueInteractable`, `InvestigationNpc`, `MemoryGate`, `PlazaNarrativePresentation`, `CaioIdleAnimator`, `WorldDepthOrder`).

## Decisões históricas de 2026-11-15 (`/brainstorming`)

A regra de animação do item 3 registra a escolha anterior. Para a revisão atual prevalecem TOW-R03, TOW-R04 e TOW-R05 e os critérios atualizados abaixo; não executar novamente a oscilação horizontal como solução da revisão.

1. **Idle da Helena (`Helena.prefab` + cena)**:
   - Fatiar `Assets/Art/Characters/Helena_Idle.png` em 4 quadros (`Helena_Idle_0..3`, `627 × 627`, `PPU = 235`, `FilterMode.Point`, `pivot = (0.5, 0.19)`), seguindo o padrão de `DonaMarta_Idle.png`.
   - Criar o prefab reutilizável `Assets/Prefabs/Characters/Helena.prefab` com `SpriteRenderer`, `CaioIdleAnimator` (`framesPerSecond = 2.4`, `restSeconds = 1.2`), `WorldDepthOrder` e `BoxCollider2D`.
   - Instanciar esse prefab na cena `Assets/Scenes/Tower.unity`.
2. **Escala e tamanho do mapa da Torre**:
   - `Assets/Scenes/Tower.unity` deve possuir **exatamente o mesmo tamanho de mapa da Cafeteria**: **`32 × 24` tiles** (`Grid` + `Tilemap` `TowerGround`, `x ∈ [-16, 15]`, `y ∈ [-12, 11]`, `PPU = 712` para `StoneFloor.png`).
3. **Regra geral de animação (`Before` vs. `After`)**:
   - **Estado `Before`:** totalmente parado e congelado no tempo (apenas o `ClueAura` padrão de pistas não coletadas permanece ativo).
   - **Estado `After` (despertado ao reconstruir a memória da Torre):**
     - **Grande Sino (`GreatBellAltar`)**: camada separada do corpo do sino (`GreatBellBody.png`) sobre a moldura com fundo do arco escurecido (`GreatBellAltarFrame.png`), aplicando **oscilação puramente horizontal** (`localPosition.y == 0`), enquanto a `BellResonanceAura` pulsa suavemente no lugar (sem movimento vertical) e as velas do altar variam apenas o brilho/halo da chama.
     - **Rosa-dos-Ventos Central (`CentralCompassDais`)**: variação suave de brilho/alfa (`TowerAfterGlowEffect`) + partículas leves de luz, sem mover a plataforma.
     - **Flor Encantada (`EnchantedFlowerCloche`) e Lanternas (`TowerLantern`)**: cúpula, base e lanterna **100% imóveis**, variando suavemente apenas o brilho/halo da flor e da chama (`TowerAfterGlowEffect`).
     - **Sem animação (apenas swap estático `Before` → `After`):** Flores/Glicínias (`WisteriaWallGarland`, `CornerFlowerPlanter`, `WindowSillFlowerBox`), Estandartes (`TowerBanner`) e Engrenagem (`BellGearWheel`).
4. **Ciclo narrativo e pistas de `Memory_tower` ("A Última Chamada", `npcId = "helena"`)**:
   - **Pergaminho da Árvore (`Clue_tree_parchment`, `MemoryPickup`)**: sobre a mesa de cartografia (inferior esquerda) — descobre `Memory_tower` e registra a 1ª pista.
   - **Fotografias da Torre (`Clue_tower_photos`, `ClueInteractable`, `collectOnExamine = true`)**: no baú de fotos à esquerda.
   - **Mural de Investigação (`Clue_investigation_board`, `ClueInteractable`, `collectOnExamine = false`)**: na bancada/mural inferior direita.
   - **Porta / Soleira sul (`EntranceThreshold`, `MemoryGate`)**: bloqueia a saída com `TowerDoorLocked` até `Memory_tower` ser reconstruída com Helena.

## Requisitos e critérios de aceite

### S06-ENV — Ambiente modular `32 × 24` tiles (`Grid` + `Tilemap`) e colisões da Torre

- `Assets/Scenes/Tower.unity` possui **`32 × 24` tiles** (`x ∈ [-16, 15]`, `y ∈ [-12, 11]`, `768` células) com `StoneFloor.asset` (`Before`/`After`) e `mapBounds = Rect(-16, -10, 32, 19.5)`.
- Os 34 pares recortados (`TOW-01` a `TOW-15`) compõem o salão da Torre conforme as referências visuais (`Before` inicial): altar do Grande Sino ao norte com estandartes e engrenagem, 4 janelas góticas com floreiras e glicínias, rosa-dos-ventos central, mesas de relíquias e mesa de cartografia à esquerda, escadaria curva e estantes + canto astronômico + mural de investigação à direita, e soleira de entrada ao sul.
- Limites perimetrais e colisores 2D impedem atravessamento indevido e preservam corredores livres para circulação e interação.
- A revisão aprovada aplica TOW-R01/TOW-R02: fechamento lateral com cantos inclinados, piso contido no salão e proporções calibradas pelo personagem, mantendo as 768 células e a câmera de exploração. TOW-R03 acrescenta sombras de contato e iluminação local Before/After.

### S06-NPC — Helena animada em `Helena.prefab` e integração narrativa

- `Assets/Art/Characters/Helena_Idle.png` é importada como `SpriteImportMode.Multiple` com 4 quadros (`Helena_Idle_0..3`), `PPU = 235`, `FilterMode.Point` e pivô `(0.5, 0.19)`.
- `Assets/Prefabs/Characters/Helena.prefab` possui `SpriteRenderer`, `CaioIdleAnimator` (`2.4 FPS`, `restSeconds = 1.2`), `WorldDepthOrder` e `BoxCollider2D`.
- `InvestigationNpc` (`npcId = "helena"`) associa Helena a `Memory_tower` com 4 diálogos (`HelenaNoClues`, `HelenaPartial`, `HelenaReady`, `HelenaRecovered`).

### S06-CLUES — Pistas e memória "A Última Chamada"

- `Memory_tower` exige as 3 pistas (`Clue_tree_parchment`, `Clue_tower_photos`, `Clue_investigation_board`).
- Coletar o Pergaminho da Árvore (`MemoryPickup`) descobre `Memory_tower` e registra `Clue_tree_parchment`.
- Examinar as Fotografias da Torre (`collectOnExamine = true`) e o Mural de Investigação (`collectOnExamine = false`) registra as duas pistas restantes.

### S06-TRANS & S06-ANIM — Congelamento no `Before` e animações no `After`

- No estado inicial `Before`, o ambiente fica estático e os efeitos `After` ficam ocultos; o indicador de pistas, o idle da Helena e o movimento do player preservam o comportamento existente.
- Ao reconstruir `Memory_tower` com Helena, `PlazaNarrativePresentation` alterna sprites e tilemap para `After` e a apresentação de animações ativa as sequências definidas em TOW-R04/TOW-R05:
  - Corpo do sino animado no PixelLab: balanço pendular **para frente e para trás**, com perspectiva variável e eixo superior fixo; moldura, altar e degraus imóveis. Sem translação lateral como substituto do balanço.
  - Ressonância, pontos de luz da Rosa-dos-Ventos, chamas e brilhos junto à flor usam sequências locais; bases, recipientes e plataforma ficam imóveis. Pulsação uniforme de alfa isolada não atende à revisão.
  - Flores/Glicínias, Estandartes e Engrenagem apenas trocam para o sprite `After`, sem animação.
- As sequências precisam preservar a identidade dos assets e repetir sem salto perceptível; validar o sino no tamanho de jogo antes do lote secundário. Detalhes e limites de geração em TOW-R04/TOW-R05.

### S06-EXIT — Soleira de saída controlada por `MemoryGate`

- Revisão aprovada em 2026-12-01: a restrição histórica da soleira foi substituída por S06-RETURN-REV e S06-ENDING-ALTAR. A memória final não bloqueia a volta à Praça.

### S06-ENTRY — Acesso à Torre pela Praça

- Uma segunda passagem fica no sul da Praça, distante da saída norte para a Cafeteria. A borda sul tem abertura somente na largura desse portão; o restante permanece sólido.
- O novo `MemoryGate` depende exclusivamente de `Memory_music`: antes de Música recuperada, inclusive após Amizade, o portão permanece fechado, oferece diálogo de bloqueio e impede a travessia física e a troca de cena. Após recuperar Música na Cafeteria e voltar à Praça, aparece aberto e permite atravessar para `Tower`.
- A saída usa uma instância do prefab `Door`, vinculada ao novo portão, ao `InvestigationState` e ao `SceneFader`, com `arrivalId = from_plaza`. A Torre recebe um `SceneArrival` na entrada sul interna, fora de triggers e colisores. Pistas e memórias atravessam com `SceneTravelSession`; abrir a Torre diretamente preserva seu spawn padrão.
- O `PlazaPlayer` inicia em espaço caminhável entre Caio e a fonte, aproximadamente em `(-10.4, 1.0)`, calibrado no Editor para não sobrepor obstáculos nem acionar passagens. O início direto ou pela tela de título usa esse ponto. O retorno da Cafeteria continua chegando em `from_cafe`, ao norte da Praça.
- A saída norte da Praça continua levando à Cafeteria e a porta da Cafeteria continua trazendo o jogador à Praça, antes e depois de Música. O portão de Amizade conserva seu destino e sua condição. O retorno da Torre à Praça é definido separadamente em S06-RETURN.
- Validar bloqueio, abertura, física, transições, estado transportado, chegadas e novo spawn em EditMode/PlayMode e em percurso real no Unity `6000.5.9f1`; registrar erros de Console, referências ausentes e limitações.

### S06-INTG — Verificação automatizada e captura visual

- A revisão exige testes EditMode de estado `Before`/`After`, seleção e reinicialização das sequências, e imobilidade dos suportes, com integração de colisões/interação na cena em Play Mode. O teste antigo que exigia oscilação horizontal deve ser substituído por testes do novo contrato, sem usar testes de estado como prova de qualidade visual.
- Registrar novas capturas equivalentes `Before`/`After`, percurso real e pelo menos três ciclos do sino no Unity `6000.5.9f1`, conforme TOW-R06. Zero scripts/referências ausentes introduzidos e 768 células no Tilemap `32 × 24`.
- `docs/evidence/tower-scene-2026-11-15/validation.json` é evidência histórica da montagem anterior; não comprova esta revisão.

### S06-RETURN — Volta à Praça pela entrada da Torre (decisão de 2026-11-30)

- A revisão S06-RETURN-REV substitui a interação: caminhar pela abertura sul retorna à Praça em qualquer momento, antes ou depois de recuperar `Memory_tower`, sem disputar o comando de investigação.
- Ao voltar, o jogador aparece junto ao portão sul da Praça, em posição caminhável fora do gatilho de entrada; pistas e memórias mantêm seu estado. O caminho Praça → Torre continua condicionado a `Memory_music`.

### S06-ART — Transparência dos objetos da Torre

- Remover somente o fundo branco acidental dos PNGs `InvestigationBoardDesk`, `WideBookcaseWithLadder`, `TowerBanner`, `TallArchedBookcase`, `BrassTelescope`, `CartographyTable` e `CornerFlowerPlanter`, em `Before` e `After`, preservando arte original, dimensões, alinhamento e `.meta`. Os objetos espelhados usam o mesmo asset quando aplicável.

### S06-HUD — Resumo legível

- O painel de pistas da Torre deve exibir o texto completo em todos os estados da memória, sem reticências nem corte, preservando ancoragem e leitura.

### Plano de implementação desta correção

1. Adicionar interação de retorno e marcador de chegada nas cenas via Unity Editor; validar viagem e estado em Play Mode (`S06-RETURN`).
2. Identificar fundo branco conectado aos espaços transparentes, ajustar alfa somente desses pixels e revisar versões antes/depois (`S06-ART`).
3. Ajustar altura do resumo conforme texto gerado e conferir estado com pistas e memórias (`S06-HUD`).

### S06-CLUE-REACH — Acesso frontal a ClueFramedPhotos (2026-12-01)

- Pela frente sul de InvestigationBoardDesk, com o jogador junto à borda física e voltado para a pista, a interação Examinar fica disponível e registra ClueFramedPhotos. A aproximação por trás continua possível.
- O ponto de interação da Torre é um filho do Player e acompanha a direção de movimento; não altera o alcance global nem os demais cenários.

### S06-COLL-CASE — Base física de StarryScrollCase

- O collider sólido acompanha a base de madeira do suporte, inclusive na borda inferior, sem bloquear o livro aberto no chão. O jogador não atravessa a base e consegue circular ao redor do suporte sem prender.

Plano: corrigir as referências e o BoxCollider2D na cena pelo Editor; verificar alvos frontal/traseiro e contatos físicos em Play Mode, sem modificar sprites ou outros colliders.

### S06-RETURN-REV — Passagem sul e apresentação da entrada (decisão de 2026-12-01)

- Atravessar o centro da soleira sul aciona automaticamente a volta à Praça; a chegada dentro da Torre fica mais afastada da passagem e voltada para a exploração. Não há prompt “Examinar portão” nesse local.
- Revisão visual solicitada em 2026-12-01: a abertura recebe um arco de pedra integrado ao muro, com duas lanternas laterais e degraus rasos voltados para o sul, seguindo a referência fornecida. O centro do arco é transparente para preservar o piso jogável. Há duas artes pareadas: Before em pedra fria e lanternas apagadas; After com acentos dourados e lanternas acesas. Não há sino, texto ou seta na passagem. As bordas laterais permanecem sólidas e a travessia central livre. O arco fica à frente dos segmentos do muro; três degraus rasos adicionais, recortados da soleira correspondente em cada estado, prolongam a escada em direção ao sul sem novos colliders. O piso visível pela abertura da máscara exterior termina logo após o último degrau, sem um retângulo solto ao sul; o Tilemap 32 × 24 e as colisões da passagem permanecem intactos.
- A transição usa `SceneTravelSession` e o marcador `from_tower`; o retorno conserva pistas e memórias e não dispara imediatamente ao entrar da Praça.

### S06-ENDING-ALTAR — Destino final separado da saída

- O altar do Grande Sino oferece “Examinar sino” antes e depois de recuperar `Memory_tower`, com falas próprias para cada estado. Após a memória final, a primeira interação abre a inspeção; ao fechá-la, o prompt passa a “Concluir a história” e a interação seguinte leva à cena Ending, preservando o estado de investigação. Antes da memória, não há opção de concluir.
- A interação fica à frente do altar, acessível sem atravessar seu collider; a volta à Praça continua disponível depois da memória final.

### Plano da revisão de entrada

1. Reaproveitar a saída automática existente no sul como destino Praça e desvincular o gate antigo; remover a interação sobreposta e a apresentação de bloqueio da entrada (`S06-RETURN-REV`).
2. Importar o novo par de sprites do arco, vincular a troca Before/After e alinhar seus pilares às extremidades da abertura, preservando os PNGs originais e o piso contínuo (`S06-RETURN-REV`).
3. Usar a interação no altar para examinar o sino nos dois estados e oferecer a conclusão somente após a inspeção da memória final; conferir o ponto de alcance e as referências (`S06-ENDING-ALTAR`).
4. Testar os dois fluxos em Play Mode, o Before/After visual, os colliders e o Console; registrar evidências.
