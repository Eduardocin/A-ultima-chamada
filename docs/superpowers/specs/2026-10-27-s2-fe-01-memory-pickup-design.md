# S2-FE-01 — Coleta do fragmento por MemoryPickup

## Status e fonte

Direção aprovada pelo usuário em 2026-10-27: “faça o recomendado”, após consulta ao PDF `Última Chamada (1).pdf`, seções 8–12 e 28. Este documento detalha a direção. O usuário aprovou o plano correspondente em 2026-10-27 (“plano aprovado”); execução autorizada nesta sessão. Resultados e limitações ficam no registro de evidências da task.

## Intenção e abordagem

Criar `MemoryPickup.cs` exclusivo para descobrir a memória ao coletar seu fragmento. Preservar a separação entre conteúdo e estado runtime e reutilizar `IInteractable`, `DialogueController` e o estado explícito de cena.

Alternativas consideradas: renomear todo `ClueInteractable` confundiria fragmentos e pistas; manter a carta somente como pista não atende à distinção DISCOVERED/RECOVERED do PDF. Abordagem escolhida: componente exclusivo e extensão mínima de `InvestigationState`, sem criar um segundo gerenciador de memória.

## Requisitos e aceite

- **S2-FE-01-A:** `UltimaChamada.Interaction.MemoryPickup` implementa `IInteractable`; referências explícitas a `MemoryData`, `InvestigationState`, diálogo de coleta, controlador e sprite. Prompt: “Coletar fragmento”. Testar pelo fluxo real de `PlayerInteraction` com objetos isolados.
- **S2-FE-01-B:** coletar registra descoberta uma única vez; não registra pista nem recupera memória. `DiscoverMemory(MemoryData)` retorna sucesso; `IsDiscovered(MemoryData)` consulta; `MemoryDiscovered` notifica uma vez e `Changed` atualiza apresentação. Nulo ou ID inválido não altera estado. Testes determinísticos verificam repetição, conteúdo intacto e ausência de `MemoryRecovered`.
- **S2-FE-01-C:** coleta válida abre o texto existente, esconde o sprite e torna o pickup indisponível. Diálogo já aberto, referências inválidas ou impossibilidade de abrir o texto impedem coleta sem consumir fragmento. A descoberta prévia impede repetição também por outro pickup da mesma memória. Testar desativação/reativação e dois pickups.
- **S2-FE-01-D:** feedback provisório “Fragmento encontrado: Amizade” pelo evento de descoberta e fila existente. HUD distingue “não descoberta”, “descoberta”, “pronta para reconstruir” e “recuperada”; objetivo antes da descoberta orienta procurar o fragmento e depois orienta investigar. Não implementar o painel narrativo final nesta task.
- **S2-FE-01-E:** na PracaTeste, Carta rasgada descobre Amizade; banco e fotografia continuam como duas pistas. A reconstrução exige descoberta e todas as pistas, inclusive se as pistas forem obtidas antes da carta. Memória sem pistas exigidas fica pronta somente após descoberta. NPC não oferece reconstrução antecipada. Fonte e portão continuam reagindo exclusivamente à recuperação.
- **S2-FE-01-F:** testes PlayMode isolados cobrem coleta, diálogo bloqueado, referências inválidas, repetição e feedback; integração cobre carta → banco → fotografia → Caio → transformação/portão. Registrar Console, referências e regressão; falha histórica do sprite da fonte deve ser identificada separadamente, sem mascarar novas falhas.

## Contratos e limites

A extensão de `InvestigationState` é o contrato mínimo necessário com Sistemas, a ser apresentado na revisão da equipe. Não criar `MemoryManager`, `ClueManager`, novos IDs nem enums compartilhados nesta task. Os cinco estados completos de memória do PDF permanecem escopo posterior; esta entrega implementa descoberta distinta de recuperação.

Não alterar FE-02 a FE-05, controles do Player, pacotes, Editor ou renderização. Preservar arquivos locais não versionados. Autoria de prefab/cena/assets somente pelo Editor, preservando GUIDs. Manter o nome e caminho do prefab `ClueLetter` para evitar movimentação desnecessária; trocar seu componente para `MemoryPickup`. Atualizar auxiliares de autoria para não recriar o contrato antigo.

## Documentação afetada

Após a revisão do plano, registrar decisão e atualizar S02 (fragmento), S03 (descoberta como pré-requisito) e S04 (carta deixa de ser terceira pista), sem reescrever evidências históricas. Registrar novas evidências em arquivo específico da task. PDF não requer correção de conceito; pode receber adendo técnico com API, dono dos arquivos, duas pistas e critério de aceite após validação e revisão da equipe.
