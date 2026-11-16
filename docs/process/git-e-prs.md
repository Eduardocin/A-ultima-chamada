# Git, branches e Pull Requests

Como a equipe de Última Chamada trabalha no repositório. Responsável: Marcos (UI / Áudio / Integração). Fonte: controle interno de tasks do GDD (regras dos cinco eixos) e [UI02-PR](../specs/ui-02-s1-s2-pendencias.md).

## Branches

| Branch | Para quê |
| --- | --- |
| `main` | Versões entregues. Só recebe merge de `development` em marcos combinados, com tag de versão. |
| `development` | Integração da equipe. Todo PR aponta para cá. |
| `feature/<eixo>-<tema>` | Trabalho de uma pessoa, por exemplo `feature/ui-memory-panel` ou `feature/narrativa-sprint-02`. |
| `codex/<tema>` | Trabalho feito por agente de IA, revisado por quem o pediu. |

Uma branch por tarefa. Antes de abrir o PR, traga a `development` para a sua branch e resolva os conflitos do seu lado.

## Ritmo da semana

- **Segunda a quarta:** cada pessoa trabalha na própria branch.
- **Quarta:** revisão de carga; tarefas atrasadas são redistribuídas.
- **Quinta:** o Marcos integra na `development` os PRs prontos.
- **Sexta:** build de teste a partir da `development`.

## Regras de PR

1. **Um PR por tarefa,** com o ID dela no título, por exemplo `S2-FE-01: coleta do fragmento de memória`.
2. **O PR aponta para `development`.**
3. **Spec antes de código,** conforme o `AGENTS.md`. O PR cita a spec e os requisitos atendidos.
4. **Assets vão sempre com o `.meta`.** Não mova nem renomeie arquivos fora do Unity, para não perder GUIDs.
5. **Cenas, prefabs e assets serializados** são editados pelo Unity ou por scripts de autoria em `AgentScripts/`, nunca à mão.
6. **Respeite o dono de cada pasta e cena** (tabela abaixo). Se precisar mexer no eixo de outra pessoa, avise no PR, numa seção própria para ela.
7. **Rode os testes** EditMode e PlayMode antes de pedir revisão. Os testes de teclado só passam com a janela do Unity em foco.
8. **Não versione** `Library/`, `Temp/`, `Logs/`, `UserSettings/` nem `Builds/`.
9. **Quem mescla é o Marcos,** na integração de quinta, depois de jogar a mudança no Editor ou de receber o "Approve" de outra pessoa.

## Donos de pastas e cenas

| Eixo | Pastas e cenas |
| --- | --- |
| Gameplay (Fernanda) | `Scripts/Player`, `Scripts/Interaction`, `Prefabs/Player` |
| Narrativa (Theo) | `ScriptableObjects/Dialogues` e `Characters`, textos das pistas e memórias, planilha de IDs |
| Mundo (Eduardo) | `Scenes` (Plaza, Cafe, Tower, Ending), `Art/Environment`, `Prefabs/World` |
| Sistemas (Iasmin) | `Scripts/Memory`, `Investigation`, `Progression`, `NPC`, `ScriptableObjects/Memories` |
| UI / Áudio / Integração (Marcos) | `Scripts/UI`, `Scripts/Audio`, `Prefabs/UI`, `Audio`, cena MainMenu, branch `development` |

## Convenção de nomes

- **Código:** segue o [`AGENTS.md`](../../AGENTS.md). C# e identificadores em inglês, namespace raiz `UltimaChamada`, classes e arquivos em PascalCase, pastas por responsabilidade.
- **Assets de conteúdo:**

| Tipo | Prefixo | Exemplo |
| --- | --- | --- |
| Pista (`ClueData`) | `Clue_` | `Clue_photo` |
| Memória (`MemoryData`) | `Memory_` | `Memory_friendship` |
| Diálogo (`DialogueData`) | `<Personagem><Estado>` | `CaioReady` |
| Efeito sonoro | `SFX_` | `SFX_clue` |
| Música | `MUS_` | `MUS_plaza` |
| Sprite de item com estado | `<Item>_<Estado>` | `Fonte_Restaurada` |

- **Commits:** prefixo convencional, como `feat:`, `fix:`, `docs:` ou `chore:`, seguido do eixo ou da tarefa entre parênteses quando ajudar. Exemplo: `feat(ui01): ...`.

## Checklist do PR

O checklist aparece sozinho ao abrir um PR (`.github/pull_request_template.md`). Ele segue a Definition of Done do GDD: a tarefa só está pronta quando funciona no jogo, está integrada e testada, não quebra outra funcionalidade, não gera softlock, tem assets e referências corretos e está versionada.
