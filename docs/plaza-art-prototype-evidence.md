# Praça — evidências do protótipo visual

Data: 2026-10-22. Unity 6000.5.9f1, URP 2D, Pipeline 0.8.0-exp.1, porta 7801. Base Git `f027472`; entrega no diretório de trabalho, sem commit. Plano e execução nativa autorizados pelo usuário nesta data.

## Resultado por requisito

| Requisito | Evidência executada | Resultado |
| --- | --- | --- |
| PLAZA-ART-01 | SHA256 dos 7 originais contra manifesto e linha de base; inspeção de `.meta`; GUIDs antes/depois da reimportação | Preservados; nenhuma referência regenerada na reimportação |
| PLAZA-ART-02 | Nove candidatos recortados no Editor; painéis branco/preto/piso; mosaico 3×3 | Aceitos piso e pares banco/poste/fonte; árvores rejeitadas por copa cortada e fragmentos vizinhos |
| PLAZA-ART-03 | Importadores lidos no Editor; revisão dos pares e silhuetas neutras | Sprite Single, Point, sem compressão/mipmaps; PPU/pivôs no catálogo; silhuetas de exatamente 1 unidade; bases visualmente alinhadas |
| PLAZA-ART-04 | Cena criada e salva por EditorSceneManager; reabertura; validador; dois testes finais em Play Mode | Seis sprites de objetos, Tilemap com piso, câmera própria, nenhuma referência ausente detectada; enquadramento conferido na Game View |
| PLAZA-ART-05 | Capturas, contadores de frames, Console e conferência final dos arquivos protegidos | Evidências abaixo; 0 erros/0 avisos nas execuções finais |

Catálogo: [retângulos, hashes e parâmetros](plaza-art-slices.json). Evidência resumida em formato estruturado: [verification.json](evidence/plaza-art/verification.json).

## Execução e verificações

Os métodos de `AgentScripts/PlazaArtSetup.cs` foram compilados e executados em memória por `unity command run_script --caller plugin --skill unity-cli --file AgentScripts/PlazaArtSetup.cs --entry PlazaArtSetup.<método> --format json`: ExtractCandidates, ConfigureImports, CreatePrototype, RefinePresentation e ValidatePrototype.

Extração: cópia dos retângulos RGBA via Texture2D no Editor, sem alterações de RGB/alpha e sem mudar o importador dos originais. Os recortes das fontes foram estreitados para remover fragmentos vizinhos; a substituição do candidato já extraído exigiu conferência do hash anterior e preservou o `.meta`. A permissão pontual de substituição foi retirada do catálogo final. Reexecutar com conteúdo divergente volta a falhar.

Piso: 76×76 pixels, 76 PPU = 1 unidade por tile; cena com duas áreas de 10×8 tiles. Objetos mantêm escala local 1; PPU: bancos 125/127,3, postes 100/100, fontes 100/95,8. Tamanhos foram comparados às silhuetas de 1 unidade. A indicação «1 m» é referência de autoria, não definição da escala final de gameplay.

Validator retornou: `PASS: 6 object sprites, floor Tilemap, camera, importers, no missing scripts. Visual review still required.` Os painéis e a Game View foram efetivamente inspecionados em seguida.

O teste `PlazaArtChecks.CheckPresentation` falhou primeiro porque a referência era um retângulo. Após a correção pelo Editor, passou: duas silhuetas de uma unidade, sem colisores e sprites dentro do viewport. A captura inicial da Game View também revelou corte nas laterais: a câmera exclusiva do protótipo foi ajustada para Orthographic Size 8,5. A captura final confirma o enquadramento completo na proporção atual da janela. Isso não testa todas as proporções possíveis.

| Execução final | Frames observados em Play Mode | Console |
| --- | --- | --- |
| Após correções e abertura da cena salva | 8481 → 9936 | 0 erros; 0 avisos |
| Após nova saída, reabertura e validação | 13954 → 15341 | 0 erros; 0 avisos |

