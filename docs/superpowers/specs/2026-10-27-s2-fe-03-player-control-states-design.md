# S2-FE-03 — Estados de controle do Player (proposta)

Status: aprovada pelo usuário em 2026-10-27. Fonte: tarefa S2-FE-03 informada pelo usuário e resposta de 2026-10-27 sobre diálogo durante a trava. O PDF técnico é referência, mas não define estes três estados.

## Intenção e escopo

Representar explicitamente os estados `Livre`, `EmDialogo` e `Travado` para que o Player não ande durante falas e para que uma trava externa não seja removida ao terminar um diálogo. A Foundation já bloqueia movimento, interação e prompt enquanto `DialogueController.IsOpen`; a FE-03 torna esse contrato observável e acrescenta a trava externa sem refazer o Input System, diálogo ou física.

Não inclui menu de pausa, cutscene, mudança de cena, animações novas, persistência ou novo comando de entrada.

## Abordagens

1. **Um estado mutável único.** Cada sistema define diretamente `Livre`, `EmDialogo` ou `Travado`. É curto, mas fechar o diálogo pode sobrescrever uma trava externa ainda ativa.
2. **Fontes de bloqueio independentes e estado derivado (recomendado).** O roteador acompanha sessão de diálogo e trava externa separadamente; calcula o estado e aplica movimento/interação conforme ambos. Preserva o bloqueio externo após o diálogo e reaproveita as referências existentes de cena.

A abordagem 2 foi aprovada para implementação.

## Comportamento proposto e aceite

### S2-FE-03-A — Estado observável

- Um enum público `PlayerControlState` expõe `Free`, `InDialogue` e `Locked` (nomes de C# em inglês; correspondem a Livre, Em diálogo e Travado).
- O estado inicial é `Free` quando não há diálogo nem trava. Abrir diálogo válido produz `InDialogue`; fechar restaura `Free`, salvo se houver trava externa.
- Uma API explícita no roteador permite ativar/desativar a trava externa de forma idempotente. Com trava e sem diálogo, o estado é `Locked`. Com ambos ativos, `InDialogue` tem prioridade de exibição; ao fechar, o estado volta a `Locked`.
- A transição de estado é notificável uma vez por mudança efetiva, depois de aplicar seus bloqueios ao movimento e à interação. Não há evento para repetir o mesmo estado.

Aceite: testes de estado inicial, abertura/fechamento, repetição, ordem trava→diálogo e diálogo→trava, e transições notificadas.

### S2-FE-03-B — Controle do mundo

- `InDialogue` e `Locked` interrompem imediatamente a velocidade do Rigidbody2D, ignoram movimento recebido e impedem novas interações com o mundo e prompt.
- A direção do `InteractionPoint` não muda enquanto o controle do mundo está bloqueado.
- `Free` restabelece o controle, inclusive a intenção de movimento já mantida pelo teclado, seguindo o comportamento existente da Foundation.
- Se a trava externa for removida com o roteador desabilitado, o movimento permanece parado até o roteador voltar a processar a entrada; soltar a tecla nesse intervalo não deixa intenção antiga armazenada.

Aceite: PlayMode com teclado virtual para movimento, prompt, alvo interativo, direção e retomada; integração sem regressão nas cenas Foundation e PracaTeste.

### S2-FE-03-C — Diálogo sob trava externa

- Uma trava externa não interrompe um diálogo já aberto: E continua avançando e Escape continua fechando a sessão.
- Com `Locked` e nenhum diálogo, E não inicia uma interação no mundo. Se um sistema abrir um diálogo programaticamente, a sessão aberta pode ser concluída normalmente; ao fechar, a trava externa continua ativa.
- Desabilitar ou destruir o `DialogueController` fecha a sessão e libera apenas o bloqueio devido ao diálogo; desabilitar o roteador não deve liberar uma trava externa ativa.

Aceite: PlayMode cobre E/Escape sob trava, ausência de interação com o mundo, fechamento forçado, reabilitação do roteador e preservação da trava.

## Limites e integração

`DialogueController` continua dono da sessão. `FoundationInputRouter` coordena as entradas e os dois motivos de bloqueio; `PlayerMovement` continua dono da física, e `PlayerInteraction` da seleção/prompt. Não altera `IInteractable`, IDs de memória/pista, eventos narrativos, ScriptableObjects ou assets de entrada. Nenhum prefab/cena precisa de componente novo se o estado ficar no roteador já presente.

Os testes existentes da Foundation e da Praça devem continuar passando. A verificação final no Unity Editor registra EditMode, PlayMode, referências de cena e Console; o roteiro visual confirma que o Player para durante a fala e volta a andar após o encerramento sem trava.
