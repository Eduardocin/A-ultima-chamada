# Fase 3a — prédios norte e nordeste

Registro de execução em 2026-10-26, Unity 6000.5.9f1, worktree `codex/aurora-large-map`.
**Implementação, aceite visual e revisão independente concluídos; última repetição integral da regressão sem relatório final.** O usuário aprovou as seis capturas Before/After do norte, comércio e visão geral nesta sessão. Revisão independente sem achados críticos/importantes; [ADR-006](decisions/ADR-006-predios-bordas.md).

## Recortes — BLD-01 e BLD-02

- Seleção aprovada no handoff aplicada: 21 pares, 42 derivados. As outras 29 propostas foram rejeitadas no manifesto.
- Cinco lojas, seis módulos de telhado, três chaminés, uma placa, três lanternas e três estandartes.
- Todos importados a 48,5 PPU, Point, sem mipmaps ou compressão, pivô central na base. Cada par usa largura comum com margem transparente, sem esticar a imagem.
- Correção no auxiliar: os IDs After não têm sempre o mesmo número do Before. A seleção segue os pares recíprocos do manifesto; os nomes dos arquivos usam o ID Before em ambos os estados.
- Tratamento somente nos derivados: remoção dos fragmentos de borda pela regra registrada no auxiliar e alpha até o limiar medido (16/32 no Before, 64 no After). Contagens e hashes por peça no [manifesto](plaza-buildings-slices.json).
- Comparações Before/After do tratamento sobre branco, preto e cinza do chão: [lojas](evidence/buildings-3a/review-summary-storefront.png), [telhados e chaminés](evidence/buildings-3a/review-summary-roof.png), [complementos](evidence/buildings-3a/review-summary-extra.png). As 42 revisões individuais também estão nessa pasta. Inspeção visual do agente não encontrou halo externo evidente em escala nativa; a contagem residual de pixels avermelhados não é um teste automático de ausência de halo e permanece registrada.
- `PlazaBuildingAssets.Validate()` passou para os 42 derivados: fonte, hashes, pares, importação, pivôs, larguras e limiares.

Testes executados no Editor com janela já aberto, via Pipeline `run_tests`/`test_status`:

| Execução | Resultado |
|---|---|
| BuildingAssets antes da seleção/extração | 1 passou, 3 falharam por ausência de peças aceitas |
| Regressão da seleção por pares, antes da correção | 1 falhou |
| BuildingAssets após extração e correção | 5/5 passaram |
| Suíte EditMode completa após Task 2 | 22/22 passaram |

Resultados, nomes dos testes, hashes e métricas: [validation-task-02.json](evidence/buildings-3a/validation-task-02.json). A cena estava inalterada nessa etapa.

## Encaixe e decisão do usuário — BLD-05

Fachada + telhado empilhados medem entre 6,247 e 7,072 unidades, acima das 4,5 unidades disponíveis na base norte originalmente proposta em y=19,5. A [prévia dimensional descartável](evidence/buildings-3a/north-height-conflict.png) foi renderizada no Editor sem salvar objetos na cena; [medições](evidence/buildings-3a/north-height-conflict.json).

O usuário aprovou mover a fileira norte para **y≈16,8**, mantendo escala e telhados. Spec e plano foram atualizados antes do posicionamento. Topo y≤24 e espaço central do portão continuam obrigatórios.

## Prefabs e cena — BLD-03 a BLD-06

Sete variantes de prefab foram criadas pelo Editor, com referências explícitas de `WorldDepthOrder` e um único `BoxCollider2D` na raiz. O [layout](plaza-buildings-layout.json) define cinco lojas no comércio e seis prédios no norte, incluindo a Cafeteria.

Primeiro ciclo de testes PlayMode: **0/6**, todos falharam pela ausência dos prédios antes da implementação. Um disparo anterior descobriu zero testes antes da importação do arquivo novo; ele não conta como verificação.

O primeiro posicionamento validou faixas, bounds, espaçamento, corredor do portão e estado Before. O snapshot dos componentes e transforms preservados foi idêntico antes/depois: [preservation-placement.json](evidence/buildings-3a/preservation-placement.json).

A inspeção da primeira captura identificou duas correções, ambas concluídas com teste falhando antes da mudança: remoção dos volumes cinza antigos (`WestHouseVolume`/`EastHouseVolume`), que pertencem às duas fachadas a substituir; e assentamento dos telhados pelo contorno opaco, pois o retângulo inclui transparência sob as empenas. Os offsets são fixos para ambos os estados, usando alpha≥128 e sobreposição de 0,025 unidade. Os sete testes PlayMode dos prédios passaram.

`BuildPrefabs()` também foi repetido: reutilizou **7/7 prefabs idênticos**, sem sobrescrever conteúdo divergente. Os `.meta` e GUIDs dos prefabs foram preservados na correção do contato dos telhados.

### Ciclo Before/After e preservação

1. Capturas Before geradas a partir da cena salva.
2. `AuroraTerrainV2World.Paint("After")`, `AuroraGroundHierarchy.Tint("After")` e `PlazaBuildings.Present("After")` executados nessa ordem.
3. Validadores de mundo, chão e prédios passaram em After; `Validate("Before")` rejeitou corretamente a montagem After.
4. Capturas After geradas e a cena salva foi reaberta em Before, limpa. Validadores do chão e dos prédios passaram após a reabertura.

