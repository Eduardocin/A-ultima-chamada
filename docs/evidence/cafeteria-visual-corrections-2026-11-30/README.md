# Cafeteria — correções visuais (2026-11-30)

Spec aprovada: `docs/superpowers/specs/2026-11-30-cafeteria-visual-corrections.md`.

| ID | Alteração e evidência | Validação pendente |
| --- | --- | --- |
| CAF-VIS-01 | `TopLeftFern.feetAnchor` apontava para `LeftBookcase`; agora aponta para a planta. Capturas `fern-behind.png`, `fern-front.png`, `top-fern-behind.png` e `top-fern-front.png` mostram a alternância de profundidade nas duas plantas em Play Mode. | Percurso manual com movimento real para confirmar circulação. |
| CAF-VIS-02 | `tintOnInspect=false` só em `AntiqueGlobe` e `StorageChest`. O teste `DecorativeExaminationKeepsOriginalColorAndClueCount` passou nas duas interações de cada objeto; contagem de pistas preservada. | Aceite visual da usuária no Editor. |
| CAF-VIS-03 | Os oito PNGs `Before/After` de `AntiqueGlobe`, `StackedBoxes`, `SideCabinet` e `SideDesk` tiveram apenas alfa alterado. Capturas `clean-before-left.png`, `clean-before-right.png`, `clean-after-left.png` e `clean-after-right.png` registram o Play Mode após reimportação. | Aceite visual da usuária na resolução de jogo. |
| CAF-VIS-04 | Marta em escala local `0.75` na Cafeteria; `marta-elias-075.png` mostra altura percebida próxima de Elias e pés alinhados. | Conferir animação e diálogo no percurso manual. |

## Auditoria da limpeza dos PNGs

A usuária autorizou limpeza pontual por script em 2026-11-30. Em cada imagem RGBA, foram tornados transparentes apenas pixels com alfa positivo, canais RGB ≥ 175, diferença entre canal máximo e mínimo ≤ 38, e distância de até quatro pixels (vizinhança de oito direções) da transparência original. O algoritmo foi aplicado uma vez aos originais; cópias anteriores à alteração ficaram em `Temp/caf-original-backup/` para inspeção local. A tentativa anterior por geração de imagem, que mudou resolução e desenho, foi descartada.

| Variante | Globo | Malas | Armário | Escrivaninha |
| --- | ---: | ---: | ---: | ---: |
| Before — pixels de alfa removidos | 1829 | 768 | 582 | 1512 |
| After — pixels de alfa removidos | 1624 | 800 | 784 | 1481 |

Total: 9380 pixels. Comparação automatizada entre backup e resultado confirmou mesmas dimensões, RGB idêntico em todos os pixels e somente redução de alfa. Os oito arquivos `.meta` não foram modificados. O AssetDatabase reimportou os oito sprites no Unity 6000.5.9f1, com dimensões e PPU originais: globo 323×462/230; malas 446×429/215; armário 268×322/215; escrivaninha 438×404/165.

## Execução no Unity

- A suíte Play Mode `UltimaChamada.Tests.CafeteriaAmbientSceneTests` terminou com **6/6 aprovados**, incluindo reexame sem amarelo, investigação existente e troca Before/After. A consulta anterior retornava `running` durante a recarga do Editor; o resultado final foi obtido após a reinicialização.
- Play Mode: capturas das plantas com Elias em ambos os lados e dos móveis em Before/After. O estado After foi simulado somente durante Play Mode com a memória Música recuperada; a cena salva permaneceu inalterada.
- Após reimportação e Play Mode: sem falha de compilação; Console atual do Editor com 0 erros e 0 avisos (`console_status`). `git diff --check` passou.
- O percurso manual, a conversa com Marta e o aceite visual da usuária ainda precisam ser registrados. Não houve push ou merge.

## Complemento — banquinho direito e câmera do baú

- `CAF-VIS-05`: `UpholsteredStool.png` Before/After: 596 e 487 pixels de alfa removidos. Dimensões 245×254, PPU 240.
- `CAF-VIS-06`: `VintageCamera.png` Before/After: 738 e 841 pixels de alfa removidos. Dimensões 294×347, PPU 430.
- O mesmo critério pontual descrito acima foi aplicado uma vez. Comparação automatizada com cópias em `Temp/caf-original-backup-extra/` confirmou dimensões e RGB idênticos, somente redução de alfa. Nenhum `.meta` mudou.
- Reimportação dos quatro PNGs confirmada pelo AssetDatabase. `extra-clean-before.png` mostra o banquinho na cena; `extra-camera-before.png` mostra a câmera junto ao baú. As variantes After foram comparadas diretamente sobre fundo escuro na prévia de diagnóstico, ainda sem captura de jogo deste complemento.
- O Editor já estava em Play Mode quando a validação começou. O agente moveu Elias temporariamente para as capturas; nenhuma posição foi salva na cena. O Console atual registra um aviso `Editor is already in play mode` da automação, sem falha de compilação ou erro atual.
- A suíte 6/6 anterior à limpeza adicional não foi repetida; as mudanças deste complemento alteram somente transparência dos sprites. Falta aceite visual da usuária para esses dois objetos em Before/After.

## Complemento — globo e mesinha à esquerda

- `CAF-VIS-07`: `LeftSideCabinet (1)` foi incluída no mapeamento de sprites Before/After de `PlazaNarrativePresentation`; a troca de memória agora usa a variante After da mesinha.
- `CAF-VIS-08`: `AntiqueGlobe` usa a âncora de profundidade da mesinha e prioridade de desempate 1, mantendo a ordem do globo acima do tampo em Play Mode. A ordem observada foi 489 para o globo e 488 para a mesinha.
- O novo teste `GlobeCabinetChangesAfterAndGlobeRendersAboveTable` falhou antes da correção e passou depois; a suíte Play Mode completa terminou com **7/7 aprovados**.
- Capturas `globe-table-before.png` e `globe-table-after.png` mostram a composição em Play Mode. O After foi simulado apenas durante o Play Mode; depois o Editor saiu desse estado. Falta o aceite visual no percurso manual da usuária. Não houve commit, push ou merge.

## Aceite visual

Em 2026-11-30, a usuária confirmou o aceite visual no Play Mode para as correções da cafeteria. As ressalvas de aceite visual pendente nos registros anteriores ficam encerradas por essa confirmação. A suíte automatizada mais recente permaneceu em 7/7 aprovados; não há registro adicional de percurso manual de diálogo ou de novos testes após o aceite.
