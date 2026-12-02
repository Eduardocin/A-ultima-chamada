# Portões restaurados da praça

Status: aprovado pela solicitação de 30/11/2026 para criar versões After dos portões aberto e fechado, usando a imagem enviada como referência visual do fechado.

## Requisitos

- GATE-AF-01: manter a arte Before e importar variantes After fechada e aberta com o mesmo apoio e largura do portão da cena. Pedra clara, ferro escuro, hera verde e flores rosadas seguem a referência.
- GATE-AF-02: depois de recuperar Amizade, o portão norte aparece aberto em After e o portão inferior permanece fechado em After até sua própria memória; ao abrir o inferior, ele usa o aberto After.
- GATE-AF-03: a colisão continua ativa apenas quando cada portão está fechado. Os visuais abertos antigos não aparecem sobre os novos.

## Integração

Os dois componentes MemoryGate da cena PlazaTerrainV2Prototype referenciam Memory_friendship como memória de transformação. As artes têm 1396×1127 pixels, transparência, filtro Point, sem compressão ou mipmaps, pivô (0,5; 0,08) e PPU proporcional ao sprite Before de 239×193 pixels a 110 PPU. Nenhum collider, posição ou rota foi alterado.

## Verificação em 30/11/2026

Recompilação do Editor: concluída sem erros. Em Play Mode, a cena avançou até o frame 144 e a inspeção dos três estados retornou:

| Memórias recuperadas | Norte | Inferior | Bloqueio |
| --- | --- | --- | --- |
| Nenhuma | Before fechado | Before fechado | Ambos ativos |
| Amizade | After aberto | After fechado | Só o inferior ativo |
| Amizade e memória da Torre | After aberto | After aberto | Ambos desativados |

Os visuais abertos antigos permaneceram inativos no After. O Console não registrou erros novos desde o cursor 390. Houve um aviso do pacote Unity AI sobre acesso à API da conta, sem relação com os portões. A composição visual foi inspecionada na Game View com a praça inteira em After. Capturas: [norte aberto](../evidence/plaza-gate-after/plaza-gate-after-north.png), [inferior fechado](../evidence/plaza-gate-after/plaza-gate-after-south.png) e [inferior aberto](../evidence/plaza-gate-after/plaza-gate-after-south-open.png). O percurso físico completo de passagem não foi inspecionado nesta verificação.

## Correção de alinhamento — 30/11/2026

- GATE-AF-01: os dois imports After guardavam `spritePivot` (0,5; 0,08), mas `alignment=Center` fazia o Unity ignorar esse valor. O Editor aplicou `SpriteAlignment.Custom` aos dois sprites, preservando os GUIDs, PPU, posições e colliders.
- Antes: o pivô efetivo era (698; 563,5) pixels, com centro dos bounds no y do objeto. Depois: (698; 90,16) pixels, com centro em y + 0,74 unidade, igual ao sprite Before.
- Em Play Mode, Amizade recuperada exibiu o portão norte aberto After e o inferior fechado After. Os bounds ficaram alinhados aos respectivos Before; o bloqueio estava desativado no norte e ativo no inferior. Capturas de conferência: [inferior fechado](../evidence/plaza-gate-after/gate-aligned-south.png) e [norte aberto](../evidence/plaza-gate-after/gate-aligned-north.png).
- O Console terminou com zero erros e compilação íntegra. A execução anterior tinha um `IndexOutOfRangeException` em `EliasWalkAnimator.Present`, fora deste ajuste. O percurso físico completo não foi refeito.
