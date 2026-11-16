# S4-FE — Interações e passagens da Cafeteria

Status: **aprovada pelo usuário em 2026-11-16**. Fonte das tasks: descrições de S4-FE-01 a S4-FE-04 fornecidas pelo usuário nesta conversa. Esta entrega amplia o escopo histórico de `sprint-04-plaza-vertical-slice.md`, que deixava o interior da Cafeteria para a sprint seguinte. As decisões constam da [ADR-012](../decisions/ADR-012-cafeteria-interacoes-passagens.md).

## Fatos verificados

- A cena `Cafeteria` tem `ClueGramophone` e `ClueCafePhoto` com `ClueInteractable` e texto de exame. `ClueSheetMusic` é um `MemoryPickup` com texto de coleta. `AntiqueGlobe` e `StorageChest` são cenário sem interação.
- `ClueInteractable` reutiliza o mesmo `examineDialogue` ao reexaminar. `InvestigationState.HasClue` consulta pistas por ID.
- O `GateExit` da Praça carrega `Cafeteria` pelo `SceneFader`. A Cafeteria não tem `SceneExit` de retorno. A posição inicial do player é fixa na cena.
- `EntranceDoor` da Cafeteria é um `MemoryGate` ligado à memória Música e ao texto `CafeDoorLocked`. Não existe prefab `Door` no checkout.
- Cada cena instancia seu próprio `InvestigationState`; não há transporte do progresso entre cenas. A S4-IA-02 é registrada como dependência da persistência entre Praça e Cafeteria em `ui-05-memorias-cafeteria.md`.

## Abordagens consideradas

- **Escolhida:** ampliar os componentes de interação existentes, transportar o progresso apenas durante a sessão e criar um prefab de passagem com configurações explícitas por cena. Isso preserva o fluxo da Praça e permite verificar a ida e volta agora.
- Esperar a S4-IA-02 para o progresso entre cenas: menos sobreposição com o eixo de sistemas, mas a volta à Praça reiniciaria Amizade nesta entrega.
- Converter a `EntranceDoor` da Música em saída de retorno: escolha aprovada após o teste visual do primeiro posicionamento. O bloqueio narrativo da Música deixa de existir nessa porta.

## Comportamento aprovado

### S4-FE-01 — Objetos examináveis

- Preservar a vitrola e a fotografia como pistas existentes, com os textos e IDs atuais. Preservar a partitura como fragmento coletável.
- Tornar o globo (`AntiqueGlobe`) e o baú (`StorageChest`) examináveis e reexamináveis. Eles não registram pistas nem alteram a contagem da investigação.
- Textos propostos, com locutor `Você`: globo — “Um globo antigo. Algumas rotas marcadas já não aparecem nos mapas de Aurora.”; baú — “O baú guarda lembranças da cafeteria, cobertas por uma fina camada de poeira.”
- Aceite: em Play Mode, cada objeto abre uma fala ao interagir; reexaminar funciona; a contagem de pistas não muda pelo globo ou baú. A vitrola, a fotografia e a partitura mantêm suas funções atuais.

### S4-FE-02 — Transição nos dois sentidos e spawn

- Preservar a saída aberta Praça → Cafeteria. A passagem Cafeteria → Praça deve ser acionada somente na base da `EntranceDoor` visível, no canto superior esquerdo da Cafeteria. A posição próxima à estante não deve iniciar a travessia. A porta deixa de exigir a memória Música para permitir o retorno.
- Ao entrar na Cafeteria pela Praça, posicionar o jogador no ponto de chegada interno, sem sobreposição com um trigger. Ao voltar da Cafeteria, posicioná-lo ao sul do portão norte da Praça, fora do `GateExit`, para não iniciar outra transição imediatamente. Abrir cada cena diretamente continua usando seu spawn padrão.
- As duas passagens usam `SceneFader`. Durante o fade a entrada permanece desativada, como na UI04.
- Transportar pistas, memórias descobertas e memórias recuperadas em runtime entre as cenas nesta entrega, sem salvar em disco. O retorno não pode perder Amizade e fechar o portão. Iniciar um novo jogo pela tela de título limpa o progresso da sessão anterior.
- Aceite: Play Mode percorre Praça → Cafeteria → Praça → Cafeteria; cada chegada ocorre no ponto correto e nenhuma troca se repete sem novo movimento do jogador. O retorno ocorre na porta visível, sem exigir Música, e não ocorre na posição antiga próxima à estante. Amizade e as pistas já descobertas permanecem disponíveis em ambos os sentidos.

### S4-FE-03 — Texto condicionado a pista

- A vitrola conserva o texto atual até o jogador encontrar a pista da fotografia da Cafeteria (`cafe_photo`). Depois disso, reexaminar a vitrola usa: “É a vitrola da fotografia. O disco continua no prato, à espera de alguém que o faça tocar.”
- A condição altera apenas o texto apresentado. A vitrola continua registrando sua pista no primeiro exame; reexames não duplicam pistas. A fala após a fotografia vale mesmo se a vitrola já tiver sido examinada.
- Aceite: Play Mode confere o texto antes e depois da fotografia e a contagem de pistas em ambos os caminhos de ordem; reiniciar uma partida volta ao texto inicial.

### S4-FE-04 — Prefab Door

- Criar um prefab `Door` reutilizável para passagens entre cenas, com trigger 2D e `SceneExit`. Instanciá-lo sob a `EntranceDoor` visível da Cafeteria e substituir o `GateExit` isolado da Praça por uma instância configurada do mesmo prefab. Referências ao `SceneFader`, ao portão da Praça e aos destinos ficam explícitas nas cenas.
- A `EntranceDoor` conserva seu visual de porta, mas perde o `MemoryGate` e o bloqueador físico. O trigger de retorno fica alinhado à sua base. Não há destino para a Torre nesta entrega, pois essa cena ainda não integra o fluxo.
- Aceite: as duas instâncias são ligadas ao mesmo prefab `Door`, cada uma tem destino e spawn próprios, não há `MonoBehaviour` ausente, a porta visível permite voltar à Praça e não há bloqueio por Música nela.

## Limites e dependências

- Não criar pistas, memórias ou áreas novas. Não modificar os diálogos da Dona Marta, áudio, HUD, Editor, pacotes ou render pipeline.
- Não salvar progresso em disco. O transporte entre cenas, se aprovado aqui, é apenas da sessão em execução e precisa ser conciliado com a S4-IA-02 para evitar duas fontes de estado.
- Cenas, prefab e assets de diálogo serão editados pelo Unity Editor ou script de autoria suportado, com seus `.meta`.
- A validação exige testes de regras determinísticas, Play Mode das interações e da ida/volta, verificação do Console e das referências da cena. Resultados anteriores da UI05 não contam como teste desta mudança.

## Decisões aprovadas

O usuário aprovou em 2026-11-16: incluir o transporte em memória nesta entrega; examinar globo e baú sem novas pistas; alterar a fala da vitrola depois da fotografia; criar o prefab `Door` reutilizável nas passagens. Inicialmente aprovou preservar a porta bloqueada pela Música. Após observar que o gatilho de retorno ficou perto da estante e sem uma porta correspondente, escolheu usar a `EntranceDoor` visível para voltar à Praça. Essa decisão substitui o bloqueio por Música nessa porta e exige validação visual e física do novo alinhamento.
