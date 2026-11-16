# Tarefa 2 — Câmera ortográfica Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Entregar o acompanhamento XY do player com profundidade preservada, correspondente a S01-02 / S01-CAM.

**Architecture:** `CameraFollow` lê o Transform apresentado pelo player em `LateUpdate` e aplica XY mais offset, preservando o Z capturado em `Awake`. O componente recebe referência explícita pelo Inspector ou por `SetTarget`; a configuração ortográfica e o aceite visual na cena Foundation pertencem à tarefa 5.

**Tech Stack:** Unity 6000.5.9f1; URP 2D 17.6.0; Unity Test Framework 1.7.0; C#; assemblies existentes.

**Spec:** [S01-CAM](../../specs/sprint-01-foundation.md#s01-cam--câmera), aprovada em 2026-10-15. Origem: tarefa 2 do [plano da sprint](2026-10-15-sprint-01-foundation.md). Ler `AGENTS.md` antes de executar.

Status: plano autorizado para execução pelo usuário em 2026-10-15; implementação e testes concluídos por execução nativa; aceite visual na tarefa 5. Evidências e limitações em [registro da tarefa 2](../../sprints/sprint-01-task-02-progress.md). Este detalhamento não altera o comportamento aprovado na spec.

## Global Constraints

- “Câmera ortográfica acompanha o personagem mantendo sua posição de profundidade.”
- “A cena de teste oferece espaço para observar o acompanhamento.”
- “Não há zoom, transições, limites de mapa ou dependência nova de câmera nesta sprint.”
- Aceite S01-CAM: “percorrer a área e confirmar personagem visível e acompanhamento estável, sem tremor perceptível em movimento contínuo.”
- Preservar Unity 6000.5.9f1 e os pacotes instalados; não alterar configurações globais, SampleScene ou assets de terceiros.
- Usar namespace `UltimaChamada.Camera`; sem suavização, busca global de player ou alteração do movimento da tarefa 1.
- Criar assets e `.meta` pelo Editor/ferramentas suportadas; não editar YAML de cenas/prefabs.
- Preservar alterações locais e stage do usuário. Sem push ou merge; eventual commit seletivo abrange somente esta entrega.

## Base verificada e dependências

- Checkout limpo na inspeção; HEAD `f027472`, tarefa 1 versionada.
- `PlayerMovement.Awake` configura Rigidbody2D com interpolação; `FixedUpdate` aplica velocidade. A câmera deve ler `target.position`, sem ler `Rigidbody2D.position` ou mover o player.
- `UltimaChamada.Runtime` e `UltimaChamada.PlayMode.Tests` já existem; nenhuma mudança de asmdef é necessária.
- Evidência anterior: 3 EditMode e 29 PlayMode registrados na tarefa 1. Esses números são histórico, não resultado desta tarefa.
- Foundation ainda não existe; sua montagem continua na tarefa 5. Não alterar SampleScene para validar esta etapa.

## Review Focus

Cada condição recebe um teste na etapa 1:

1. Alvo com Z diferente: apenas XY influencia a câmera, que mantém seu Z inicial.
2. Offset diferente de zero: manter deslocamento XY constante durante o acompanhamento.
3. Referência ausente ou destruída: manter a última posição sem exceção.
4. Troca ou remoção de alvo em runtime: usar a nova referência no próximo LateUpdate, sem recapturar Z.
5. Componente desabilitado e reabilitado: pausar e retomar acompanhamento preservando a profundidade inicial.

## Arquivos e contratos

| Ação | Caminho | Responsabilidade |
| --- | --- | --- |
| Criar | `Assets/Scripts/Camera/CameraFollow.cs` | Acompanhamento de Transform |
| Criar | `Assets/Tests/PlayMode/CameraFollowTests.cs` | Comportamento e ciclo real de LateUpdate |
| Gerar no Unity | `Assets/Scripts/Camera.meta`, `Assets/Scripts/Camera/CameraFollow.cs.meta`, `Assets/Tests/PlayMode/CameraFollowTests.cs.meta` | Identidade dos novos assets |
| Criar na execução | `docs/sprints/sprint-01-task-02-progress.md` | Resultados RED/GREEN, revisão e limitações |

**Consome:** `UnityEngine.Transform.position`; assembly runtime e assembly PlayMode existentes. Sem dependência direta de `PlayerMovement`.

**Produz:** `UltimaChamada.Camera.CameraFollow : MonoBehaviour`, classe selada, com `public void SetTarget(Transform target)`; aceita `null` para remover o alvo. Campos privados serializados `Transform target` e `Vector2 offset` (padrão zero); profundidade privada capturada em `Awake`. `LateUpdate` aplica `(target.position.x + offset.x, target.position.y + offset.y, initialZ)` somente com alvo válido. `SetTarget` apenas substitui a referência; não reposiciona imediatamente. A reativação não recaptura profundidade.

Configurar `Camera.orthographic = true` na montagem da tarefa 5 e nas câmeras temporárias de teste. O componente não modifica projeção, zoom, rotação ou configurações de renderização.

## Execução — uma entrega testável

### Etapa 1: testes de acompanhamento (S01-CAM)

- [x] Ler as skills TDD e Unity CLI antes de escrever testes ou controlar o Editor. Conferir estado do Git e conexão; usar o Editor existente, sem abrir outro processo sobre o mesmo projeto.
- [x] Criar `CameraFollowTests` com objetos temporários isolados e teardown que destrói todos os objetos criados. Posicionar a câmera antes de adicionar `CameraFollow`, pois `Awake` captura Z. Para configurar `offset` privado no teste, usar helper de reflexão restrito a esse campo; não ampliar API de produção apenas para testes.
- [x] Escrever os testes abaixo. Para observar o ciclo real, usar `[UnityTest]` e aguardar `WaitForEndOfFrame` após mover/configurar o alvo; não chamar LateUpdate manualmente. Comparar posições por distância com tolerância `0,001` unidade, um valor de teste, não de produto.

| Teste | Preparação e assertions |
| --- | --- |
| `FollowsXYAndPreservesInitialZ` | Câmera começa em `(0,0,-10)`, alvo vai a `(4,3,7)`. Após o frame, câmera é `(4,3,-10)`; mover novamente para `(-2,5,-4)` exige `(-2,5,-10)`. |
| `AppliesConfiguredXYOffset` | Offset `(2,-1)`, alvo `(4,3,7)`: câmera `(6,2,-10)`; mover alvo a `(-2,5,7)` exige `(0,4,-10)`. |
| `MissingTargetKeepsCameraPosition` | Sem alvo, câmera inicia em `(2,3,-8)`; após dois frames permanece nessa posição. |
| `DestroyedTargetKeepsLastPosition` | Acompanhar alvo, destruí-lo e aguardar sua destruição; câmera permanece na última posição nos frames seguintes, sem exceções inesperadas. |
| `SwitchingAndClearingTargetPreservesDepth` | Trocar para alvo B em `(-3,6,20)` exige `(-3,6,-10)` no próximo frame; `SetTarget(null)` preserva essa posição ao mover B. |
| `ReenableResumesWithoutRecapturingDepth` | Desabilitar follow e mover alvo: câmera não acompanha. Mudar câmera a Z=-20 enquanto desabilitada; reabilitar exige alvo XY com Z=-10 capturado originalmente. |

- [x] Criar apenas a declaração mínima compilável de `CameraFollow` e seus contratos, sem acompanhamento, para executar a fixture. Confirmar falhas de assertions pelo comportamento ausente; testes defensivos podem passar antes da implementação. Erro de compilação/conexão não conta como RED. Registrar resultado real.

### Etapa 2: implementação mínima e GREEN

- [x] Implementar `Awake`, `SetTarget(Transform target)` e `LateUpdate` conforme o contrato acima. Usar a semântica de null de Unity para referências destruídas. Não adicionar suavização, parâmetros de zoom ou novas dependências.
- [x] Executar `UltimaChamada.Tests.CameraFollowTests` no Test Runner, aba PlayMode, `Run Selected`. Exigir os seis testes aprovados e nenhuma exceção inesperada. Salvar resultado e contagem no registro da tarefa.
- [x] Executar as suítes EditMode e PlayMode existentes uma vez para regressão. Exigir zero falhas/ignorados inesperados e zero erros de compilação; registrar contagens reais, ambiente e revisão/working tree.

Alternativa à UI: usar comandos suportados pelo Unity CLI instalado, conforme a skill e a conexão disponíveis, salvando relatórios e aguardando conclusão efetiva. Se o Editor estiver indisponível, registrar essas verificações como pendentes; não declarar GREEN ou aceite de S01-CAM.

### Etapa 3: revisão, evidências e versionamento

- [x] Revisar diff contra S01-CAM, conferir `.meta` e Console após os testes. No registro da tarefa, separar testes aprovados de aceite visual pendente. Atualizar o estado da tarefa 2 no plano da sprint/backlog apenas conforme as evidências reais, sem marcar S01-CAM integralmente aceito.
- [x] Revisar o conjunto de arquivos da entrega e o stage antes de eventual commit seletivo `feat: add foundation camera follow`. Incluir documentação alterada pela tarefa e assets com `.meta`; excluir arquivos/alterações alheios. Não publicar nem integrar branches.

## Integração e aceite pendentes na tarefa 5

Conectar `CameraFollow.target` ao Transform do player por referência explícita na Foundation, habilitar projeção ortográfica e escolher enquadramento/offset adequado ao espaço. Percorrer a área com movimento axial e diagonal, observar soltura e retomada e confirmar personagem visível sem tremor perceptível. Registrar condições da Game View e resultado observado.

Os testes desta tarefa comprovam posicionamento e ciclo de vida. A estabilidade visual com física interpolada e o espaço para observar o acompanhamento só serão aceitos após execução na cena integrada. Falha visual exige investigar e corrigir a causa; não ajustar o critério da spec.

## Autorrevisão do plano

- S01-CAM mapeado: acompanhamento/profundidade nas etapas 1–2; espaço de teste, visibilidade e tremor na tarefa 5; limites de escopo nas restrições e revisão.
- Contratos compatíveis com a tarefa 1 e com `SetTarget` previsto no plano original; nenhum consumidor adicional criado.
- Cinco condições de revisão cobertas pelos seis testes; nenhum teste meramente estrutural.
- Na preparação original do plano não houve implementação ou teste. A execução posterior autorizada está registrada nas evidências da tarefa 2.
