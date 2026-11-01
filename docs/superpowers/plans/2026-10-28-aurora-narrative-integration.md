# Integração narrativa da Praça V2 — plano revisado

> **For agentic workers:** execução inline retomada e realizada em 2026-10-30, respeitando a validação simplificada solicitada em 2026-10-29. Implementação e checagem técnica concluídas; aceite manual pendente. Ver [evidências](../../aurora-narrative-integration-evidence.md) antes de repetir trabalho.

**Goal:** Levar diálogos, pistas, memória Amizade e abertura do portão à Praça V2.
**Architecture:** Portar seletivamente os módulos e dados de `origin/development` (`5cdc0b7`), com referências explícitas na cena atual. Apresentação Before/After local em runtime, usando os pares existentes e sem dependência de UnityEditor.
**Tech Stack:** Unity 6000.5.9f1, C#, física 2D, Input System, uGUI/TextMeshPro e pacotes existentes.
**Spec:** [Integração narrativa](../../specs/aurora-narrative-integration.md), aprovada em 2026-10-28; estratégia de validação revisada por solicitação do usuário em 2026-10-29.

## Global Constraints

- Manter o portão atual ao norte e a animação atual do Elias, incluindo script, GUID e sprites.
- Preservar mapa, câmera, física, posições, autoria local e stage; trabalhar no worktree existente `codex/aurora-large-map`.
- Editar cenas, prefabs e assets serializados pelo Editor ou ferramenta suportada; não inventar YAML.
- Não atualizar Unity/pacotes, mudar render pipeline/ProjectSettings, fazer commit, push ou merge.
- Nesta integração: Caio estático provisório; novas animações dos NPCs são outro lote. Sem Cafeteria/Torre, novas memórias, áudio ou persistência.

## Validação com menos custo — decisão de 2026-10-29

- Durante a implementação: conferir compilação e referências quando necessário para continuar. Sem execução repetida de suites, RED/GREEN obrigatório por tarefa ou capturas de cada etapa.
- Reaproveitar testes existentes e os já portados. Não criar mais fixtures nem importar baterias antigas apenas para aumentar cobertura.
- No final: uma rodada consolidada, com duas execuções filtradas curtas: `PlazaNarrativeFoundationTests` (bloqueio/liberação de controle) e `InvestigationStateTests` (regras de pistas/memória). Importar somente esta classe de regras se ainda ausente.
- Conferir em uma passagem as referências ausentes, o Console e os hashes protegidos do Elias/câmera/movimento contra o baseline já salvo.
- O usuário pode executar o roteiro manual abaixo. O agente pode fazê-lo caso solicitado. Essa escolha não bloqueia a implementação; o aceite fica pendente até existir o resultado.
- Repetir apenas a verificação afetada por uma falha ou correção posterior. Regressão ampla fica reservada a risco concreto identificado.
- Não apagar testes já existentes, reduzir critérios funcionais nem declarar como executado um teste delegado ao usuário.

Esta instrução explícita do usuário substitui, nesta tarefa, os gates de testes por etapa das skills utilizadas anteriormente. O comportamento esperado de NAR-01..08 permanece o mesmo.

## Estado anterior à retomada — histórico

- Baseline e backup anteriores à integração já existem: `docs/evidence/aurora-narrative-integration/baseline.json` e `Assets/_Recovery/BeforeNarrativeIntegration-20261028.unity`.
- Módulos Dialogue/Interaction/UI e dependência `NpcInteractable` já foram portados; router e referências de assembly adaptados. Recursos essenciais TMP importados do pacote instalado.
- `PlazaNarrativeSetup.WireDialogue()` terminou com sucesso e salvou a cena pelo Editor após o usuário resolver a janela de salvamento. Ainda falta validar seu funcionamento em conjunto.
- Evidências existentes: teste inicial de diálogo falhou pela ausência do módulo; repetição do baseline do Elias passou 3/3. Não há relatório verde final da integração.
- `PlazaNarrativeContentTests` foi preparado, mas não constitui prova de conteúdo integrado. Não gerar novamente os arquivos portados nem substituir a cena pelo backup.
- Ao retomar, confirmar o contexto atual do Editor e qualquer mudança do usuário antes de editar; PID e porta históricos não são autoridade.

## Task 1 — Finalizar interação e diálogo (NAR-01/03)

**Files:** `Assets/Scripts/Player/FoundationInputRouter.cs`, módulos existentes em `Assets/Scripts/{Dialogue,Interaction,UI,NPC}`, `AgentScripts/PlazaNarrativeSetup.cs` e `Assets/Scenes/PlazaTerrainV2Prototype.unity`.
**Interfaces:** `PlayerInputReader.InteractPressed/CancelPressed`, `PlayerMovement.SetControlEnabled(bool)`, `DialogueController.TryOpen/Advance/Close/OpenChanged` e `PlayerInteraction.TryInteract()`.

- [x] Conferir as referências já configuradas e corrigir apenas pendências de compilação/ligação encontradas.
- [x] Manter E para iniciar/avançar sem pular a primeira fala, Escape para fechar e bloqueio de movimento durante conversa. Verificação técnica na etapa 4; uso físico no aceite manual.

