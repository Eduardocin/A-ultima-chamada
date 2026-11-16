# UI05 — HUD com várias memórias e a vitrola da Cafeteria

Status: aprovada pelo Marcos em 2026-11-06 ("Aprovo todas"), com as oito propostas da seção de decisões. Duas precisões surgiram na implementação e estão marcadas como "Precisão" abaixo; não mudam as decisões.
Fonte: tarefas S4-MA-04 ("MemoryPanel funcionando com mais de uma memória") e S4-MA-02 ("Música da vitrola entrando como nova camada ao recuperar a memória"), da página da Sprint 4 no Notion. O conteúdo vem do documento do Theo, "Última Chamada: Tasks da Sprint 3" (S3-TH-05). Base: [UI03](ui-03-s3.md), [UI04](ui-04-fluxo-v2.md) e [ADR-011](../decisions/ADR-011-pr8-conflict-resolution.md).

## Intenção e sucesso

A Cafeteria traz a segunda memória do jogo, a Música, da Dona Marta. Esta spec prepara o eixo de UI e áudio para ela **antes** de a cena existir, para a Sprint 4 não esperar por isso:

1. O HUD entende mais de uma memória. Na Cafeteria, ele mostra a investigação da Música e lembra que a Amizade já voltou.
2. A vitrola entra como uma nova camada de música quando a Música é recuperada, do mesmo jeito que a música da praça entra com a Amizade.

Sucesso: com dados de teste da Música, o HUD e a música se comportam como descrito abaixo em PlayMode. Quando a cena `Cafeteria` do Eduardo existir, basta ligar os componentes por script.

## Fatos verificados (branch `feature/ui-s4-fluxo-v2`, PR #11 aberto, 2026-11-06)

- **HUD:**
  - O `InvestigationHudView` mostra uma memória só: tem um campo `memory` e uma lista `clues`.
  - O texto vem de `Format(state, clues, memory, recoveredObjective)`: "Pistas n/N", uma linha `[x]` ou `[ ] ???` por pista, a linha "Memória: título — estado" e o objetivo.
  - A ADR-011 manteve esse HUD de checklist na V2 e na `PracaTeste`. O cartão de memória (`MemoryCardView`, UI01) continua no código, mas não está ligado a nenhuma das duas cenas.
- **Objetivos:**
  - `InvestigationObjective.Text` tem frases fixas da praça, como "explore a praça e procure fragmentos" e "atravesse o portão ao sul, rumo à Cafeteria".
  - Na V2, o `recoveredObjective` do HUD troca só a frase final ("atravesse o portão ao norte…").
  - O Theo pediu na S3-TH-03 o objetivo "Investigue a cafeteria", que nenhuma frase atual cobre.
- **Música:**
  - O `PlazaMusic` não depende da praça: recebe `state`, `memory`, uma faixa base opcional, a faixa recuperada e os dois ambientes.
  - Quando a memória volta (ou quando o vídeo dela acaba, com `MemoryPresentation`), ele faz um crossfade no lugar para a faixa recuperada.
  - Sem faixa base, a cena começa só com o ambiente.
  - O `AudioManager` tem um único canal de música, com crossfade entre duas fontes. A "camada" da UI03 é feita assim: a faixa recuperada é a base com a camada a mais, trocada sem perder a posição.
- **Memória da Música, no documento do Theo:**
  - ID `music`, título "Música", dona `dona_marta`.
  - Pistas obrigatórias, nessa ordem: `fragment_music`, `gramophone`, `cafe_photo`. Pista opcional: `table`.
  - Ao recuperar: "a vitrola toca, a luz esquenta e o caminho para a Torre abre".
  - O documento não fala em vídeo para essa memória.
- **Fora do meu eixo, nas tarefas da Sprint 4:**
  - Os assets `Memory_music` e `Clue_*` da Cafeteria são da Iasmin (S4-IA-01).
  - O estado entre cenas também é da Iasmin (S4-IA-02). Hoje cada cena começa com um `InvestigationState` novo, e a Cafeteria não sabe que a Amizade voltou.
  - A cena e os estados antes e depois da Cafeteria são do Eduardo (S4-ED-01 a 04).
