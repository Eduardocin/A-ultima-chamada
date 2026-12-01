# Evidência — retorno, transparência e HUD da Torre (2026-12-01)

- **S06-RETURN:** Unity 6000.5.9f1 em Play Mode. A interação Voltar à Praça foi selecionada via PlayerInteraction e ativada antes e depois de memory_tower; em ambos os casos a cena de destino foi PlazaTerrainV2Prototype e o jogador chegou em (0, -21.1), fora do trigger do portão. O estado preservou 9 pistas e, após a recuperação, as memórias friendship, music e memory_tower.
- **S06-HUD:** em Play Mode, com as duas memórias anteriores recuperadas e as 3 pistas da Torre, o texto completo exigiu 240.8 px; o painel cresceu para 269 px e o texto teve 241 px disponíveis. No estado após recuperar memory_tower, o mesmo painel exibiu o status completo.
- **S06-ART:** edição de alfa apenas em lacunas de fundo branco identificadas visualmente em InvestigationBoardDesk Before, WideBookcaseWithLadder Before/After, TowerBanner Before/After e BrassTelescope Before/After. Prévia composta sobre fundo roxo confirmou transparência entre ramos, escada, suporte do estandarte e tripé. Após a revisão visual, a limpeza também alcançou o fundo na ampulheta de CartographyTable Before/After, as bordas das teias de TallArchedBookcase Before, a teia de CornerFlowerPlanter Before e as pequenas áreas residuais do tripé e da mira superior de BrassTelescope Before/After. Contornos, flores e papel foram preservados. InvestigationBoardDesk After permaneceu sem edição, pois os pixels claros identificados são flores. Dimensões e .meta não foram alterados.
- **Console:** compilação concluída, 0 erros no Editor após os testes. Captura de jogo confirmou composição dos objetos no estado After; a captura do comando de câmera não inclui o HUD em overlay, então a verificação do texto usou a medição de TMP em Play Mode.

Limite: a viagem física pela saída para Ending não foi percorrida neste teste; o trigger e o gate existentes não foram alterados.

Revisão adicional: as prévias do topo do telescópio em Before e After foram compostas sobre fundo roxo e a cena Before foi capturada novamente em Play Mode; não resta o recorte branco junto à mira. Console: 0 erros.

## Alcance da pista e colisão do suporte

- **S06-CLUE-REACH:** em Play Mode, com o jogador em (9.15, -7.25) voltado ao norte, diante do limite físico de InvestigationBoardDesk, o alvo ClueFramedPhotos passou a aparecer. A interação Examinar foi acionada e a contagem de pistas passou de 0 para 1. O alvo permaneceu acessível pela traseira. A correção incluiu um InteractionPoint filho do Player e a extensão do trigger da pista para a borda frontal da mesa.
- **S06-COLL-CASE:** BoxCollider2D da base de StarryScrollCase alinhado a centro (-10.42, -2.90), extents (0.65, 0.22). CapsuleCast 2D do jogador a partir da frente atingiu a base a 0.38 unidade; a mesma varredura sobre o livro aberto, à direita, não atingiu o suporte. O corredor diante da mesa foi inspecionado contra os demais colliders.
- Unity 6000.5.9f1; compilação concluída e Console com 0 erros ao final. Play Mode encerrado.
