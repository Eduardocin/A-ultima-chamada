# Evidências — assets narrativos da Praça

Atualizado em 2026-11-01 após a decisão do usuário de seguir os documentos da Sprint 2.

## Resultado aplicado

- `Memory_friendship` exige `fragment`, `note` e `photo`, nessa ordem. A carta descobre Amizade e registra `fragment`; banco e fotografia continuam como as outras duas pistas.
- Os três `ClueData` agora guardam os trechos de memória da narrativa. `Memory_friendship` guarda o texto reconstruído.
- Caio, banco e fotografia receberam o texto dos documentos. A foto descreve dois rapazes e não identifica Caio antes da conversa.
- As cenas `PracaTeste` e `PlazaTerrainV2Prototype` mostram 3 pistas no HUD e ligam a carta ao `ClueManager` da própria cena.
- A V2 mantém o portão norte e a borda sul fechada após a correção solicitada pelo usuário. A posição escolhida foi preservada; ver a auditoria atual em `docs/evidence/plaza-investigation-polish/final-audit.json`.
- Caio usa a folha gerada `Assets/Art/Characters/Caio_Idle.png`: quatro quadros, 2,5 quadros/s, PPU 360 e filtro Point. A animação atua no `SpriteRenderer`; a raiz e o colisor não foram escalados. A mesma apresentação foi ligada ao Caio das duas cenas.

## Inspeção dirigida

Os valores abaixo foram lidos pelo Unity Editor depois de salvar as cenas. Nenhum teste automatizado, percurso pelo mapa ou validação de build foi executado.

- `docs/evidence/plaza-narrative-assets/visual-review.txt`: IDs exigidos, snippets, referências da carta/HUD, quadros idle, posição do Caio/portão e colliders sul.
- `docs/evidence/plaza-narrative-assets/overview.png`: composição da V2.
- `docs/evidence/plaza-narrative-assets/caio.png`: tamanho e apresentação atual de Caio com banco/fotografia no entorno.
- `docs/evidence/plaza-narrative-assets/south-gate.png`: captura histórica anterior à correção; não representa a saída atual.
- `docs/evidence/plaza-narrative-assets/authoring.txt`: registro das alterações feitas via APIs do Editor.

Em 2026-11-01, a inspeção dirigida em Play Mode confirmou os quatro sprites sendo exibidos pelo Caio na V2, com tempo e contador de frames avançando. O idle e seu sprite inicial também foram aplicados ao prefab `Assets/Prefabs/Narrative/CaioNarrative.prefab` pelas APIs do Editor; a V2 herda o componente, sem uma segunda animação na instância. Os registros e capturas reais estão em `docs/evidence/plaza-narrative-assets/caio-runtime/`. A checagem observou apenas a animação, sem percurso pelo jogo nem bateria automatizada.

Na captura final, os frames do jogo 8021, 8023, 8149 e 8271 exibiram `Caio_Idle_0` a `Caio_Idle_3`. `integration.txt` registra a instância ativa e os quatro vínculos; `caio-idle.gif` reúne as capturas para prévia. O Console consultado após a execução não apresentou erro de gameplay ou compilação; o histórico da ferramenta registrou falhas de conexão/comando do Pipeline durante a inicialização. O Editor foi devolvido ao Edit Mode.

## Limites da entrega

Dona Marta permanece na Cafeteria. Osvaldo e Lúcia e seus assets pertencem à integração narrativa #6, que continua separada. A interface de cartão de memória do documento não foi criada nesta mudança; somente os trechos de cada pista e o texto reconstruído foram registrados nos assets.
