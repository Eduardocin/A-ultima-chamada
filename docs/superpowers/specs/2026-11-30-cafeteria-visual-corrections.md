# Cafeteria — correções visuais de planta, destaque, sprites e Dona Marta

Data: 2026-11-30.
Status: **aprovada pela usuária em 2026-11-30; implementação aplicada, aceite manual pendente**.
Cena: `Assets/Scenes/Cafeteria.unity`. Origem: observações e capturas fornecidas pela usuária em 2026-11-30.

## Fatos verificados

- `S05-ENV` exige ordenação de profundidade coerente entre personagem e mobiliário; `S05-NPC` exige a animação idle de Dona Marta. `S4-FE-01` exige que o globo e o baú continuem examináveis e reexamináveis sem registrar pistas.
- `LowerLeftFern` e `TopLeftFern` usam `WorldDepthOrder`; a samambaia inferior usa a própria origem como âncora. O `FernPot.png` tem pivô vertical `0.08` e `PPU 215`. A captura mostra Elias visualmente sobre a samambaia inferior quando deveria estar atrás.
- `AntiqueGlobe` e `StorageChest` têm `InspectableObject` com `inspectedColor` amarelo. O componente alterna a cor do `SpriteRenderer` a cada exame; esse efeito não é exigido para os dois objetos na spec de interação.
- As artes `Before` e `After` de `AntiqueGlobe`, `StackedBoxes`, `SideCabinet` e `SideDesk` já têm alfa transparente e pontos claros opacos. As capturas apontam resíduos claros nos objetos laterais; é preciso confirmar visualmente os pixels a remover em cada variante sem apagar detalhes legítimos.
- `DonaMarta_Idle.png` usa quadros de `627 × 627` em `PPU 235`; o idle de Elias usa quadro recortado de `144 × 250` em `PPU 256` e sua instância na Cafeteria tem escala `1.35`. A captura mostra Dona Marta maior que Elias.
- Há alterações locais em arquivos de configuração e evidências que não pertencem a estas correções; devem ser preservadas.

## Abordagens consideradas

- **Proposta:** ajustar âncoras/colisores e escala somente na cena da Cafeteria; parametrizar o destaque de `InspectableObject` com valor padrão preservado e desligá-lo apenas no globo e no baú; corrigir os sprites pareados mantendo sua identidade e composição. Essa opção limita regressões em outras áreas.
- Alterar globalmente a regra de ordenação e eliminar o destaque de todo `InspectableObject`: reduziria ajustes por objeto, mas afetaria interações e profundidade já usadas em outras cenas.
- Substituir os móveis por novas ilustrações: pode eliminar resíduos, mas mudaria o estilo e o enquadramento dos objetos existentes.

## Comportamento proposto para aprovação

### CAF-VIS-01 — Samambaias e sobreposição

Quando Elias fica atrás do vaso/folhagem, a samambaia aparece à frente dele; ao passar à frente, Elias aparece à frente da planta. Ajustar a âncora de profundidade e, somente se necessário, o colisor da base da samambaia inferior e da superior, preservando circulação e sem mudar a regra global de `WorldDepthOrder`.

### CAF-VIS-02 — Exames sem amarelo

Examinar e reexaminar `AntiqueGlobe` e `StorageChest` mantém suas cores originais nos estados `Before` e `After`. Ambos continuam abrindo suas falas e não adicionam pistas. Restringir a mudança a esses dois objetos, preservando o feedback de outros inspecionáveis.

### CAF-VIS-03 — Recortes dos móveis laterais

Remover os resíduos claros de fundo dos sprites efetivamente usados pelos conjuntos laterais: globo, malas empilhadas, armário lateral e escrivaninha (`AntiqueGlobe`, `StackedBoxes`, `SideCabinet`, `SideDesk`), nas variantes `Before` e `After`. Preservar pixels de arte intencionais, silhuetas, dimensões, pivôs, PPU e GUIDs; não redesenhar nem substituir os objetos. Inspecionar no Unity contra o piso escuro para distinguir branco residual de transparência exibida sobre fundo branco.

### CAF-VIS-04 — Proporção de Dona Marta

Reduzir a apresentação visual de Dona Marta para ficar próxima da altura percebida de Elias lado a lado, mantendo a animação dos quatro quadros, os pés alinhados ao chão, a interação acessível e a ordenação de profundidade. Ajustar a importação do sprite ou a escala da instância conforme o efeito verificado no Editor, preservando o enquadramento nas demais cenas que reutilizem o asset.

## Validação proposta

- Registrar comparativos da mesma posição `Before` e `After` para as duas samambaias, globo, baú, móveis laterais e Marta ao lado de Elias.
- Em Play Mode, andar atrás e à frente das plantas, circular pelos móveis e examinar o globo e o baú duas vezes; conferir que a contagem de pistas não muda e não há brilho amarelo.
- Executar os testes EditMode/PlayMode pertinentes à Cafeteria, conferir referências e Console sem novos erros. A usuária executará os testes no Editor e compartilhará os resultados.
- Não fazer push nem merge como parte desta correção sem instrução posterior.

## Decisão de implementação registrada em 2026-11-30

Em `CAF-VIS-04`, a escala inicial de 0,55 deixou Marta pequena demais no Play Mode. Ajustada para 0,75 na instância da Cafeteria, com altura visual próxima de Elias. Não altera a importação do sprite ou outras cenas. Em `CAF-VIS-03`, a tentativa de geração foi descartada. Após autorização expressa da usuária para limpeza por script, apenas o alfa dos halos claros junto à transparência foi alterado nos oito PNGs; dimensões, RGB, PPU, pivôs e GUIDs foram preservados. Ver a auditoria em `docs/evidence/cafeteria-visual-corrections-2026-11-30/README.md`.

## Complemento solicitado em 2026-11-30

A usuária pediu a mesma limpeza visual em dois objetos adicionais identificados na cena: `UpholsteredStool` (banquinho à direita) e `ShelfCamera`, que usa o sprite `VintageCamera` perto do baú. O método de limpeza pontual por script já foi autorizado na sessão.

### CAF-VIS-05 — Banquinho direito

Remover halos claros de fundo em `UpholsteredStool.png` nas variantes Before/After, mantendo estofado, madeira, silhueta, dimensões, RGB, PPU, pivô e GUID. Conferir o sprite na Cafeteria sobre piso escuro.

### CAF-VIS-06 — Câmera perto do baú

Remover halos claros de fundo em `VintageCamera.png` nas variantes Before/After, mantendo detalhes metálicos, fole, silhueta, dimensões, RGB, PPU, pivô e GUID. Conferir a instância `ShelfCamera` perto do baú.

## Complemento — mesinha do globo (2026-11-30)

### CAF-VIS-07 — Troca visual da mesinha

`LeftSideCabinet (1)` usa o sprite Before, mas estava ausente dos bindings de `PlazaNarrativePresentation`. Ao recuperar Música, esta instância deve usar `After/SideCabinet.png`; em Before e após recarregar a cena, deve usar `Before/SideCabinet.png`. As outras mesinhas e a progressão permanecem como estão.

### CAF-VIS-08 — Globo sobre a mesinha

`AntiqueGlobe` permanece em sua posição sobre `LeftSideCabinet (1)` e é desenhado à frente do tampo no Play Mode. A ordenação dinâmica deve acompanhar a base da mesinha com desempate local, preservando oclusão relativa ao jogador, colisores e interação. Ajustar a posição apenas se a comparação visual mostrar desalinhamento.