As capturas de norte e comércio medem 1920×1080, com câmera temporária baseada na câmera da cena; a visão geral mede 1600×1200. São renders de inspeção do Editor, não capturas com entrada física. Os objetos e câmeras temporários foram destruídos sem salvar na cena.

| Vista | Before | After |
|---|---|---|
| Norte | [captura](evidence/buildings-3a/before-north.png) | [captura](evidence/buildings-3a/after-north.png) |
| Comércio | [captura](evidence/buildings-3a/before-commerce.png) | [captura](evidence/buildings-3a/after-commerce.png) |
| Visão geral | [captura](evidence/buildings-3a/before-overview.png) | [captura](evidence/buildings-3a/after-overview.png) |

### Regressão e roteiro visual

Os **17/17 testes de prédios, hierarquia do chão e integração do terreno** passaram, incluindo as rotas LD01 com caixa livre 2×2 amostrada a cada 0,5 unidade. A suíte EditMode completa voltou a passar **22/22** após a implementação.

A primeira execução PlayMode completa passou 59/64: quatro falhas com entrada virtual zerada e uma expectativa antiga de 65 árvores. Após as seis remoções expressamente previstas em BLD-04/05, o manifesto de estados foi atualizado para 58 cerejeiras e uma árvore hero; a expectativa passou a uma fonte + 59 árvores. O teste de restauração passou individualmente (1/1), e o validador do mundo voltou a passar nos dois estados.

Na execução seguinte, **63/64** passaram: os quatro casos de entrada zerada passaram, mas o roteiro antigo chegou à nova loja central e tentou atravessar sua base em (20; 11). O roteiro foi adaptado para visitar a frente e contornar a extremidade leste antes de chegar atrás. O desvio em x=28,85, entre y=9,5 e 13,5, foi medido livre com caixa 0,8×0,8 a cada 0,2 unidade. Essa mudança afeta apenas o itinerário do teste; colisões e rotas aprovadas não foram alteradas. O roteiro corrigido passou individualmente: 47/47 pontos visitados e retorno ao spawn, em 77,25 s de tempo de jogo. A última repetição integral, iniciada antes da interrupção do turno, ficou sem relatório final; foi cancelada antes do spike da água. Portanto não se declara 64/64 em uma execução completa. O último relatório completo é 63/64 antes da correção do roteiro, seguido de 1/1 para o percurso corrigido.

### Revisão independente

Revisor em contexto separado, somente leitura: nenhum achado crítico ou importante. Única observação menor: finalizar este documento, que ainda descrevia aceite e correções como pendentes durante a revisão. A consolidação documental faz parte da Task 6.

O revisor não avaliou teclado físico, preferências estéticas já aprovadas, configurações preexistentes, interiores, desbloqueio da Cafeteria ou mudança de estado em runtime. Esses itens permanecem com os limites definidos pela spec e pelo usuário.

## Ambiente e preservação

A CLI beta.5 falhou na descoberta/autenticação do Pipeline local; somente a CLI foi atualizada para beta.14. Editor 6000.5.9f1 e pacotes do projeto foram preservados.

As alterações preexistentes em `.vscode/settings.json`, `ProjectSettings/EditorBuildSettings.asset`, `ProjectSettings/ProjectSettings.asset` e `Assets/_Recovery/` não foram restauradas ou incluídas em uma entrega própria. Sem push, PR ou merge.

Os testes visuais existentes gravam diagnósticos e capturas nos caminhos antigos de evidências da praça. Esses resultados novos foram preservados; a revisão automática bloqueou restaurá-los do HEAD por risco de sobrescrever alterações locais. Não houve tentativa de contornar essa rejeição.

Permanecem fora da comprovação: aceite com teclado físico e integração/versionamento pela equipe. A variabilidade observada na entrada virtual deve ser considerada ao reproduzir as suítes visuais. Nenhum sistema de interação, diálogo, memória ou progressão foi concluído por esta entrega.

## Decisões de execução e limites

- Pares selecionados pelo ID Before e campo `pair`, em vez de supor numeração igual entre estados. Evita selecionar peças After incorretas; o teste específico confere os 21 pares.
- Testes no Editor GUI já aberto, em lugar de fechar o Editor do usuário para batch. Importações e recompilações foram aguardadas; execuções com zero testes foram descartadas. As suítes registram seus números reais.
- Configurações preexistentes preservadas em lugar da restauração ampla do plano para HEAD. Reverter essas configurações poderia apagar trabalho local do usuário.
- Caminhos reais `Environment/Dressing` usados em vez da abreviação `Dressing` do plano. A guarda recusou a primeira operação antes de mutar a cena.
- Os dois volumes cinza são parte das fachadas cuja substituição já estava aprovada. Foram identificados pelo Editor; props vizinhos permaneceram. Um erro de identificação teria removido cenário fora do escopo, por isso a lista de remoções é explícita e o snapshot exclui somente essa lista e os prédios novos.
- Contato dos telhados medido por pixels opacos, com offset comum aos dois estados. O risco de um encaixe inadequado foi tratado pelo teste de contato e pelo aceite das capturas.
- Variantes em PlayMode comparadas pela composição real dos sprites: a cena carregada nesse modo não conserva a conexão de prefab consultada pelo oráculo anterior. Referências dos assets de prefab foram verificadas separadamente no Editor.
- Expectativas de quantidade de árvores e waypoints do roteiro acompanham as remoções e bases aprovadas. Não foram alterados colliders para acomodar testes.
- Nenhum merge, push ou PR. Branch e worktree permanecem para o usuário; os limites de produto adiados continuam fora do escopo.
