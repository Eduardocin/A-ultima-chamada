# S2-FE-02 — ClueObject, InspectableObject e ClueManager

## Status e fontes

Abordagem aprovada pelo usuário em 2026-10-27 (“aprovo”): aproveitar o comportamento de `ClueInteractable` em `ClueObject`, encaminhar registro por `ClueManager` sem duplicar o estado de `InvestigationState`, e permitir pista opcional em `InspectableObject` preservando o objeto de teste da Foundation. Plano aprovado em 2026-10-27 (“aprovado”); execução integral autorizada em seguida (“vamos executar toda a task s2-fe-02”).

Fontes: `docs/specs/sprint-02-memories-clues.md` (S02-STATE/S02-CLUE), `docs/product/vision.md`, PDF `Última Chamada (1).pdf` (seções 8, 12 e 28) e regras de eixos fornecidas pelo usuário. O PDF é referência de produto, não instrução operacional. A decisão local de manter `InspectableObject` intacto na ADR-003 é substituída somente para a configuração opcional de pista; o comportamento sem pista continua igual.

## Intenção e limites

Objetos de pista e objetos inspecionáveis configurados como pista notificam um único ponto de entrada, `ClueManager`. O gerente encaminha o registro ao `InvestigationState` da cena, que continua dono da deduplicação, da contagem e dos eventos `ClueDiscovered`/`Changed`. Nenhum novo ID, evento compartilhado, formato de `ClueData` ou estado de memória é criado. `MemoryPickup` continua descobrindo memória, sem contar como pista.

`ClueObject` assume a apresentação de pista já usada por banco e fotografia. `ClueInteractable` permanece como componente legado para cenas externas antigas, com seu registro direto no estado até que elas sejam migradas; convertê-lo imediatamente em adaptador dependente de `ClueManager` quebrava a Praça antes da migração. Os dois objetos da `PracaTeste` passam a usar `ClueObject`. O prefab de `InspectableObject` da Foundation permanece sem pista e segue alternando a cor a cada interação. Em uma instância com pista atribuída, a inspeção precisa de diálogo válido e gerente, registra a pista depois de abrir o texto e mantém a cor de examinado nas inspeções seguintes.

## Requisitos e aceite

- **S2-FE-02-A — Gerente único:** `UltimaChamada.Investigation.ClueManager` tem referência explícita a `InvestigationState` de cena e expõe `bool RegisterClue(ClueData clue)` e `bool HasClue(ClueData clue)`. Registro inválido, repetido ou sem estado retorna `false` sem mutar assets nem emitir evento. Um registro novo emite apenas os eventos já existentes do estado, uma vez. Testes EditMode cobrem contagem, eventos, nulo/ID inválido, repetição e ausência de estado.
- **S2-FE-02-B — Objeto de pista:** `ClueObject : MonoBehaviour, IInteractable` recebe `ClueData`, diálogo, `ClueManager`, `DialogueController`, renderer, sprite examinado e `collectOnExamine` por referências explícitas. Abre diálogo válido antes de tentar registrar. Se diálogo estiver ocupado, inválido ou faltar dependência, não registra nem altera a aparência. Pista não coletável troca para sprite examinado e pode repetir o diálogo sem duplicar registro; pista coletável oculta o sprite e deixa de ser interativa após a primeira inspeção. Testes PlayMode isolados usam `PlayerInteraction` e verificam fluxo, repetição, bloqueio e referências.
- **S2-FE-02-C — Inspeção com pista opcional:** `InspectableObject` continua implementando `IInteractable`. Sem pista, mantém prompt “Examinar objeto” e alternância de cor da Foundation, sem depender de gerente ou diálogo. Com `ClueData` atribuído, exige gerente/controlador/diálogo válidos, abre o texto, registra via `ClueManager` e muda para a cor de inspecionado. Reexame repete o texto sem recolorir para o estado inicial nem duplicar a pista. Diálogo ocupado ou configuração incompleta não altera cor/estado. Testes PlayMode cobrem ambos os modos, incluindo ausência de referências e reexame.
- **S2-FE-02-D — Integração da praça:** banco e fotografia da `PracaTeste` são `ClueObject`, com as mesmas duas pistas, dados/diálogos, sprites e posições. Uma instância `ClueManager` na cena aponta para o `InvestigationState`; os dois objetos apontam para ela. A carta continua `MemoryPickup`. O fluxo real carta → banco → fotografia → Caio mantém HUD/notificações, reconstrução, transformação e portão. Testes de integração e inspeção no Editor verificam referências, scripts e Console; a Foundation mantém o prefab sem pista.
- **S2-FE-02-E — Contratos e colaboração:** `IInteractable`, IDs, eventos e ScriptableObjects existentes não mudam. O registro tem um único dono (`InvestigationState`), e o novo gerente é apenas a entrada de Gameplay. Prefabs/cena são editados pelo Unity Editor com GUIDs preservados; a alteração para o eixo Sistemas é documentada para revisão da equipe antes da integração em `development` por Marcos.

## Decisões de comportamento

O diálogo vem antes do registro. Se a pista já estiver descoberta em outro objeto, o registro retorna `false`, mas a inspeção local ainda mostra o texto e aplica a aparência após `TryOpen` bem-sucedido. `ClueObject` coletável fica indisponível após sua própria primeira inspeção. `InspectableObject` sem pista não aciona diálogo nem gerente e pode continuar alternando a cor indefinidamente. Um `ClueData` atribuído, mesmo inválido, ativa o modo de pista e impede interação até corrigir a configuração; não há fallback silencioso para o modo da Foundation.

## Fora do escopo

Estados completos de memória, `MemoryManager`, novas pistas/IDs, alterações de `ClueData` ou `InvestigationState`, refatoração do controle do player (FE-03), destaque do alvo (FE-04), seleção do mais próximo (FE-05), novas cenas/áreas, pacotes e configurações globais.
