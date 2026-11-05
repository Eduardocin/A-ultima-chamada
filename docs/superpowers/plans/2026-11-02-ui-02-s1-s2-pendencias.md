# UI02 — Pendências de S1/S2: plano de implementação

**Spec:** [UI02](../../specs/ui-02-s1-s2-pendencias.md). Branch `feature/ui-s1-s2-pendencias`, commits locais.

**Execução:** em sequência, nesta sessão, com TDD nas partes de código e uma revisão final da branch.

## Tarefa 1 — UI02-PR
- Criar `docs/process/git-e-prs.md` e `.github/pull_request_template.md`, com o conteúdo da spec.
- Verificação: a próxima abertura de PR no GitHub mostra o template.

## Tarefa 2 — UI02-TYPE
- `Assets/Scripts/UI/DialogueReveal.cs`: classe pura com `static int VisibleCharacters(int total, float elapsed, float charactersPerSecond)`, que devolve um valor entre 0 e `total`.
- `DialogueController`: nova propriedade `public System.Func<bool> TryCompletePresentation { get; set; }`. O `Advance()` chama essa função primeiro e retorna sem avançar se ela devolver `true`.
- `DialogueView`:
  - campo `charactersPerSecond` com padrão 40;
  - `ShowLine` zera o tempo e começa a revelar com `maxVisibleCharacters`; o `Update` avança em tempo não escalado;
  - `IsRevealing` diz se a fala ainda está aparecendo e `CompleteReveal()` mostra a fala inteira;
  - a view se registra em `TryCompletePresentation` no `OnEnable` e sai no `OnDisable`.
- Testes:
  - EditMode `DialogueRevealTests`: 0 em t=0, proporcional ao tempo, limitado ao total, velocidade 0 mostra tudo;
  - PlayMode `DialogueRevealPresentationTests`, usando `DialogueTestScene`: revela aos poucos; o primeiro `Advance` só completa; o segundo avança; `Close` funciona durante a revelação.

## Tarefa 3 — UI02-SFX
- `AgentScripts/generate_placeholder_sfx.py`: síntese em Python puro (`wave` e `math`) gerando três WAV mono de 44,1 kHz em `Assets/Audio/SFX/`.
- `Assets/Scripts/Audio/InvestigationSfx.cs`:
  - campos `state`, `source`, `clueClip`, `memoryFoundClip`, `memoryRecoveredClip` e `volume`;
  - `Configure(...)`;
  - assina os três eventos do estado e toca com `PlayOneShot`;
  - `LastPlayed` e `PlayCount` expõem o que tocou, para teste.
- PlayMode `InvestigationSfxTests`: cada evento toca o clipe certo; pista repetida não toca; desabilitado não toca.
- `AgentScripts/AudioSetup.cs` (`BuildScene`): cria `InvestigationSfx` na `PracaTeste`.

## Tarefa 4 — UI02-BUILD
- `AgentScripts/BuildSetup.cs`:
  - `Configure()`: só a `PracaTeste` no Build Settings e `productName` "Última Chamada";
  - `BuildMac()`: `Builds/macOS/UltimaChamada.app`, universal;
  - `BuildWindows()`: `Builds/Windows/UltimaChamada.exe`.
- Executar com `-executeMethod` a partir de uma cópia temporária em `Assets/Editor/_AgentTemp`.
- Verificação: abrir o `.app` e conferir o `Player.log`, sem erro e com a cena carregada.

## Tarefa 5 — Encerramento
- Regressão completa: EditMode e PlayMode com o Editor em foco.
- Registrar `docs/sprints/ui-02-progress.md`.
- Revisão final por subagente.
