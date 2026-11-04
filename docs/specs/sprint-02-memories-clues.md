# S02 — Memórias e pistas

## Conciliação aprovada do PR 8 — 2026-11-03

Na resolução dos conflitos, o usuário escolheu manter a interface atual do PR 8: HUD de checklist nas duas Praças, carta + bilhete + fotografia como três pistas, saída norte na V2 e sul na PracaTeste. Esta decisão prevalece sobre a substituição pelo cartão e as menções a duas pistas abaixo, para essas cenas. Componentes do cartão permanecem disponíveis para uso opt-in. Ver [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md). Não houve teste pós-integração pelo agente.

Status: autorizada pelo usuário em 2026-10-16 ("planejar e executar as próximas duas sprints"); decisões de detalhe registradas em [ADR-003](../decisions/ADR-003-sprint-02-03-investigation.md).
Fonte: [visão do produto](../product/vision.md), sprint 2 — "Descoberta e atualização do estado da investigação".

## Intenção e sucesso

O jogador examina objetos do mundo, descobre pistas e vê o estado da investigação atualizar. O mundo reage ao estado: o NPC conversa de forma diferente conforme as pistas encontradas. Reconstrução de memória fica na sprint 3.

## Escopo

Dados de conteúdo independentes (ScriptableObjects somente leitura em runtime), estado de partida separado em um componente de cena, objetos investigáveis que registram pistas, HUD simples do progresso. Sem persistência em disco, sem inventário, sem diário navegável (HUD fixo).

## Requisitos e critérios de aceite

### S02-STATE — Estado da investigação

- `ClueData` (id, título, descrição) é conteúdo; o estado descoberto vive em `InvestigationState`, nunca nos assets.
- Descobrir a mesma pista duas vezes não duplica nem dispara o evento de novo.
- Mudanças notificam por evento; consultas: pista descoberta, quantidade descoberta.
- Pista nula ou sem id é rejeitada sem exceção.

Aceite: testes EditMode de descoberta, repetição, entrada inválida e evento.

### S02-CLUE — Objetos investigáveis

- Examinar um objeto com pista abre um diálogo curto e registra a pista, uma única vez.
- O objeto muda de aparência depois de examinado (sprite "examinado") ou é coletado (some e deixa de ser interativo).
- Se o diálogo não puder abrir (já há conversa), a pista não é registrada.
- Reexaminar um objeto não coletado repete o texto sem duplicar a pista.

Aceite: teste PlayMode de examinar, repetir e coletar; inspeção visual na PracaTeste.

### S02-HUD — Progresso visível

> Substituído por [UI01](ui-01-memory-card.md) em 2026-10-17 (ADR-005). Mantido abaixo como histórico.

- Um painel fixo mostra "Pistas x/y" e a lista (título se descoberta, "???" se não).
- Atualiza ao descobrir pistas.

Aceite: teste PlayMode do texto antes/depois; captura da tela.

### S02-DIA — Diálogo condicionado ao estado

- A escolha do diálogo do NPC é função pura do estado (nenhuma, parte, todas as pistas); coberta por testes EditMode.

Aceite: testes EditMode da seleção; integração na sprint 3.

## S2-FE-01 — Descoberta do fragmento (ajuste aprovado em 2026-10-27)

Contrato detalhado e aceite: [spec da S2-FE-01](../superpowers/specs/2026-10-27-s2-fe-01-memory-pickup-design.md); decisão [ADR-006](../decisions/ADR-006-memory-pickup-discovery.md).

- `MemoryPickup` implementa `IInteractable` e descobre a memória associada, sem cadastrar pista nem recuperá-la.
- `InvestigationState.DiscoverMemory` registra uma vez e publica `MemoryDiscovered`; `IsDiscovered` consulta o estado separado dos assets.
- Coleta abre o texto provisório, oculta o sprite, remove elegibilidade de interação e mostra “Fragmento encontrado: <título>”.
- Conteúdo/referências inválidos ou diálogo ocupado impedem consumo. Repetição, segundo pickup da mesma memória e reativação não duplicam descoberta.
- Testes isolados de Gameplay cobrem o contrato sem depender da cena de Mundo.

## S2-FE-02 — Objetos de pista e gerente (ajuste aprovado em 2026-10-27)

Contrato detalhado e aceite: [spec da S2-FE-02](../superpowers/specs/2026-10-27-s2-fe-02-clue-objects-design.md); decisão [ADR-007](../decisions/ADR-007-clue-manager-objects.md).

- `ClueObject` e `InspectableObject` configurado com `ClueData` usam `ClueManager.RegisterClue` após abrir um diálogo válido; o gerente encaminha ao `InvestigationState`, que continua único dono de contagem, deduplicação e eventos.
- `InspectableObject` sem pista preserva a inspeção provisória da Foundation. Com pista, o primeiro exame fixa a cor e o reexame repete o texto sem novo registro.
- Banco e fotografia da `PracaTeste` são `ClueObject` e continuam sendo as duas pistas de Amizade; Carta rasgada permanece `MemoryPickup`.
- `ClueInteractable` permanece legado para cenas ainda não migradas. `IInteractable`, IDs, eventos e dados existentes permanecem estáveis.

## Fora desta sprint

Recuperação de memórias, reconstrução, transformação da praça, persistência, áudio, arte final.

## Ajuste aprovado para a narrativa da Praça — 2026-11-01

Os documentos corretos da Sprint 2 definem `fragment`, `note` e `photo` como as três pistas obrigatórias de Amizade. Nas cenas da Praça, coletar a Carta rasgada continua descobrindo Amizade e também registra a pista `fragment`; banco e fotografia registram `note` e `photo`. Assim, a conversa pronta com Caio exige 3/3. O ajuste substitui, para estas cenas, a regra anterior de carta separada + duas pistas. O `MemoryPickup` mantém configuração opcional para preservar outras cenas que ainda usem o contrato anterior.
