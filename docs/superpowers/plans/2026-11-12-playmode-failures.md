# Plano — corrigir as falhas PlayMode da V2

## Escopo e evidência

Corrigir os 27 casos que falharam no relatório do Unity Test Runner fornecido pelo usuário (274 total; 247 aprovados). O relatório foi executado após as alterações locais atuais, conforme confirmação do usuário. A cena `PlazaTerrainV2Prototype.unity` e configurações do projeto têm modificações não commitadas; preservar esse estado e editar cenas exclusivamente pelo Unity Editor/ferramenta suportada.

## Tarefas

1. **Vídeos e apresentação (10 falhas):** diagnosticar por que `AssetDatabase.LoadAssetAtPath<VideoClip>` devolve nulo para `VID_intro.mp4`, embora arquivo e meta existam; registrar as falhas de vídeo como limitação do Editor Linux e manter os MP4, referências e testes aprovados sem alteração. Validar nos demais ambientes quando possível.
2. **Rotas, circulação e apresentação do terreno (9 falhas):** restaurar os critérios aprovados de rotas LD01 livres 2×2, caminhos sem grama, amostra navegável e pares Before/After completos; cobrir CluePhoto, rota 5, célula do Jardim, Wall3, aberturas laterais, prédio, sólidos e caminhada do Elias segundo specs vigentes.
3. **Vegetação e mobília (6 falhas):** reconciliar testes com a revisão aprovada JAR-02/03, com a contagem posterior de árvores e com MOB-01; limitar o teste de arbustos ao escopo da spec; validar posições e bindings pelo Editor.
6. **Testes opt-in de cartão (2 falhas):** alinhar os casos explicitamente opt-in com ADR-011. A cena aprovada não contém `MemoryCardView`; o teste de captura/layout deve criar sua fixture de forma isolada ou permanecer excluído da execução padrão sem falhar.
7. **Atualizar evidências:** atualizar `docs/qa/bugs.md` apenas para casos realmente corrigidos ou reclassificados por spec; registrar comandos e relatório final. Rodar primeiro casos direcionados após cada correção e então a suíte PlayMode completa. Rodar EditMode se mudanças compartilhadas justificarem.

## Diagnóstico executado

- `unity command list_tests --mode playmode`: 274 casos disponíveis; a execução padrão exclui dois testes `[Explicit]`.
- `unity command run_tests` (modo `all`, execução real no Editor): 247/272 aprovados, 25 falharam. O XML do usuário inclui também os dois opt-in de cartão e totaliza 27 falhas.
- Relatório completo preservado em `Temp/pipeline_test_status.json` (gerado pelo Runner; não versionar).
- Expectativas claramente superadas por aprovações posteriores: nove áreas verdes após JAR-02/03; 63 objetos fonte/árvore após os pares FULL-05 atuais; escopo do teste de arbustos limitado à expansão V2; testes de captura do cartão sem pressupor componente em `PracaTeste` (ADR-011).
- O teste da rota sinalizou `CluePhoto`, cujo collider é trigger; a consulta deve excluir triggers ao validar bloqueios físicos, mantendo a exigência de caminho 2×2 livre de sólidos.
- O teste de collider de prédio usa bounds de todos os renderers, incluindo módulos de telhado; BLD-03 mede a largura do prédio pela fachada.
- `GardenTree-23_12` aparece em `(-20.31, 11)` tanto na cena versionada em `HEAD` quanto no estado atual, enquanto o JSON de baseline antigo diz `(-21, 11)`. O estado salvo da cena passa no teste Before; atualizar o manifesto obsoleto por captura no Editor.
- Falhas ainda sem diagnóstico de raiz pelo Editor: bloqueios em rota/caminhada, abertura central, sólidos com altura 0.65, falta de binding em `Wall3 (1)` e discrepância de 0.01 no espaçamento entre prédios. Não alterar esses itens por suposição.
- A execução PlayMode via Pipeline caiu ao voltar do domínio de testes (`STATUS_PIPELINE_LOAD_PENDING`). O usuário focou o Editor, restabelecendo a conexão; uma invocação de diagnóstico C# encerrou/reiniciou novamente o servidor. Esperar a reconexão antes de seguir com cenas, importação e validação.

