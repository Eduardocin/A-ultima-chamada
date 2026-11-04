# NAR — Integração narrativa da Praça V2

## Conciliação aprovada do PR 8 — 2026-11-03

Na resolução dos conflitos, o usuário escolheu manter a interface atual do PR 8: HUD de checklist nas duas Praças, carta + bilhete + fotografia como três pistas, saída norte na V2 e sul na PracaTeste. Esta decisão prevalece sobre a substituição pelo cartão e as menções a duas pistas abaixo, para essas cenas. Componentes do cartão permanecem disponíveis para uso opt-in. Ver [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md). Não houve teste pós-integração pelo agente.

Data: 2026-10-28.
Status: spec/plano aprovados em 2026-10-28; implementação retomada e realizada em 2026-10-30. Verificação técnica final: 7/7 testes curtos passaram; aceite manual pendente. [Evidências e roteiro](../aurora-narrative-integration-evidence.md).

## Revisão aprovada — 2026-11-01

O usuário escolheu integrar em `development` e seguir seu contrato atual: carta como fragmento de memória (`MemoryPickup`), banco e fotografia como duas pistas. Essa decisão substitui as menções a três pistas em NAR-04/05/08 abaixo; os registros de 2026-10-30 permanecem históricos. Descobrir o fragmento e as duas pistas e conversar com Caio continua acionando After e o portão norte. Reutilizar APIs e dados atuais da equipe, sem reverter FE-01/FE-02.

O animador da V2 passa a se chamar `EliasWalkAnimator`, preservando seu GUID, quadros, pivôs e algoritmo. O `SpriteWalkAnimator` legado de `development` permanece disponível para suas cenas. Push e abertura dos PRs foram autorizados nesta revisão; merge dos PRs continua fora do escopo.

## Validação revisada — 2026-10-29

O usuário solicitou menos testes para economizar tokens, com checagem mais robusta apenas ao final ou testes feitos por ele. O plano passa a usar duas execuções filtradas curtas de testes existentes ao final (controle de diálogo e regras de investigação), uma conferência de referências/Console/preservação e um roteiro manual que pode ser executado pelo usuário. Não são exigidos novos testes de PlayMode, ciclos RED/GREEN por tarefa nem repetição sistemática das suites portadas.

Os comportamentos e resultados esperados dos aceites abaixo permanecem exigidos; suas referências anteriores a testes automatizados indicam os cenários a verificar, cuja distribuição entre checagem final e roteiro manual agora segue o plano revisado. A execução humana pendente deve ser informada como pendente, nunca como teste passado. Esta revisão documental de 2026-10-29 manteve a pausa; o usuário solicitou a retomada em 2026-10-30.

## Intenção e abordagem proposta

Trazer o ciclo narrativo existente da Praça para `Assets/Scenes/PlazaTerrainV2Prototype.unity`, usando como fonte `origin/development` em `5cdc0b7`. Portar seletivamente código, conteúdo e testes necessários, preservando o mapa atual. Uma integração ampla das branches mistura cenas e versões incompatíveis do animador; reescrever os sistemas duplicaria trabalho já existente. A portabilidade seletiva é a recomendação técnica do agente.

## Decisões já aprovadas

### NAR-01 — Preservação do mapa e do Elias

Manter direção e posição atuais do portão ao norte, animação e sprites atuais do Elias. Não importar o `SpriteWalkAnimator` antigo nem seu `.meta`. Preservar câmera, velocidade de movimento, física, layouts, posições e autoria local existentes. Novos alvos narrativos devem ser adicionados sem reconstruir a praça. Isso adapta a referência ao portão sul de S04-GATE para a V2, sem alterar o histórico da PracaTeste.

Aceite: baseline atual do Editor comparado após integração; diferenças limitadas a novos objetos e ligações narrativas, incluindo o componente do portão. Script, GUID e frames do Elias idênticos; portão no mesmo transform.

### NAR-02 — Arte dos NPCs

As artes antigas servem de inspiração para novas animações simples. A animação antiga não será importada como final. Produção de novas animações tem especificação/lote próprios; não bloqueia o desenvolvimento dos sistemas de diálogo. Proposta transitória: uma pose estática existente de Caio, identificada como provisória, até a aprovação do novo idle.

## Comportamento proposto para a integração

### NAR-03 — Entrada, interação e diálogo

Reaproveitar S01-INT/DIA: E seleciona o alvo disponível mais próximo e inicia diálogo sem consumir a primeira fala; novos acionamentos avançam; Escape cancela; movimento e interação com o mundo ficam bloqueados enquanto a conversa está aberta. Prompt desaparece durante diálogo e fora de alcance. Conteúdo inválido não prende o jogador. Restaurar controles ao fechar, cancelar ou desativar o controlador.