## Task 2 — Integrar pistas e Caio (NAR-02/04/05)

**Files:** `Assets/Scripts/Investigation/{ClueData,MemoryData,InvestigationState,ClueInteractable,InvestigationNpc,InvestigationHudView,InvestigationObjective,NotificationQueue,NotificationView}.cs`, seus `.meta`, os 12 assets de `Assets/ScriptableObjects/Investigation/`, arte provisória `Caio.png`, `Carta_Normal.png` e `Foto_Normal.png`; prefabs em `Assets/Prefabs/Narrative/`; cena V2 e `AgentScripts/PlazaNarrativeSetup.cs`.
**Interfaces:** `InvestigationState.DiscoverClue/TryReconstruct/IsRecovered`, eventos de pistas/memória e `InvestigationNpc.CurrentStage`/`Prompt`.

- [x] Importar conteúdo e módulos da revisão fixada, preservando IDs `fragment`, `note`, `photo`, `friendship` e `caio`, falas e metadados. Ajustar `AgentScripts/tools/narrative_port.py` para importar somente a classe de regras de investigação prevista na validação revisada.
- [x] Configurar carta próxima ao spawn, banco atual como alvo, fotografia acessível e Caio estático junto à região do banco; registrar os novos transforms sem mover cenário.
- [x] Ligar HUD, objetivo, notificações e quatro estágios de Caio; exigir as três pistas para recuperar Amizade. Não importar animações antigas dos NPCs como finais.

## Task 3 — Ligar transformação e portão (NAR-06/07)

**Files:** criar `Assets/Scripts/World/PlazaNarrativePresentation.cs`; portar/adaptar `Assets/Scripts/Investigation/MemoryGate.cs`; expandir `AgentScripts/PlazaNarrativeSetup.cs` e configurar a cena pelo Editor.
**Interfaces:** `PlazaNarrativePresentation.RefreshPresentation()` consulta a memória; `MemoryGate.IsOpen`/`CanInteract`; controladores atuais de água e decoração mantêm suas responsabilidades.

- [x] Preparar referências serializadas dos pares existentes para runtime; começar a partida Before e mudar para After ao recuperar Amizade, mantendo a prévia salva do usuário fora do Play.
- [x] Preservar células, matrizes, cores personalizadas e transforms; não chamar builders ou APIs do Editor em runtime.
- [x] Implementar abertura do portão atual preservando pilares/cercas: dois Sprite assets com recortes da textura existente. Bloqueio e ativação foram observados em runtime; passagem física fica no aceite manual.

## Task 4 — Checagem final e aceite manual (NAR-01/08)

**Files:** reutilizar `Assets/Tests/EditMode/PlazaNarrativeFoundationTests.cs`, portar `Assets/Tests/EditMode/InvestigationStateTests.cs` com seu `.meta` se necessário; registrar em `docs/aurora-narrative-integration-evidence.md` e `docs/evidence/aurora-narrative-integration/`.

- [x] Executar filtros curtos de EditMode: `PlazaNarrativeFoundationTests` 1/1 e `InvestigationStateTests` 6/6 passaram. Repetida apenas a fixture de diálogo após corrigir sua inicialização em EditMode; nenhuma bateria nova de PlayMode.
- [x] Conferir Console/referências e hashes protegidos; 0 referências/scripts ausentes, cenário e arquivos protegidos preservados. Observação final de Before/After com frames reais e 0 erros novos de gameplay após resolver erro da ferramenta.
- [x] Entregar o roteiro abaixo ao usuário e registrar evidências/limitações.
- [ ] Registrar resultado do aceite manual do usuário.

| Passo manual | Resultado esperado |
| --- | --- |
| Abrir V2, entrar em Play e andar com WASD/setas | Partida Before; Elias e câmera funcionam como antes |
| Aproximar de Caio, iniciar com E e cancelar com Escape | Primeira fala não é pulada; movimento bloqueia durante conversa e retorna ao fechar |
| Encontrar carta, examinar banco e recolher fotografia, em qualquer ordem | HUD chega a 3/3; coletáveis somem; reexaminar banco não duplica pista |
| Mostrar pistas ao Caio e concluir a conversa | Memória Amizade recuperada; objetivo e praça passam ao estado esperado, com água/luzes |
| Testar portão antes e depois da recuperação | Bloqueia antes; libera depois no mesmo local; pilares, cercas e perímetro permanecem |
| Sair do Play e iniciar novamente | Prévia salva permanece; nova partida começa com pistas zeradas e Before |

## Review Focus e conclusão

A revisão final concentra-se em controles presos após diálogo, pistas duplicadas, recuperação prematura, perda da autoria visual e colisores residuais no portão. Esses riscos são cobertos pelos dois filtros curtos e pelo roteiro manual; não geram novas suites por tarefa.

Implementação pronta para aceite não equivale a aceite manual concluído. Evidências técnicas registradas em 2026-10-30; falta o resultado humano do roteiro e o versionamento pela equipe. Nenhuma sprint foi marcada como entregue; alterações permanecem locais, sem commit/push/merge.
