# UI01 — Cartão de memória

## Conciliação aprovada do PR 8 — 2026-11-03

Na resolução dos conflitos, o usuário escolheu manter a interface atual do PR 8: HUD de checklist nas duas Praças, carta + bilhete + fotografia como três pistas, saída norte na V2 e sul na PracaTeste. Esta decisão prevalece sobre a substituição pelo cartão e as menções a duas pistas abaixo, para essas cenas. Componentes do cartão permanecem disponíveis para uso opt-in. Ver [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md). Não houve teste pós-integração pelo agente.

Status: aprovada pelo Marcos (UI / Áudio / Integração) em 2026-10-17, com adendo aprovado em 2026-11-02 (modelo de descoberta); decisões em [ADR-005](../decisions/ADR-005-ui-01-memory-card.md).
Fonte: GDD, seção "Investigação na interface" ("transmitir reconstrução de memória, não checklist") e tarefa S2-MA-01 do controle interno ("MemoryPanel … em tom de recordação, sem checklist 2/3"). Depende de [S02](sprint-02-memories-clues.md), [S03](sprint-03-investigation.md) e [S04](sprint-04-plaza-vertical-slice.md). Substitui [S02-HUD](sprint-02-memories-clues.md#s02-hud--progresso-visível) e altera a parte de contagem de [S04-OBJ](sprint-04-plaza-vertical-slice.md#s04-obj--próximo-passo-claro).

## Adendo 2026-11-02 — modelo de descoberta (ADR-006)

Aprovado pelo Marcos em 2026-11-02 ("Sim, pode seguir"). A [ADR-006](../decisions/ADR-006-memory-pickup-discovery.md), integrada na `development` pelo PR #4, separa **descobrir** a memória (a carta, via `MemoryPickup` e `InvestigationState.DiscoverMemory`) de **encontrar pistas** (banco e fotografia). A carta deixou de ser pista. Este adendo prevalece sobre os requisitos abaixo onde houver conflito.

- **UI01-DATA:** `MemoryData` ganha `openingFragment` (TextArea, sem pontuação final, até 30 caracteres): o trecho que aparece quando a memória é descoberta. Conteúdo provisório da Amizade: "Uma praça". O `memoryFragment` de `Clue_fragment` fica sem uso, como o próprio asset (legado na ADR-006).
- **UI01-TEXT:** o cartão usa o seu próprio estágio:
  - **Oculto:** memória não descoberta.
  - **Fragmentada:** memória descoberta, ainda sem todas as pistas, inclusive sem nenhuma pista. A frase começa pelo `openingFragment` seguido de "…" e depois traz os fragmentos das pistas encontradas, na ordem de `RequiredClues`. Exemplo com o banco: "Uma praça… duas pessoas…". Com `openingFragment` vazio, a frase começa direto pelas pistas e, se não houver nenhuma, mostra "…".
  - **Reconstruída** e **Recuperada:** inalteradas.
  - O fallback de `reconstructedText` vazio passa a incluir o `openingFragment` como primeiro trecho.
- **UI01-PIECES:** um pedaço por pista exigida. Na Amizade são 2 (banco e fotografia). A descoberta não acrescenta pedaço.
- **UI01-EXPAND:** a descoberta da memória também expande o cartão por `expandSeconds`, com o `openingFragment` destacado. Pistas encontradas antes da descoberta não expandem nem mostram o cartão, porque ele continua oculto até a descoberta.
- **UI01-OBJ:** vale o `InvestigationObjective.Text(found, required, recovered, discovered)` da `development`, com os textos desta spec. Antes da descoberta: "Objetivo: explore a praça e procure fragmentos."; depois, até ficar pronta: "Objetivo: continue procurando pistas.".

## Intenção e sucesso

O jogador percebe a memória voltando aos pedaços, e não preenchendo uma lista. Hoje o HUD mostra "Pistas 1/3", "[ ] ???" e "Memória: … — bloqueada", o que transforma a investigação em checklist e contradiz o GDD.

O cartão substitui esse HUD. Ele mostra a frase da memória crescendo a cada pista, indica o quanto falta só por desenho e ocupa pouco espaço, para não competir com a cidade, que é o que comunica o progresso.

Sucesso: na `PracaTeste`, um jogador novo completa o ciclo sem ver nenhum número de pistas e sabe a qualquer momento se ainda falta algo.

Anti-objetivos (falha mesmo se funcionar):
- Qualquer dígito de contagem ou "???" na tela.
- O cartão entregar o nome do dono da memória antes da entrega.
- O cartão repetir a fala final do NPC, que pertence à caixa de diálogo.
- O cartão cobrir a praça de forma permanente.

## Escopo

Componente de UI do cartão, lógica pura de texto e estágio, dois campos de texto de conteúdo, ajuste dos textos de objetivo, substituição do HUD na `PracaTeste` e atualização dos testes afetados.

Arte provisória: retângulos e cores da paleta do pitch deck (roxo-escuro, lilás, dourado) com a fonte TMP atual.

## Requisitos e critérios de aceite

### UI01-DATA — Texto de memória no conteúdo

- `ClueData` ganha `memoryFragment` (texto curto, TextArea): o trecho que a pista acrescenta à frase da memória.
- `MemoryData` ganha `reconstructedText` (TextArea): a frase completa exibida quando todas as pistas foram encontradas.
- O conteúdo dos fragmentos vem sem pontuação final; as reticências são colocadas pela lógica (UI01-TEXT). A lógica não altera maiúsculas: como a ordem é fixa (`RequiredClues`), o roteirista escreve o primeiro fragmento com inicial maiúscula.
- Campos vazios não quebram nada:
  - `memoryFragment` vazio usa o `Title` da pista.
  - `reconstructedText` vazio usa todos os fragmentos separados por ", " e terminados em ".".
- Assets da memória Amizade (`Clue_fragment`, `Clue_note`, `Clue_photo`, `Memory_friendship`) recebem textos provisórios baseados no GDD, marcados como provisórios para o Theo revisar:
  - fragmentos: "Uma praça", "duas pessoas", "alguém esperando";
  - reconstruída: "Uma praça. Duas pessoas. Alguém que sempre esperava pelo outro.", sem citar Caio nem a cafeteria.
- Limites de texto, documentados no tooltip dos campos: fragmento até 30 caracteres; reconstruída até 100.

Aceite: EditMode dos fallbacks; inspeção dos assets.

### UI01-TEXT — Frase por estágio (função pura)

O estágio vem de `InvestigationNpc.SelectStage` (sem novo enum):
- **NoClues:** cartão oculto.
- **Partial:** fragmentos das pistas encontradas, na ordem de `MemoryData.RequiredClues` (não na ordem da descoberta), cada um seguido de "…" e separados por espaço. Exemplo: "Uma praça… alguém esperando…". Pistas não encontradas não geram texto.
- **Ready:** `reconstructedText`.
- **Recovered:** `reconstructedText`, até o cartão se recolher (UI01-RECOVER).

O texto nunca contém dígitos nem "???" vindos da lógica; o conteúdo do Theo fica fora dessa garantia.

Aceite: EditMode cobrindo:
- os quatro estágios;
- ordem independente da ordem de descoberta;
- fallbacks;
- ausência de dígitos e de "???" com conteúdo sem números.

### UI01-PIECES — Progresso sem número

- Um ícone de "papel rasgado" com um pedaço por pista exigida (`RequiredClues.Count`).
- Pedaços de pistas encontradas aparecem preenchidos; os demais, vazados.
- No estágio Ready todos ficam dourados.
- Nenhum texto numérico acompanha o ícone.

Aceite: PlayMode conferindo a quantidade de pedaços preenchidos em cada etapa da praça.

### UI01-COMPACT — Repouso compacto

- Em repouso o cartão fica no canto superior direito, com o ícone e a frase em uma única linha, truncada com reticências se não couber.
- Largura máxima: 25% da largura da tela de referência.
- Fica legível em 1280×720 e 1920×1080: texto com no mínimo 16 px de altura de linha em 720p.

Aceite: capturas de tela nas duas resoluções.

### UI01-EXPAND — Destaque ao descobrir

- Quando uma pista exigida por esta memória é descoberta, o cartão se expande por `expandSeconds` (padrão 4 s, tempo não escalado, configurável no Inspector).
- No modo expandido a frase aparece completa, em até 3 linhas, e o fragmento recém-adicionado aparece destacado em dourado (rich text TMP).
- Uma nova descoberta durante a expansão reinicia o tempo e passa o destaque ao fragmento mais novo.
- Pistas de outras memórias são ignoradas.
- Se a pista descoberta completa a memória (passa a Ready), o cartão expande mostrando a frase reconstruída inteira em dourado, sem destaque de fragmento: é o momento da revelação.
- A notificação de S04-FEED continua inalterada.

Aceite: PlayMode — expande ao descobrir, volta ao compacto depois do tempo e reinicia na segunda descoberta. EditMode do texto com destaque.

### UI01-READY — Memória reconstruída

- No estágio Ready a borda fica dourada e o cartão mostra só a frase reconstruída.
- Não há lista de pistas nem dica escrita.

Aceite: PlayMode depois da terceira pista.

### UI01-RECOVER — Recolher após a entrega

- Cada estágio visível tem um rótulo fixo de UI no topo do cartão: "Memória fragmentada" (Partial), "Memória reconstruída" (Ready) e "Memória recuperada · <título>" (Recovered). O título da memória só aparece depois da entrega.
- `MemoryRecovered` dispara no mesmo frame em que o diálogo da entrega abre. Por isso, a contagem de `recoverSeconds` (padrão 3 s, tempo não escalado) começa quando esse diálogo fecha, para o jogador ver o cartão se recolher. Para isso a view referencia o `DialogueController`, como a `DialogueView` já faz. Sem essa referência, a contagem começa no próprio evento.
- Ao fim da contagem, o cartão se oculta.
- Se a memória já estava recuperada quando o componente foi ativado, ele nasce oculto.
- A fala do NPC é exibida só pela caixa de diálogo.

Aceite: PlayMode — oculto depois do tempo; oculto ao ativar com memória já recuperada.

### UI01-OBJ — Objetivo sem contagem

`InvestigationObjective.Text` passa a retornar:
- **NoClues:** "Objetivo: explore a praça e procure fragmentos." (inalterado)
- **Partial:** "Objetivo: continue procurando pistas." (sem a contagem)
- **Ready:** "Objetivo: descubra a quem pertence esta memória." (não cita o Caio)
- **Recovered:** "Objetivo: atravesse o portão ao sul, rumo à Cafeteria." (inalterado)

A linha de objetivo fica num rótulo próprio no canto superior esquerdo, separada do cartão.

Aceite: EditMode da função (`Sprint4LogicTests` atualizado); PlayMode do texto em cada etapa.

### UI01-REPLACE — Substituição do HUD

- Na `PracaTeste`, o objeto `InvestigationHud` (com `InvestigationHudView`) é substituído pelo cartão e pelo rótulo de objetivo.
- `InvestigationHudView` e as asserções de "Pistas x/y" saem do projeto; os testes passam a verificar o cartão.
- A cena é alterada pelo Editor, por um script de autoria em `AgentScripts/`, como nas sprints anteriores. Nada de YAML editado à mão.
- Os scripts de autoria que hoje criam `InvestigationHudView` (`AgentScripts/PlazaSetup.cs` e `AgentScripts/InvestigationSetup.cs`) são atualizados para criar o cartão, para que regenerar a cena não traga o HUD antigo de volta.
- Entrega em um único PR na branch `feature/ui-memory-panel`, com aviso explícito à Iasmin (Sistemas) e ao Theo (Narrativa) sobre os arquivos deles que foram tocados.
- O fluxo completo (S04-LOOP) continua passando.

Aceite: EditMode e PlayMode completos, sem regressões; Console sem erros em Play Mode na `PracaTeste`.

## Organização e responsabilidades

- Código novo em `Assets/Scripts/UI` (eixo UI): a view do cartão, a lógica pura de texto e a view do objetivo.
- Mudanças fora do eixo, avisadas no PR:
  - campos em `ClueData`/`MemoryData` e textos de `InvestigationObjective`, de Sistemas (Iasmin);
  - textos provisórios nos assets de conteúdo, de Narrativa (Theo);
  - substituição na cena de teste `PracaTeste`.

## Fora desta spec

- Arte final da moldura e do ícone, e a fonte Hearth (Sprint 6).
- Painel completo no menu de pausa (ESC).
- Abrir o cartão quando o jogador fica parado.
- Objetivos que apontam lugares ("algo perto da fonte").
- Áudio do cartão (entra com o AudioManager).
- Várias memórias simultâneas: o cartão mostra a memória configurada no Inspector, e a Cafeteria reutiliza o componente.
- Persistência.