## Continuação da execução — 2026-11-12

- O usuário reiniciou o servidor pelo menu Pipeline. `unity status` voltou a indicar `ready`, e a recompilação via Pipeline retornou `completed`.
- As seis alterações de testes já existentes passaram por recompilação no Editor: sem erros de compilação. Uma tentativa filtrada de teste retornou `0/0`, então não é evidência de execução e a suíte deve ser acionada sem esse filtro.
- A interface de inventário do Pipeline confirmou `VID_intro.mp4` com `VideoClipImporter`, mas o comando de busca o reportou como `DefaultAsset`. A leitura de `LoadAssetAtPath<VideoClip>` ainda precisa ser confirmada com o Editor estável.
- `unity run_script` coincidiu com o encerramento do processo do Editor (`mono_crash.mem.*`), sem informação de causa na saída do comando. Abrir o mesmo projeto com Unity CLI iniciou o Editor, mas ele encerrou antes de o Pipeline ficar disponível. Não atribuir a causa ao teste ou ao script sem dados do crash.
- Ajustei `MemoryCardCaptures` para destruir a fixture transitória no teardown e restaurar o `targetTexture` da câmera, evitando deixar objetos/estado de captura entre execuções.
- Bloqueado neste momento: o Editor aparece aberto no inventário, mas o CLI não consegue autenticar no Pipeline em `7800`; não consigo aplicar/restaurar objetos de cena nem rodar suítes por esse canal. Os critérios de cena e as alterações C# continuam pendentes de validação no Editor.
- Diagnóstico posterior do vídeo no Editor: ambos os `.mp4` estão registrados como `VideoClipImporter`, mas `AssetDatabase.GetMainAssetTypeAtPath` retorna `DefaultAsset` e `LoadAssetAtPath<VideoClip>` retorna nulo. O Console registra `Can't create LinuxVideoMedia, format 0 not supported` e `Error while reading movie` ao importar `VID_intro.mp4`.
- A documentação oficial do Unity 6 indica que a importação de vídeo no Editor Linux só aceita VP8. Converti o placeholder apenas em `/tmp` para WebM/VP8 via GStreamer e o importei temporariamente em `Assets/Video/VID_intro_probe.webm`; o AssetDatabase reconheceu um `VideoClip` de 4 segundos. Por decisão do usuário (2026-11-12), manter os assets oficiais e testes como MP4 e reportar as falhas de vídeo como limitação do Editor Linux; não migrar para WebM nem alterar esses testes. O probe e seu `.meta` foram removidos depois do diagnóstico.
- O serviço responde em TCP `127.0.0.1:7800`, mas a rota HTTP sem autenticação retorna 401 (`Missing or invalid authentication token`). O CLI beta.17 ainda informa `reachable: false`; o descritor autenticado `Library/Pipeline/.unity-pipeline-port` não está presente. Após o Stop/Start o CLI respondeu por alguns minutos, mas perdeu a autenticação novamente.

## Decisões recebidas do usuário

- O estado inicial salvo deve ser `Before`, conforme spec aprovada. Preservar as demais alterações locais que continuem válidas.
- Restaurar `CourtWall84` em `(12, -6.5)` e `CommerceCourtWall3/4/5` em `(12, 3.1)`, `(14.1, 3.1)` e `(16.2, 3.1)`; validar rotas antes de concluir.
- O plano foi aprovado para execução.
- Manter MP4 e testes de vídeo sem alterações; documentar o motivo das falhas como incompatibilidade de importação H.264 no Editor Linux.

## Continuação da execução — 2026-11-13

