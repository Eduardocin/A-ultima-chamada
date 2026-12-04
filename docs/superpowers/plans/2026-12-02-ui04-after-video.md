# UI04-AFTER — aplicação visual após o vídeo

Status: execução aprovada pela solicitação de 2026-12-02. Requisito: [UI04-AFTER](../../specs/ui-04-fluxo-v2.md).

1. Em `InvestigationState`, distinguir memória recuperada de apresentação pendente, sem alterar o progresso persistido em `SceneTravelSession`. `MemoryPresentation` registra o vídeo antes da recuperação e conclui a apresentação no callback de término.
2. Atualizar apenas consumidores visuais para consultar a apresentação: praça, Cafeteria, Torre, borboletas, sprites, portões e paleta. O HUD e o diálogo mantêm o estado narrativo.
3. Estender `Ui04SceneTests.V2RecoveryWaitsForTheVideoThenRewards` com asserções Before durante diálogo e vídeo, After após pulo; verificar caso sem vídeo e retorno já recuperado em testes dirigidos. Rodar Play Mode e conferir Console; registrar limitações se o Editor não estiver disponível.

## Verificação (2026-12-02)

- Unity Editor 6000.5.9f1 conectado via Pipeline. PlayMode: `Ui04SceneTests.V2RecoveryWaitsForTheVideoThenRewards` 1/1, `Ui14MemoryVideoTests` 2/2, `MemoryPresentationTests` 4/4, `Ui12GateTests` 1/1. Os testes da Praça, Cafeteria e Torre conferem pares reais de sprites Before/After durante e após o vídeo; os testes de apresentação cobrem ausência de vídeo e memória já recuperada.
- `git diff --check` sem erros. Não houve build standalone nem playtest manual completo. Ao final, o Console reportou 0 erros de compilação e 0 erros ativos; o histórico inclui duas chamadas inválidas feitas à Pipeline durante a inspeção. A tentativa intermediária de iniciar a suíte UI14 perdeu a conexão, sem iniciar o teste; após confirmar Editor pronto, a execução passou.
- Arquivos locais preexistentes, inclusive a cena da Praça, pacotes, ProjectSettings e evidências, não foram incluídos nesta alteração. Nenhum commit ou push.