- **Áudio provisório:** `AgentScripts/generate_placeholder_sfx.py` sintetiza os sons e as músicas provisórias, de forma determinística, sem assets de terceiros.

## Requisitos e critérios de aceite

### UI05-HUD — HUD com várias memórias (S4-MA-04)

- O `InvestigationHudView` passa a aceitar uma **lista de memórias**, cada uma com as suas pistas e as suas frases de objetivo (UI05-OBJ). A configuração atual de uma memória só continua valendo, para a V2 e a `PracaTeste` não mudarem.
- **Memória ativa:** é a primeira da lista que ainda não foi recuperada. O HUD mostra para ela o mesmo bloco de hoje: contagem, checklist, estado e objetivo.
- **Memórias já recuperadas:** aparecem acima, uma linha cada, por exemplo "Amizade — recuperada", sem checklist (decisão 2).
- **Lista inteira recuperada:** as anteriores ficam em uma linha e a última continua com o bloco completo, com o seu objetivo final. *Precisão:* o rascunho dizia "só as linhas de recuperadas", mas isso mudaria o HUD de hoje, que mostra o bloco completo com a Amizade recuperada, e contradiria o aceite de "mesma saída com uma memória só".
- **Pista opcional:** a `table` não entra no checklist nem na contagem, porque o checklist lista só as pistas obrigatórias (decisão 3).
- O HUD não guarda estado. Ele só lê o `InvestigationState` da cena. Se a Amizade aparece como recuperada na Cafeteria, é porque o estado veio da praça (S4-IA-02).

Aceite:
- **EditMode:** testes do `Format` com duas memórias:
  - nenhuma pista;
  - a primeira recuperada e a segunda parcial;
  - as duas recuperadas;
  - pista opcional encontrada sem mudar a contagem.
- **EditMode:** com uma memória só, a saída é a mesma de hoje, caractere por caractere.
- **PlayMode:** um rig com duas memórias de teste atualiza o HUD a cada pista e a cada recuperação.

### UI05-OBJ — Frases de objetivo por área

- Cada memória da lista do HUD pode ter as suas frases de objetivo. Proposta: a frase **antes da descoberta** (na Cafeteria, "Objetivo: investigue a cafeteria.") e a frase **depois de recuperada**, que é o `recoveredObjective` de hoje (na Cafeteria, algo como "Objetivo: siga o caminho até a Torre.").
- As frases do meio continuam vindo de `InvestigationObjective` ("continue procurando pistas", "descubra a quem pertence esta memória"), que valem para qualquer área.
- *Precisão:* a frase com todas as pistas ("Objetivo: mostre as pistas ao Caio.") cita o Caio. Cada memória pode ter também uma **frase de pronta**; na Cafeteria, "Objetivo: mostre as pistas à Dona Marta.". Sem ela, vale a frase do Caio.
- As frases ficam na configuração do HUD na cena, não no `MemoryData`, para não mexer nos assets da Iasmin (decisão 4).

Aceite: **EditMode:** as frases de antes da descoberta, de pronta e de depois da recuperação aparecem quando foram definidas. Sem elas, valem as frases de hoje.

### UI05-MUSIC — A vitrola como nova camada (S4-MA-02)

- **Sem componente novo:** a Cafeteria usa o próprio `PlazaMusic`, com a memória `music`. Ele já faz o que a tarefa pede, porque não depende da praça (decisão 5).
- **Antes da memória:** a Cafeteria começa sem música, só com o ambiente da casa quieta ("A casa anda quieta", na fala da Dona Marta) (decisão 6).
- **Ao recuperar a Música:** a faixa da vitrola entra em fade. Se a memória tiver vídeo, ela entra depois do vídeo, como na UI04.
- **Áudio provisório**, gerado pelo `generate_placeholder_sfx.py`:
  - `MUS_cafe_gramophone.wav`: melodia de vitrola, com chiado leve de disco, terminando a frase que a Dona Marta não completa;
  - `AMB_cafe.wav`: interior quieto (zumbido baixo, relógio);
  - `AMB_cafe_recovered.wav`: o mesmo interior, com chiado de disco por baixo.
  - O Theo ou o áudio final da Sprint 6 substituem esses arquivos mantendo os nomes.
