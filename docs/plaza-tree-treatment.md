# Praça — tratamento das árvores

Requisito: PLAZA-ART-06. Escopo autorizado pelo usuário: «Vamos tratar as árvores», após apresentação da necessidade de reconstrução das copas cortadas. Trabalho local, sem commit/push.

## Tratamento e proveniência

Ferramenta: **image_gen integrada**, duas edições com `transparent_background=true`. A edição Before usou `docs/evidence/plaza-art/CherryTreeBefore-review.png` como alvo visual. A edição After usou seu painel original e a Before tratada como referência adicional de tronco, canteiro e escala. Os [prompts completos](plaza-tree-prompts.json) estão preservados.

As imagens completam contornos cortados e excluem fragmentos vizinhos. Há reconstrução por IA; não são recortes literais nem preservam todos os pixels do original. As pranchas e os antigos painéis de rejeição permanecem intactos. O catálogo mantém os retângulos de origem como proveniência e registra separadamente `treatmentMode=ai_edit`, dimensões de saída e SHA256 dos novos PNGs.

| Estado | Arquivo salvo no projeto | Dimensões | PPU / pivô |
| --- | --- | --- | --- |
| Before | `Assets/Art/Environment/Plaza/Vegetation/CherryTreeBeforeRestored.png` | 1219×1290 | 360 / (0,53; 0,115) |
| After | `Assets/Art/Environment/Plaza/Vegetation/CherryTreeAfterRestored.png` | 1219×1290 | 360 / (0,53; 0,115) |

SHA256 e configurações completas: [catálogo](plaza-art-slices.json). Importação pelo Editor: Sprite Single, Point, sem compressão, mipmaps desativados, maxTextureSize 2048 e FullRect. Nenhum arquivo `.meta` foi escrito manualmente.

## Revisão visual

Os dois painéis `CherryTree*-treated-review.png` foram conferidos sobre branco, preto e piso. As copas e os canteiros aparecem completos, com margem transparente, sem peças vizinhas e sem franjas perceptíveis na escala da cena. Before mantém folhas secas em tons discretos; After tem flores rosas. Tronco e base permanecem reconhecíveis nos dois estados, com pequenas diferenças próprias da reconstrução.

Amostragem técnica de alpha a cada dois pixels encontrou transparência real e contornos de alpha ≥32 afastados das quatro bordas: Before aproximadamente x130–1140/y62–1238 e After x128–1142/y58–1236. Isso complementa a inspeção, não certifica cada pixel. A margem efetiva ficou menor que os 8% sugeridos no prompt em cima/baixo, mas é suficiente para não cortar a arte e atende ao critério de margem transparente da spec.

## Integração e validação executadas

- Unity 6000.5.9f1, Pipeline 0.8.0-exp.1 na porta 7801.
- `IntegrateTreatedTrees()` adicionou um SpriteRenderer em cada grupo existente, na posição local (-2,4; 0,1; 0), escala 1 e sortingOrder 9. A segunda execução manteve oito sprites de objetos ao todo, sem duplicatas.
- `ExtractCandidates()` agora verifica SHA256 e apenas revisa os derivados `ai_edit`; não os substitui pelos recortes rejeitados. Os originais continuam verificados por SHA256 antes da operação.
- `CheckTreePair()` falhou primeiro com par ausente e passou após integração: bases/escala alinhadas, sem colisores de gameplay. A falha inicial do auxiliar ao usar `??` com um componente ausente foi diagnosticada como Unity fake-null e corrigida com a verificação booleana própria do Unity.
- Após salvar e reabrir: `ValidatePrototype()` passou com oito sprites de objetos, piso Tilemap, importadores corretos e nenhum script ausente; `CheckTreePair()` e `CheckPresentation()` passaram.
- Play Mode, após reabrir a cena salva: frames **10387 → 11797**, `playing=true` nas duas observações, **zero erros e zero avisos** no Console. A Game View foi capturada e inspecionada.
- Conferência final: **41 arquivos preexistentes** com hashes inalterados, incluindo fontes, `.meta` existentes, scripts de movimento, SampleScene, pacotes e configurações; os nove hashes dos sprites aceitos e os `.meta` foram conferidos. O GUID da cena foi preservado.
- `runInBackground=false` restaurado; captura temporária removida de Assets pelo AssetDatabase. Cena salva, sem alterações pendentes, aberta em Edit Mode.

Comandos executados pelo Pipeline: `run_script` com ConfigureImports, ExtractCandidates, IntegrateTreatedTrees, ValidatePrototype, CheckTreePair e CheckPresentation; `open_scene`, `editor_play`, `capture_game_view --source screen`, `console_status`, `eval` de frameCount e `editor_stop`. Resumo estruturado: [trees-verification.json](evidence/plaza-art/trees-verification.json).

Revisão independente confirmou arte, parâmetros de importação, hashes e segurança básica da reexecução; nenhum problema material encontrado. Limitação menor do teste: compara limites retangulares dos sprites, não o contorno alpha. A revisão visual dos painéis e da Game View verificou o ponto de apoio real.

![Árvores tratadas na cena Unity](evidence/plaza-art/trees-play.png)

## Limites

Esta entrega resolve o par de arte e sua apresentação estática. Não implementa animação de folhas, transformação por memória, colisões ou navegação. A escala ainda precisa ser comparada ao personagem artístico definitivo. Os demais limites do protótipo continuam registrados nas evidências da primeira etapa.
