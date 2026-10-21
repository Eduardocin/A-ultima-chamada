# S01 — Fundação jogável

Status: aprovada pelo usuário em 2026-10-15; fundação implementada, com aceite humano/equipe pendente. Complementos FE-03/04/05 aprovados em 2026-10-21; evidências no registro específico.
Data: 2026-10-15.
Fonte: plano técnico fornecido pelo usuário, seção 28, Sprint 1; contexto em `../product/vision.md`.

## Intenção e sucesso

Preparar a primeira fundação jogável de Última Chamada: um personagem consegue andar em um ambiente 2D top-down, respeitar obstáculos, aproximar-se de um NPC e concluir uma conversa. A cena usa placeholders; a Praça narrativa completa fica para a sprint 4.

O usuário solicitou estrutura inicial, instruções para agentes e spec driven development. Esta spec propõe o comportamento da fundação sem antecipar o MVP inteiro.

## Base inspecionada

Unity 6000.5.9f1; URP 2D 17.6.0; Input System 1.20.0; uGUI 2.5.0; Test Framework 1.7.0. As versões foram lidas do projeto, sem atualização ou verificação externa. Existem SampleScene e assets do template, sem scripts próprios de gameplay encontrados. O repositório está sem commits e contém arquivos staged e alterações locais anteriores a esta preparação.

## Escopo aprovado

Recomenda-se um protótipo local para desktop com teclado, usando o Input System instalado, câmera ortográfica simples e diálogo linear em uGUI. A plataforma final, resolução de referência e direção de arte não foram definidas pelo usuário. A aceitação desta spec aprova somente esse alvo de protótipo; não fecha esses temas para o MVP.

Alternativas consideradas: implementar já os oito sistemas do documento aumenta dependências antes de validar a fundação; adotar um framework externo de SDD adiciona configuração sem necessidade identificada. A recomendação é Markdown versionado com requisitos, critérios, decisões e evidências.

## Requisitos e critérios de aceite

### S01-MOV — Movimento e colisão

- WASD e setas movem o personagem nos dois eixos do plano 2D.
- Soltar as teclas interrompe o movimento, sem deriva.
- Movimento diagonal tem a mesma velocidade total que o axial, dentro da tolerância do teste.
- Rigidbody2D e Collider2D impedem atravessar obstáculos sólidos durante o uso normal; não há gravidade vertical de plataforma.
- Velocidade é configurável no Inspector e movimento físico independe da taxa de quadros.

Aceite: executar movimento axial e diagonal, soltar as teclas e caminhar contra cada face e canto de um obstáculo; nenhum atravessamento ou bloqueio permanente. Verificar a normalização da direção em teste automatizado e a integração da física em Play Mode.

### S01-CAM — Câmera

- Câmera ortográfica acompanha o personagem mantendo sua posição de profundidade.
- A cena de teste oferece espaço para observar o acompanhamento.
- Não há zoom, transições ou dependência nova de câmera nesta sprint. O complemento FE-04, aprovado em 2026-10-21, acrescenta limites opcionais da sala conforme [spec complementar](sprint-01-fe-03-04-05.md).

Aceite: percorrer a área e confirmar personagem visível e acompanhamento estável, sem tremor perceptível em movimento contínuo.

### S01-INT — Interação

- E aciona um alvo disponível dentro do alcance configurado.
- Um contrato `IInteractable` permite usar o mesmo fluxo para o NPC e um objeto de teste.
- Havendo vários alvos, selecionar o mais próximo do ponto de interação; empates devem manter uma escolha estável enquanto os candidatos não mudarem.
- Cada pressionamento gera no máximo uma interação. Fora do alcance, E não produz efeito nem erro.
- Um prompt mostra a tecla de interação quando há alvo válido; desaparece ao sair do alcance e durante diálogos.

Aceite: testar dentro/fora do alcance, dois candidatos, repetição e tecla mantida. O objeto de teste mostra uma resposta observável simples, sem cadastrar pistas ou memórias.

### S01-DIA — NPC e diálogo básico

