# UI04 — retomada e validação visual

Validação em 2026-11-23 na branch `codex/torre`, sobre o commit `f96f318`. A verificação preservou o código, as cenas, o prefab e as configurações globais.

## Evidências

Quatro cenas salvas foram carregadas em Play Mode: Cafeteria, Tower, PlazaTerrainV2Prototype e PracaTeste. Para cada cena existem capturas `*-before.png`, `*-after.png`, `*-journal-before.png` e `*-journal-after.png`.

Confirmado nas quatro: tema lavanda Before e dourado After; contador 0/3 → 1/3; M abre o quadro e bloqueia os controles; Esc fecha sem acionar pausa e restaura os estados anteriores dos controles; nenhum painel legado ativo nas raízes verificadas. Frames e tempo avançaram. A recuperação foi aplicada diretamente ao estado para comparar a apresentação; a interação narrativa física foi coberta pelos testes de regressão separados.

As capturas offscreen têm 1920×1080. Apenas em runtime, os Canvas Overlay foram apresentados pela câmera com sorting alto para manter a UI acima dos sprites, equivalente à ordem do Overlay original. O batch reporta Screen 640×480; estas são capturas do render target, não capturas da janela Game nem prova de outras resoluções. Nenhuma adaptação de captura foi salva nos mapas.

## Testes desta retomada

A rodada antes do commit passou **10/10 EditMode e 34/34 PlayMode**. Incluiu os testes da UI04, da Torre, da Cafeteria e do fluxo de investigação.

- EditMode `Ui04LogicTests`: **10/10 passaram**.
- PlayMode dedicado `Ui04PresentationTests` + `MemoryJournalTests`: **18/18 passaram**.
- Rodada ampliada: 72/74 passaram inicialmente. Um teste temporário de captura falhou por input ad hoc e depois passou com o mesmo InputTestFixture do projeto; a captura final passou nas quatro cenas.
- A falha restante é **de ambiente**: `InteractionPresentationTests.PromptTracksAvailability` usa `WaitForEndOfFrame`, que não é executado em batch. O teste original foi preservado; falta executá-lo em Editor com janela. Não declarar a rodada ampliada como 100% aprovada.

[Relatório com hashes, contagens e verificações por cena](verification.json). [Checks visuais](visual-checks.json).

A ferramenta temporária de captura foi arquivada em `.superpowers/ui04-resume-20261123/`, fora de Assets. As fontes/cenas/configurações comparadas permaneceram byte a byte iguais durante a verificação. Alterações preexistentes de ProjectSettings e outros trabalhos ficam fora de qualquer commit da UI04.

O usuário aprovou as capturas da UI04 e autorizou o commit e o PR conjunto com Torre e Cafeteria. O teste legado ainda precisa de uma execução no Editor com janela.
