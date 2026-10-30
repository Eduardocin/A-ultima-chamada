# ADR-007 — Registro de pistas por ClueManager

Data: 2026-10-27. Status: aceita após aprovação da abordagem e do plano S2-FE-02 pelo usuário. Fonte técnica: PDF `Última Chamada (1).pdf`, seções 8, 12 e 28; [spec detalhada](../superpowers/specs/2026-10-27-s2-fe-02-clue-objects-design.md).

## Contexto

O PDF nomeia `ClueObject`, `InspectableObject` e `ClueManager` no fluxo de pistas. A implementação existente registrava as pistas diretamente por `ClueInteractable` no `InvestigationState`, e `InspectableObject` só alternava a cor. O estado já publica `ClueDiscovered` e `Changed`, consumidos por HUD/notificação.

## Escolha

- `ClueManager` é o ponto de entrada de Gameplay para pistas e delega a `InvestigationState.DiscoverClue`; não guarda uma segunda coleção nem cria eventos novos.
- `ClueObject` implementa `IInteractable`, abre diálogo válido, registra pelo gerente e aplica o visual examinado ou oculta a pista coletável. Banco e fotografia da Praça usam esse componente com os mesmos dados e IDs.
- `InspectableObject` aceita configuração opcional de pista. Sem ela mantém a alternância da Foundation; com ela registra pelo gerente após abrir o diálogo e mantém a cor de examinado.
- `ClueInteractable` continua com o comportamento original para cenas legadas. A tentativa de convertê-lo em adaptador antes de migrar a Praça deixou banco/fotografia indisponíveis; preservar o componente evita quebrar cenas ainda não migradas. Isso mantém duas implementações de interação durante a transição, mas só o novo fluxo usa o gerente.
- Prefabs e cena são migrados com o Editor, mantendo seus GUIDs; nenhuma mudança em `IInteractable`, `ClueData`, IDs ou eventos.

## Alternativas

Transferir estado e eventos para um novo gerente duplicaria a fonte de progresso e ampliaria o eixo Sistemas. Fazer `ClueInteractable` herdar imediatamente de `ClueObject` quebraria cenas sem referência ao gerente. A migração de todos os usos legados excede esta task.

## Consequências

A equipe de Sistemas deve revisar o contrato de encaminhamento antes da integração por Marcos. Referências externas a `ClueInteractable` continuam carregando; novos objetos de pista devem usar `ClueObject`. Requisitos S2-FE-02-A a E e S02-STATE/CLUE/HUD. Resultados e limites ficam no relatório específico da FE-02.