- Um NPC placeholder inicia diálogo linear com identificação do personagem e texto legível em português.
- E inicia a conversa; o mesmo pressionamento não avança a primeira fala.
- Novos pressionamentos de E avançam uma fala por vez; após a última, encerram o diálogo.
- Durante a conversa, movimento e novas interações com o mundo ficam bloqueados.
- Escape fecha o diálogo; encerramento normal ou por Escape restaura os controles.
- Textos ficam em dados de conteúdo separados do controlador. Conteúdo vazio falha de forma controlada, sem prender o jogador ou lançar exceção não tratada.

Aceite: concluir conversa, cancelá-la, reabri-la e tentar mover/interagir durante sua exibição. Testar também um conteúdo vazio. Os controles sempre retornam.

### S01-INTG — Cena integrada

- Uma cena `Foundation` em `Assets/Scenes/` reúne player, câmera, chão, obstáculos, NPC, objeto e interface.
- Placeholders permitem identificar personagens, limites e alvos; instruções visíveis informam WASD/setas, E e Escape no diálogo.
- Player, NPC e objeto reutilizável são prefabs com referências válidas.
- A cena pode ser aberta diretamente para o teste; recarregá-la reinicia o estado transitório.
- Console sem erros introduzidos pelo fluxo e nenhuma referência ausente nos componentes entregues.

Aceite: abrir a cena, executar todo o roteiro manual e repeti-lo após recarregar. SampleScene e assets de template permanecem preservados até decisão explícita de limpeza.

## Arquitetura proposta

- Player: lê intenção de movimento e executa física; aceita bloqueio de controle.
- Camera: acompanha alvo em atualização apropriada à apresentação.
- Interaction: detecta candidatos, escolhe alvo e despacha `IInteractable`.
- NPC: encaminha conteúdo ao controlador de diálogo.
- Dialogue: controla abertura, avanço e fechamento; coordena o bloqueio dos controles.
- UI: apresenta prompt e diálogo, sem decidir progressão narrativa.

Fluxo: entrada → movimento ou interação → NPC → sessão de diálogo → apresentação. Abrir a sessão bloqueia o controle do mundo; qualquer fechamento libera esse bloqueio. Referências são configuradas em prefab/cena; não é necessário GameManager global nesta entrega.

Conteúdo pode usar `DialogueData` como ScriptableObject. Índice da fala e estado de abertura pertencem à sessão em runtime, sem alterar o asset. Memórias, pistas, flags e progressão não são dependências do diálogo básico.

## Organização prevista

Documentação: `docs/product`, `docs/specs`, `docs/sprints`, `docs/decisions`.
Implementação futura: `Assets/Scripts/{Player,Camera,Interaction,NPC,Dialogue,UI}`, `Assets/Prefabs`, `Assets/ScriptableObjects/Dialogue` e `Assets/Tests/{EditMode,PlayMode}`.

Criar somente pastas utilizadas, pelo fluxo apropriado do Unity, preservando `.meta` e GUIDs. Esta preparação não cria cenas, prefabs, assemblies nem dependências de produto.

## Fora desta sprint

Memórias, pistas, associação de dono, transformação de mundo, flags narrativas, desbloqueios, troca de áreas, salvamento, menu principal, pause menu completo, animação final, áudio final, pixel perfect e suporte a controle/touch. Escape aqui cancela diálogo; o menu mencionado no documento permanece para uma spec futura.

## Validação e Definition of Done

Testes automatizados devem cobrir seleção de alvo, uma interação por acionamento, sequência/encerramento do diálogo e liberação dos controles. Testes de integração verificam física e componentes de cena. O roteiro manual cobre legibilidade, câmera e fluxo completo.

Cada requisito precisa de evidência associada no backlog: teste, resultado, ambiente e revisão testada quando houver commit. Nenhum item está aceito nesta preparação. A sprint estará concluída quando todos os critérios passarem, a cena estiver integrada, não houver referências quebradas ou erros introduzidos, e a entrega estiver versionada e revisada pela equipe.

## Registro de aprovação

O usuário aprovou a primeira spec em 2026-10-15 e solicitou o plano de implementação. A aprovação abrange alvo desktop/teclado para o protótipo, cena Foundation separada, diálogo linear com E e cancelamento por Escape, uso dos pacotes existentes e escopo restrito à fundação. Não aprova automaticamente o plano nem inicia a implementação. Duração, responsáveis e plataforma final deverão ser definidos antes dos compromissos correspondentes.