- Fora desta spec: o som do caminho para a Torre (`TowerPathLocked`), que fica para quando o Eduardo fizer a S4-ED-04, provavelmente reutilizando o `GateSfx`.

Aceite:
- **PlayMode:** um rig com a memória `music` começa sem música e com `AMB_cafe`. Recuperar a memória faz entrar `MUS_cafe_gramophone` e `AMB_cafe_recovered`.
- **PlayMode:** com `MemoryPresentation` e um vídeo, a vitrola só entra depois do vídeo.
- **Playtest:** o Marcos ouve os três arquivos novos e aprova o placeholder.

### UI05-SETUP — Cabeamento pronto para a Cafeteria

- O `Ui04Setup` ganha o ponto de entrada `ConfigureCafeteria()`, para `Assets/Scenes/Cafeteria.unity`. As memórias são achadas pelo ID (`friendship` e `music`), e as pistas do HUD são as obrigatórias de cada uma. Ele aplica na cena da Cafeteria o mesmo cabeamento da praça: `AudioManager`, `PlazaMusic`, `InvestigationSfx`, passos, clique, `PauseMenu`, `SceneFader`, `VideoCanvas` e o HUD com as duas memórias.
- Ele só roda quando a cena `Cafeteria` e os assets da Iasmin existirem. Até lá fica escrito, verificado por um teste de autoria numa cópia temporária da V2, que faz o papel da Cafeteria e é apagada no fim.

Aceite: o script recusa, com erro claro no Console, uma cena sem `InvestigationState` ou sem os assets da memória, em vez de criar objetos pela metade.

## Decisões para o Marcos

1. **Escopo.** Esta spec cobre S4-MA-04 e S4-MA-02, mais o cabeamento pronto (UI05-SETUP). A S4-MA-05 (caminho Praça → Cafeteria no build) fica para quando a cena existir. Proposta: aprovar assim.
2. **Formato do HUD.** Proposta: memória ativa com checklist; recuperadas resumidas numa linha. Alternativa: mostrar só a memória da área, sem lembrar das anteriores.
3. **Pista opcional.** Proposta: a `table` fica fora do checklist e da contagem, como "só enriquece a cena" no documento do Theo.
4. **Onde ficam as frases de objetivo.** Proposta: na configuração do HUD em cada cena. Alternativa: um campo novo no `MemoryData`, que é asset da Iasmin e exigiria combinar com ela.
5. **A vitrola reaproveita o `PlazaMusic`.** Proposta: sim, sem componente novo. O nome fica como está por enquanto; renomear para algo como `MemoryMusic` muda GUIDs e cenas e pode ficar para a refatoração da Iasmin.
6. **O que toca antes da vitrola.** Proposta: silêncio, só o ambiente; a música da praça termina no fade da porta. Alternativa: a música da praça recuperada continua baixinha na Cafeteria e a vitrola entra por cima.
7. **Vídeo da memória da Música.** O documento do Theo não fala em vídeo. Proposta: o cabeamento aceita um vídeo opcional, como na praça, e funciona sem ele. Perguntar ao Theo.
8. **Branch.** Proposta: `feature/ui-s4-memorias`, a partir da `feature/ui-s4-fluxo-v2`, porque depende do `MemoryPresentation` e do `SceneFader` do PR #11. Se o PR #11 for mergeado antes, a branch é rebaseada na `development`.

## Dependências e perguntas abertas

- **Iasmin:** os assets `Memory_music` e `Clue_*` (S4-IA-01) e o estado entre cenas (S4-IA-02). Até lá, os testes usam dados criados no próprio teste.
- **Eduardo:** a cena `Cafeteria` no Build Settings (S4-ED-01) e o bloqueio do caminho para a Torre (S4-ED-04).
- **Theo:** vídeo da memória da Música (decisão 7) e a frase de objetivo depois da recuperação.
- **Fernanda:** a S3-FE-04 (passagem para a Cafeteria com troca de cena) já está feita pelo `SceneExit` do PR #11, então ela não precisa refazer.