Comandos usados para essas provas: `editor_play`, `eval` de `Time.frameCount`/`EditorApplication.isPlaying`, `capture_game_view --source screen`, `console_status` e `editor_stop`, todos via Pipeline. Nenhuma conclusão depende apenas de screenshot ou do booleano playing.

O valor inicial `runInBackground=false` foi restaurado. A conferência final de hashes confirmou SampleScene, Player, manifesto/lock de pacotes e ProjectSettings iguais à linha de base desta execução, incluindo as modificações locais preexistentes do usuário. A lista de build não foi alterada por esta tarefa. O stage foi preservado.

## Capturas

![Comparação final no Unity](evidence/plaza-art/play-final.png)

- [Segunda execução após reabertura](evidence/plaza-art/play-reopen.png).
- [Mosaico 3×3 do piso](evidence/plaza-art/floor-mosaic.png).
- Painéis `*-review.png` mostram branco, preto e piso, nessa ordem, para candidatos aceitos. Os painéis das árvores registram sua rejeição na primeira passagem.
- `editor-preview.png` e `play-01.png` são registros anteriores às correções de silhueta/enquadramento, mantidos como histórico; não representam a entrega final.

## Revisão e decisões de execução

Revisão independente por subagente inspecionou os painéis, arte, referências serializadas, importadores, GUIDs e auxiliar. Apontou a referência retangular, corrigida e verificada com falha anterior/sucesso posterior. Nenhum outro defeito material foi encontrado.

Decisões operacionais: trabalhar no checkout development já selecionado e aberto pelo usuário, sem criar outro worktree; manter o registro operacional temporário em Logs/PlazaArt, ignorado pelo Git; validar as ferramentas de autoria pelo Editor e inspeção visual em vez de criar testes que repetissem recortes. A câmera 8,5 introduz mais margem em janelas largas, mas resolve o corte observado. Não houve mudança de escopo de gameplay.

Melhoria menor adiada da revisão: `ValidatePrototype` pode validar explicitamente `Tile.sprite != null`; o Tile atual e a referência ao sprite foram conferidos válidos na revisão independente e na renderização. Isso não é uma referência quebrada presente na cena.

## Limitações e próximos passos

- Na primeira entrega, as árvores foram rejeitadas. O tratamento posterior foi autorizado e concluído como PLAZA-ART-06; ver [tratamento das árvores](plaza-tree-treatment.md), com reconstrução por IA identificada e novas evidências.
- Fonte Before já contém água desenhada; After é estática. Animação, fonte inativa e transformação por memória não foram implementadas.
- Piso é o mesmo nos dois lados e sua repetição é visível; a cena serve para avaliar uma amostra, não representa o mapa final.
- Não há player controlável, colisões jogáveis, Caio, memória ou portão nesta cena. Não foi executado o roteiro de gameplay da sprint 1; seus scripts não foram modificados.
- A escala ainda precisa de comparação com o personagem artístico definitivo.
- Assets e `.meta` estão preparados localmente. Versionamento e integração pela equipe continuam pendentes.

O auxiliar temporário de reconexão, seus `.meta`, as cópias temporárias de capturas em Assets e pastas vazias criadas nesta tarefa foram removidos pelo AssetDatabase. A cena final permanece aberta em Edit Mode.

Conferência após retomada: ValidatePrototype e CheckPresentation passaram novamente; a consulta ao Editor confirmou PlazaArtPrototype ativa, `playing=false`, `dirty=false` e `runInBackground=false`. Os 18 arquivos protegidos e os sete hashes dos derivados foram reconferidos sem diferenças. A tentativa anterior dessa consulta adicional foi impedida por limite de uso da revisão automática; a repetição autorizada executou com sucesso, sem bloqueio restante.

## Extensão posterior — árvores tratadas

PLAZA-ART-06 concluído após autorização específica: o protótipo agora contém nove sprites aceitos (piso e quatro pares). A cena foi salva/reaberta e validada no Unity, com frames 10387→11797 e zero erros/avisos. Captura atual, prompts, proveniência e limitações em [plaza-tree-treatment.md](plaza-tree-treatment.md). Os números e capturas anteriores deste documento permanecem como evidência histórica da etapa inicial.
