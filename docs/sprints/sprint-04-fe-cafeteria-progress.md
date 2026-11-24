# Sprint 4 FE — Cafeteria: progresso de implementação

Spec aprovada: [S4-FE-01..04](../specs/sprint-04-fe-cafeteria-interactions.md). Decisão: [ADR-012](../decisions/ADR-012-cafeteria-interacoes-passagens.md).

## Implementado

- **S4-FE-01:** globo e baú receberam texto de exame repetível, sem registrar pistas. A vitrola e a fotografia já eram examináveis.
- **S4-FE-02:** a Praça e a Cafeteria têm saídas para a outra cena e pontos de chegada distintos dos gatilhos. A saída transporta, apenas em memória, os IDs de pistas, fragmentos descobertos e memórias reconstruídas. O menu Jogar limpa a sessão.
- **S4-FE-03:** a vitrola usa outro diálogo após a fotografia ser encontrada; reexame não duplica a pista.
- **S4-FE-04:** as duas saídas usam instâncias do prefab `Door`. Após revisão aprovada pelo usuário, o trigger de retorno fica na base da `EntranceDoor` visível da Cafeteria, que deixa de exigir a memória Música.

O script repetível de autoria é `AgentScripts/S4FeCafeteriaSetup.cs` (`S4FeCafeteriaSetup.Apply`). Execute-o **depois** de `Ui04Setup.ConfigureV2` ou `Ui04Setup.ConfigureCafeteria`, pois UI04 recria suas saídas e seu fader.

## Evidências e limites

- Unity 6000.5.9f1: `CafeteriaConditionalExamineTests` falhou antes da mudança (2 falhas esperadas) e passou depois (2/2).
- Unity 6000.5.9f1: `CafeteriaExamineTests` falhou antes da mudança (2 falhas esperadas) e passou depois (2/2).
- `S4FeCafeteriaSetup.Apply` executou com sucesso e salvou o prefab, os três assets de diálogo e as duas cenas pelo Editor.
- A segunda execução de `S4FeCafeteriaSetup.Apply` não mudou os hashes SHA-256 das duas cenas, do prefab ou dos três diálogos. Não houve duplicação de instâncias.
- `SceneTravelSessionTests`: 3/3 em EditMode, incluindo cópia de IDs e reinício pelo menu. `SceneArrivalTests`: 2/2 em PlayMode. `S4FeSceneAuthoringTests`: 4/4 em EditMode, incluindo referências e ausência de scripts faltantes nas duas cenas.
- Antes da revisão visual, `S4FeCafeteriaFlowTests`: 3/3 em PlayMode. O teste de fluxo fez Praça → Cafeteria → Praça → Cafeteria, conferiu os dois spawns, progresso, sprites coletados e ausência de retorno imediato. Ele não detectava que o gatilho da Cafeteria estava longe da porta visível. A revisão acrescenta verificação de posição e de ausência de travessia perto da estante; os resultados novos serão registrados após execução.
- Suíte completa EditMode: **132/132**. Suíte completa PlayMode, executada no Editor em batch mode: **262/282**, com 20 falhas em testes de vídeo, `WaitForEndOfFrame` incompatível com batch mode e entrada/rota do terreno. Não foi estabelecida uma linha de base dessas falhas nesta entrega; elas permanecem pendentes de triagem fora do fluxo S4-FE.
- A travessia manual por teclado e a inspeção visual/Console em Editor com janela continuam pendentes. O fluxo automatizado usa os objetos reais das cenas; os dois gatilhos foram exercitados também por colisão física em testes separados. O Editor com janela foi reaberto após os testes em batch mode, mas o servidor de comandos não permaneceu acessível para uma inspeção final do Console.
- `git diff --check` aponta apenas espaços finais emitidos pela serialização YAML do Unity nas cenas (`m_Name: ` e `value: `); nenhum YAML foi editado manualmente.
- O estado transferido é somente da sessão em memória; persistência em disco e integração definitiva com S4-IA-02 permanecem fora deste escopo.

## Correção do retorno na porta visível — 2026-11-16

- O usuário observou em Play Mode que o retorno à Praça ocorria perto da estante, longe da porta. A causa foi o `PlazaReturnDoor` em `(-11.4, 1.55)` enquanto a `EntranceDoor` visível estava em `(-11.45, 5.25)`.
- Após decisão explícita do usuário, o trigger do `Door` foi colocado como filho da `EntranceDoor`, com deslocamento local `(0, -0.6)` e área `1.5 × 0.6`. O `MemoryGate` e o bloqueador físico da porta visível foram removidos. O spawn interno permanece em `(-11.4, 3.25)`, fora do trigger.
- A cena foi salva pelo Unity 6000.5.9f1 em uma cópia isolada do projeto e transferida para o workspace após conferência do hash da cena original. Nenhum YAML foi escrito manualmente.
- `unity test ... --mode EditMode --filter UltimaChamada.Tests.S4FeSceneAuthoringTests`: **4/4**, incluindo alinhamento com o visual e ausência de scripts ausentes.
- `unity test ... --mode PlayMode --filter UltimaChamada.Tests.S4FeCafeteriaFlowTests`: **3/3**, incluindo ausência de transição na posição antiga, colisão física na porta e ida/volta com spawns e progresso preservados.
- Os testes foram executados em batch mode na cópia isolada. A inspeção visual por teclado na janela do Editor aberto e a checagem do Console dessa janela ainda não foram executadas, pois o servidor de comandos do Editor original não estava acessível.
