# UI02 — Pendências de S1 e S2 do eixo UI / Áudio / Integração

Status: aprovada pelo Marcos em 2026-11-02 ("Aprovo, pode seguir").
Fonte: controle interno de tasks do GDD, tarefas S1-MA-01, S1-MA-02, S1-MA-03, S1-MA-06, S2-MA-03 e S2-MA-05. As demais tarefas de S1 e S2 do eixo já foram entregues (DialogueController, prompt, cartão de memória da [UI01](ui-01-memory-card.md)).

## Intenção e sucesso

Fechar o que ficou aberto das duas primeiras sprints antes da S3. São quatro coisas:
- a equipe tem regras de branch e PR escritas e um checklist que aparece sozinho em todo PR;
- o diálogo mostra o texto aos poucos, como pede o GDD;
- descobrir pistas e memórias tem som provisório;
- existe um primeiro build jogável para macOS e Windows.

## Requisitos e critérios de aceite

### UI02-PR — Regras de Git e checklist de PR (S1-MA-01, S1-MA-02)

- `docs/process/git-e-prs.md` descreve:
  - **Branches:** `main` (entregas), `development` (integração), `feature/<eixo>-<tema>` para pessoas e `codex/<tema>` para agentes.
  - **Fluxo:** PR sempre para `development`. O Marcos integra na quinta e gera o build na sexta, como no controle interno.
  - **Regras de PR:** um PR por tarefa, com o ID da tarefa no título (por exemplo `S2-FE-01`). Assets vão com o `.meta`. Ninguém edita YAML de cena à mão. Cada pasta e cada cena tem um dono, conforme a tabela de eixos do controle interno.
  - **Convenção de nomes:** remete ao `AGENTS.md` e acrescenta prefixos para assets (`Clue_`, `Memory_`, `SFX_`, `MUS_`).
- `.github/pull_request_template.md` traz o checklist da Definition of Done do GDD:
  - funciona no jogo;
  - está integrado e testado;
  - não quebra outra funcionalidade;
  - não cria softlock;
  - assets e referências corretos;
  - evidências registradas;
  - eixos afetados avisados.

Aceite: os dois arquivos existem, e o template aparece ao abrir o próximo PR no GitHub.

### UI02-TYPE — Texto do diálogo aparecendo aos poucos (S1-MA-03)

- A `DialogueView` revela a fala a `charactersPerSecond` caracteres por segundo, com padrão 40, tempo não escalado e valor configurável. Usa `maxVisibleCharacters` do TMP, então tags de rich text não quebram.
- **E** durante a revelação completa a fala e não avança. **E** com a fala completa avança, como hoje.
- **Esc** continua fechando o diálogo.
- A nova fala sempre começa a revelar do início.
- O avanço continua passando pelo `FoundationInputRouter`, que não é alterado. O `DialogueController` ganha um ponto de consulta: antes de avançar, ele pergunta à view se ela ainda está revelando e, se estiver, apenas completa.

Aceite:
- **EditMode:** cálculo de caracteres visíveis por tempo.
- **PlayMode:** revela aos poucos; E completa; o E seguinte avança; Esc fecha; os testes atuais de diálogo continuam verdes.

### UI02-SFX — Som provisório de pista e memória (S2-MA-03)

- Três sons provisórios em `Assets/Audio/SFX/`, gerados por síntese simples, o que dispensa licença:
  - `SFX_clue.wav`: pista descoberta;
  - `SFX_memory_found.wav`: memória descoberta;
  - `SFX_memory_recovered.wav`: memória recuperada.
- O componente `InvestigationSfx`, em `Assets/Scripts/Audio`, ouve os eventos do `InvestigationState` e toca o som correspondente uma vez, em um `AudioSource` próprio, com volume serializado.
- A notificação de S04-FEED não muda.
- Ligado na `PracaTeste` por script de autoria.

Aceite:
- **PlayMode:** cada evento toca o clipe certo uma vez, e descobrir a mesma pista de novo não toca nada.
- **Playtest:** o som é audível na praça.

### UI02-BUILD — Primeiro build de teste (S1-MA-06, S2-MA-05)

- No Build Settings, a `PracaTeste` vira a cena 0 e a `SampleScene` sai da lista. A `Foundation` fica fora, porque é cena de referência.
- O `productName` passa a ser "Última Chamada".
- Builds para **macOS** (Apple Silicon e Intel) e **Windows x64** em `Builds/`, pasta que já está no `.gitignore`. O build não é versionado.
- O build de macOS é aberto aqui e o log do player é conferido: não pode haver erro e a cena precisa carregar.

Aceite: os dois builds gerados sem erro e o build de macOS iniciando na praça. A distribuição para o grupo, por Drive ou outro meio, é decisão do Marcos.

## Fora desta spec

- Itens da S3: menu de pausa, música da praça, AudioManager com crossfade e playtest externo.
- Sons finais (Sprint 6).
- Integração dos PRs abertos #6, #7 e #8, que acontece na quinta, à parte.