- Novos XMLs do usuário: EditMode 122/125, três falhas em `PlazaPresentationTests`; PlayMode 249/274, 23 falhas e dois casos ignorados. Os dois opt-in de cartão deixaram de falhar.
- A exceção EditMode vinha de um teste que usava `is Canvas` com um componente ausente, ignorando a semântica de nulo de `UnityEngine.Object`. Corrigi o filtro; a execução seguinte expôs duas expectativas antigas: a cena hoje tem dez objetos raiz e o layout de UI recalcula posições de `RectTransform` após Undo. Os quatro casos dirigidos de `PlazaPresentationTests` passaram no Editor: 4/4.
- O teste visual de árvores só aplicava a comparação manual Before/After em `Environment`, mas `GardenTree-23_12` também existe em `Grid`; o helper agora percorre os renderers da praça inteira. Pendente de execução PlayMode.
- A cena aberta estava salva e em `Before`. Fiz cópia em `/tmp/PlazaTerrainV2Prototype-before-playmode-repair-20261113.unity`, depois restaurei pelo Editor `CourtWall84` e `CommerceCourtWall3/4/5` nas quatro posições aprovadas, com quatro bindings de mobiliário. O Editor salvou a cena. O Pipeline ficou sem conclusão na recarga do domínio de PlayMode; não considerar os testes aprovados.
- `CentralRouteBordersTests` pressupunha que todos os 118 renderers do grupo fossem controlados por `VillageDecorPresentation`; nove são controlados por `PlazaNarrativePresentation`. O teste de troca pelo primeiro apresentador agora verifica apenas os seus 109 bindings. Pendente de execução PlayMode.
- Reverti uma tentativa anterior de medir o collider pela fachada isolada: BLD-03 especifica a largura do prédio menos 0,2. O vão de 0,09 era entre `Commerce4` e `Commerce5`; `Commerce5` foi movido de x=26,9564953 para x=26,98 pelo Editor e o baseline foi atualizado, resultando em vão calculado de aproximadamente 0,1135.
- Diagnóstico pelo Editor identificou `Grass_02` na célula (-22,0), collider sólido de Caio no corredor aprovado, jardineira em (-21,67;10,37) bloqueando a caminhada, `East3/Wall3 (1)` ocupando a abertura leste e collider de `FloralBorders/BedTree60` com altura 0,65. Pelo Editor, substituí o tile do caminho por `Stone_00` e recalculei as bordas de grama vizinhas; deixei o collider de Caio como trigger sem alterar sua posição; movi a jardineira para x=-23,5; removi a mureta indevida e seu binding narrativo; reduzi o collider da árvore à base de 0,3. Cena salva em `Before`, com cópia anterior em `/tmp/PlazaTerrainV2Prototype-before-remaining-repair-20261113.unity`.
- Reexecutei um caso PlayMode isolado pelo Pipeline após a reabertura do Editor. O servidor respondeu `running`, mas a thread principal voltou a não responder após a recarga do domínio; `test_status` permaneceu em `running` e `cancel_tests` também expirou. Falta execução PlayMode pelo Test Runner do Editor. A falha de orientação do Elias continua sem diagnóstico suficiente para alterar código ou teste.
- O asset temporário `Assets/Video/VID_intro_probe.webm` e seu `.meta` não estão mais no disco nem em `git status`.

## Nova execução — 2026-11-13, 17:24 (Recife)