Aceite: testes portados de seleção/diálogo e Play Mode com teclado virtual, cancelamento, reabertura, tecla mantida e colisão; leitura da interface em 1280×720 e 1920×1080.

### NAR-04 — Conteúdo da Praça

Trazer três pistas e textos existentes: Carta rasgada (`fragment`), Bilhete no banco (`note`) e Fotografia da fonte (`photo`); memória Amizade (`friendship`) associada a Caio (`caio`). Preservar conteúdo e IDs; não inventar falas ou pistas adicionais. Carta e fotografia são coletáveis; o banco pode ser reexaminado sem duplicar a pista. Estado da partida fica em runtime, sem alterar ScriptableObjects.

Usar o banco artístico atual como alvo. Arte antiga de carta/fotografia pode entrar provisoriamente; não substituir os bancos, fonte ou postes da V2 pelos sprites antigos. Localização dos novos alvos deve ser acessível, com carta próxima ao spawn e Caio junto à região do banco; registrar posições no baseline de integração.

Aceite: descoberta única, repetição, ausência de pista ao falhar abertura do diálogo e três pistas exigidas para reconstruir. Conteúdo importado rastreado à revisão de origem.

### NAR-05 — Caio e interface

Reusar os quatro estágios de Caio: sem pistas, parcial, pronto e recuperada. Com três pistas, prompt “Mostrar pistas”; recuperar memória apenas quando o diálogo pronto conseguir abrir, conforme comportamento de origem. Trazer prompt, identificação/fala, progresso de pistas, objetivo e notificações temporárias existentes, sem redesenho visual amplo.

Aceite: HUD e diálogo atualizam em cada estágio; o acionamento de abertura não pula fala; fechar/cancelar restaura controle. Não atribuir diálogos novos a Helena ou Dona Marta.

### NAR-06 — Transformação em runtime

Proposta: ao iniciar uma partida, apresentar Before independentemente da prévia escolhida no Editor; recuperar Amizade apresenta After usando os pares já aprovados da V2 (terreno, árvores, fonte, prédios e decoração). Água e luzes acompanham seus controladores atuais. Preservar células, matrizes, cores personalizadas e transforms; converter apenas cores padrão reconhecidas, conforme regra da apresentação existente.

A cena no disco mantém a prévia/autoria do usuário. Não chamar código de `Assets/Editor` em runtime nem restauradores antigos. Recarregar a cena inicia outra partida Before, sem persistência. Com estado já recuperado ao ativar a apresentação, aplicar After imediatamente.

Aceite: Play Mode before/after/reload, sem scripts ausentes e sem alteração em assets de conteúdo. Saída do Play não altera a prévia salva; nenhum objeto perde posição ou tile pintado.

### NAR-07 — Portão atual

Portão atual bloqueia antes da memória, examinar mostra texto trancado; depois libera passagem e deixa de ser interativo. Proposta visual transitória: ocultar apenas a folha fechada ao abrir, preservando batentes, cercas e demais cenário; uma nova arte aberta compatível será lote artístico separado. Não carregar Cafeteria nesta entrega.

Aceite: jogador não atravessa antes e atravessa depois, no portão atual ao norte; toda a proteção de perímetro restante é preservada. Validar abertura alcançável, sem colisores invisíveis sobrepostos.

### NAR-08 — Integração e evidências

Ciclo completo: carta → banco → fotografia → Caio → Amizade → transformação → portão livre. A ordem de coleta pode variar; não exigir uma sequência além das três pistas antes da reconstrução. Executar testes relevantes da V2 e dos módulos portados, validar Console, referências, percurso real e animação do Elias durante/apos conversa. Não depender das cenas antigas nem de AgentScripts em runtime.

## Limites

Unity 6000.5.9f1 e pacotes atuais; sem atualização de Editor/render pipeline/configurações globais. Assets serializados e `.meta` importados/configurados pelo Editor ou ferramentas suportadas. Não implementar Cafeteria/Torre, novas memórias, áudio, persistência, retratos animados ou novas animações nesta migração. Sem commit/push/merge autorizados nesta etapa.

## Registro de aprovação e pendências

O usuário aprovou a spec e o plano em 2026-10-28 com “sim”, incluindo Caio estático provisório, Before ao iniciar e abertura visual provisória do portão preservando batentes. Em 2026-10-29 solicitou simplificar os testes; em 2026-10-30 autorizou retomar a implementação. A integração foi implementada e tecnicamente verificada; o aceite manual e o versionamento pela equipe permanecem pendentes.
