# Cafeteria — animações ambientais no After

Data: 2026-11-17. Cena integrada, testes dirigidos aprovados e aceite visual final concedido pelo usuário. Branch: `codex/torre`. Commit, push e PR conjunto com a Torre autorizados em 2026-11-17; merge não solicitado.

## Resultado

`Assets/Scenes/Cafeteria.unity` mantém o layout atual e inicia em Before. Após recuperar Música com Dona Marta, ativa nove camadas: notas individuais, vapor da cafeteira, vapor da única xícara avulsa, rotação visual do disco e cinco instâncias de folhagem. A porta, pistas, diálogos, HUD, idles e áudio existentes foram preservados. O bloco legado de notas foi substituído, sem alterar `MemoryGate.openVisuals`.

O usuário aprovou a intensidade V2 de notas/vapor. Existe apenas uma xícara avulsa na montagem (`DeskTeacup`); não foi acrescentado mobiliário para criar uma segunda.

## Evidência real em Play Mode

- [Vitrola e notas](runtime-record-notes.gif).
- [Cafeteira](runtime-machine.gif).
- [Xícara](runtime-cup.gif).
- [Folhagem](runtime-foliage.gif).

As quatro vistas foram capturadas pela câmera do Unity durante o teste de recuperação, com o jogo avançando: **32 amostras em 4,9 segundos de tempo de jogo**, e todas as nove sequências com índices diferentes observados. [Tempos/frames](runtime-motion.json). Os GIFs seguem os intervalos medidos; são registros do jogo, não apenas uma montagem das folhas. As capturas vêm do teste que recupera o estado diretamente; a coleta/interação física completa foi exercida por outro teste dedicado, sem teletransporte. A UI de overlay não aparece nestas vistas focadas nos efeitos.

As prévias intermediárias V1/V2 permanecem locais, fora do conjunto do commit. Os quatro GIFs `runtime-*` acima são as evidências finais de Play Mode.

## Testes e preservação

- **27/27 EditMode:** sete testes do controlador e vinte da Torre.
- **16/16 PlayMode:** cinco da Cafeteria, quatro de `InvestigationFlowTests` e sete da Torre.
- Before/descoberta sem novos movimentos; recuperação, reload, troca de renderizadores e fontes estáticas; ciclo completo Partitura → Fotografia/Vitrola → Dona Marta → saída, com movimento e colisões reais; pistas coletadas permanecem ocultas.
- 768 células e tiles pintados pertencentes aos pares Before/After; nenhum script ausente nas cenas verificadas.
- **128 transforms e 30 colliders existentes comparados sem alterações.** Somente o transform do bloco legado de notas foi removido. [Comparação](layout-preservation.json).
- Fontes Before/After e `.meta` originais mantiveram seus hashes. ProjectSettings preserva as alterações preexistentes do usuário, sem novas mudanças desta tarefa.
- Os frames finais de Record/Vine preservam o RGBA original exato fora da região móvel. A raiz superior da planta e o pino do disco também são protegidos. [Verificação independente dos PNGs finais](region-preservation-final.json).

[Relatório consolidado com hash da cena e nomes dos testes](validation.json). [Instâncias, âncoras, fases, PPU e pivôs](sequences.json). [Proveniência PixelLab e decisões](generation-manifest.json).

## Produção e limites

O disco usa reflexos dos sulcos e uma marca no rótulo girando no plano elíptico; corneta, braço, móvel, renda e pino ficam imóveis. A folhagem usa uma onda de no máximo dois pixels nas cores das folhas; raízes, flores e pixels fora da região permitida são restaurados do original na importação.

O PixelLab recusou as poses nativas da folhagem por limite de 1024MB, então foi usada a transformação de pixels do VFX Workbench. Sua exportação normaliza o alfa quase opaco: `region-preservation.json` é o diagnóstico bruto anterior à correção. A importação pelo Unity recompôs os pixels protegidos exatos a partir dos originais; `region-preservation-final.json` confirma zero diferenças protegidas em todos os frames. O corte superior intermediário da vitrola foi recomposto com a metade inferior original, respeitando o limite de entrada de 512px sem reduzir o acabamento.

O usuário autorizou o envio de `Gramophone.png` ao PixelLab. Gerações, manifestos e candidatos selecionados estão neste diretório; URLs temporárias não são dependências de execução. Backups, helpers de geração/importação e builders de mapa ficam em `.superpowers/`, fora de `Assets` e do commit. A cena salva não depende deles.

Aceite visual final concedido e publicação do commit/PR autorizada pelo usuário em 2026-11-17. A suíte completa do projeto e build standalone não foram executados. O usuário dispensou reviews por subagentes; foram mantidos testes, evidências e seu próprio aceite.