- O XML `TestResults_20261113_172410.xml` registra 255/274 PlayMode aprovados, 17 falhas e dois ignorados. Dez falhas continuam ligadas à importação dos MP4 no Linux, mantidos por decisão do usuário. A restauração das quatro muretas, o teste visual das árvores, a abertura central e a caminhada longa passaram.
- As sete falhas restantes fora de vídeo foram investigadas no Editor. Cinco células verdes ainda tocavam o corredor do Jardim; foram trocadas por pedra, com máscaras de borda recalculadas. A inspeção posterior encontrou zero invasões, com nove canteiros ainda conectados.
- `VillagePlanter0 (2)` ainda cruzava a caixa livre do `Circuito do jardim` em x=-25; foi deslocada para x=-27,5. Após `Physics2D.SyncTransforms`, a inspeção de todas as rotas aprovadas encontrou zero colliders estáticos bloqueadores.
- O vão negativo entre `Cafeteria` e `NorthEast2` era -0,03. `NorthEast2` e `NorthEast3` foram deslocados juntos +0,14 em x; todos os vãos medidos agora são pelo menos 0,1099. Cinco colliders de base dos prédios foram ajustados pelo Editor à largura visual completa menos 0,2, conforme BLD-03; inspeção de todos os onze prédios não encontrou desvio maior que 0,001.
- O baseline de `VillageDressing` estava defasado por mudanças posteriores: árvores com material `TreeBreezeRollout0` da spec ARV-01, objetos removidos e outros acrescentados. O usuário aprovou atualizar o baseline para a composição atual. Após reiniciar o Pipeline, capturei pelo Editor 262 entradas existentes, retirei 28 caminhos ausentes e atualizei posições, rotações, escalas e materiais da cena salva. O total de colliders fora de `VillageDressing` é 182, contra 171 no snapshot antigo. Uma inspeção independente pelo Editor encontrou zero divergências nas entradas protegidas e confirmou 230 colliders totais, 48 deles em `VillageDressing`.
- O caso da orientação do Elias permanece reproduzido. Acrescentei contexto (direção, passo, posição, velocidade e ticks de física) à mensagem da asserção, sem mudar o critério. A próxima execução poderá mostrar a origem do deslocamento Up.
- A tentativa de executar 125 testes EditMode pelo Pipeline expirou em 185 s e deixou a thread principal indisponível. Esta tentativa não é evidência de aprovação; o usuário foi solicitado a reabrir o Editor para capturar o baseline. A execução EditMode dirigida anterior permanece 4/4.

## Diagnóstico da caminhada — 2026-11-13

- A execução isolada no Test Runner mostrou `Direction=Left, step=12`, posição `(-3.26, -13.91)` e velocidade `(-3.56, 1.48)`. O jogador sofreu um desvio físico durante o trecho que o teste supunha livre, iniciado em `(0, -14)`; não era uma escolha incorreta de eixo no animador.
- Para ELIAS-06, o teste de caminhada livre agora parte de `(0, -100)`, fora dos sólidos da praça. Mantém a mesma cena, o mesmo player, as asserções de direção, quadros, velocidade e idle; o teste separado de colisão continua criando uma parede própria nesse espaço.
- O usuário executou `EliasWalkTests` no Test Runner após essa mudança e informou **3/3 aprovados**. Não foi exportado XML dessa execução. A suíte PlayMode completa e a EditMode completa continuam pendentes para validar as demais alterações.

## Verificação PlayMode completa — 2026-11-13, 17:48 (Recife)

- O usuário exportou `TestResults_20261113_174841.xml` (resumo por caso versionado em `docs/evidence/development-consolidation/test-results-20261113.json`): **262/274 aprovados, 10 falhas, 2 ignorados** em 113,57 s.
- As sete falhas fora de vídeo do XML de 17:24 passaram: pavimentação do Jardim, largura livre da rota, quatro direções do Elias, vão entre prédios, largura dos colliders dos prédios e os dois casos de baseline de `VillageDressing`.
- As dez falhas restantes são os casos de MP4/H.264 já diagnosticados no Editor Linux. Por decisão expressa do usuário, os arquivos MP4 e esses testes permanecem como estão; a limitação segue registrada em BUG-022.
- O usuário exportou `TestResults_20261113_174937.xml` (resumo por caso versionado no mesmo JSON): **125/125 EditMode aprovados, zero falhas ou ignorados** em 2,72 s. As três falhas do XML de 16:23 deixaram de ocorrer.

## Gates e limitações

- Nenhuma expectativa será relaxada para mascarar regressão. Specs aprovadas posteriores prevalecem sobre testes antigos, com atualização explícita de spec/teste quando necessário.
- Cenas, prefabs e assets serializados serão alterados somente via Unity Editor ou ferramenta suportada.
- O Editor foi reaberto pelo usuário e respondeu a `eval_file` para diagnóstico e salvamento. O Pipeline travou em execuções anteriores; a validação final veio dos XMLs exportados pelo Test Runner do Editor.
- Preservar alterações locais não relacionadas e editar cenas/prefabs/assets serializados somente pelo Unity Editor/ferramenta suportada.
- Não fazer commit, push ou merge neste trabalho sem autorização específica.
