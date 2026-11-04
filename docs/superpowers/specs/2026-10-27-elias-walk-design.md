# Elias — correção das poses de caminhada

2026-10-27. Usuário escolheu «Corrigir as poses da caminhada mantendo o desenho do Elias» e confirmou «sim». Prévia de poses autorizada dentro das20gerações reservadas ao personagem. Integração final/código de animação aguardam revisão das amostras e aceite desta spec; não importar uma branch inteira.

## Diagnóstico verificado

Sprites encontrados em `origin/codex/sprint-02`(7cb6291) e `origin/development`, não na main atual. `Elias.png` é LFS, oidabaf1cebc050f011503b99d4eb554b2a17af18001fcd98bc0df802f3b340d3f8,1254×1254,16quadros. Cópia para análise materializada pelo cacheLFS local; nenhuma arte importada emAssets.

O `SpriteWalkAnimator` original espelha um único passo nas vistas frente/costas para alternar pernas, invertendo também roupa/cabelo/cachecol. A meta mantém grade313×313 com pivô igual, embora os personagens deslizem horizontalmente entre células: noDown, centros do alpha≥128 variam236→187→139→80px. Há contaminação da linha vizinha em alguns recortes. A branch já traz `sprite_rects.json` com recortes reais; sua existência não significa aplicação da meta. A meta do outro worktree também conserva a grade.

## Abordagens

- Ajustar somente ordem/ritmo/pivôs: reduz saltos, mas preserva poses sem alternância correta.
- **Escolhida:** conservar desenho e produzir caminhada com passos opostos reais, além de corrigir recortes/apoios. Reusar idle nas quatro direções e não espelhar o personagem para fabricar a outra passada.

## Critérios propostos

- **ELIAS-01:** aparência e identidade do Elias preservadas: cabelo, casaco, cachecol, paleta e proporções; quatro direções(Down/Left/Right/Up), sem rotação inesperada ou inversão de acessórios.
- **ELIAS-02:** ciclo no lugar com ambas as pernas alternando contato/passagem e braços em oposição; transição de fim/início sem salto, sem escorregar no canvas, sem membros duplicados ou cortes. Produzir primeiro uma direção representativa; ampliar só se aprovada tecnicamente na prévia.
- **ELIAS-03:** recortes reais e alinhamento dos pés/corpo consistentes, transparência limpa e sem fragmentos vizinhos. Preservar os PNGs/metas de origem. Preparar referências por crop literal/padding, sem reamostrar desenho.
- **ELIAS-04:** prévia animada comparativa antes de integração; nova arte não é aprovada por contagem de frames ou pelo sucesso do job. Mostrar ciclo normal e lento para avaliar passos/loop. Manter rejeitados e débitos no ledger; não corrigir poses ruins só acelerando reprodução.
- **ELIAS-05:** até20gerações desta fase, inicialmente1por direção de8frames com `animate_image_pixminimax` em256×256, custo1 confirmado pelo schemaMCP. Sem enhance_prompt(+0,05), sem modoPro ou créditos pagos. Saldo inicial37:17paraobjetos e20personagem. Registrar/reservar antes de jobs; não repetir submissão incerta. Não há obrigação de gastar20.
- **ELIAS-06:** integração posterior apenas na V2, sem alterar velocidade/colisões/controles/câmera/cenário e sem regressões em mapas antigos. Estado parado conserva última direção, sem espelhamento de corpo; playback proporcional ao deslocamento será especificado no plano após aceitar a arte. Editar imports/prefabs/cenas só pelo Editor, preservarGUIDs e trabalho local. Sem commit/push/merge.

## Situação desta rodada

As referências256×256 estão em `docs/evidence/elias-walk-review`, com proveniência/crops. Testar primeiroDown usando o idle já existente e um ciclo de8frames; depois revisar fidelidade e pose. A cena de praça continua concluída/salvaBefore. Esta rodada é seleção/revisão de arte; não implementa controlador ou faz integração ainda.


## Seleção de método — ensaios

CHAR001/MiniMax,1geração, produziu9frames(input+8gerados), mas foi rejeitada por rastros no contorno, fragmentos soltos e deriva de detalhes. Não ampliar essa configuração às outrasdireções. CHAR002 usa esqueletoV3 com8poses opostas e referência manual de18articulações; custo3 confirmado noMCP(4–14frames). A política continua até20gerações no total, contando rejeitadas; saldo conservador16após as duasamostras. Não foi usado endpointREST de estimativa nem alterado o desenho de origem. A mudança de método é um ensaio dentro da opção artística escolhida, não aceite da amostra.


## Correção de abordagem pelo usuário

O usuário pediu o fluxo simples: uma imagem inicial e geração do ciclo inteiro. Abandonar o esqueleto manual; CHAR002 também foi rejeitada pelos fragmentos de contorno. CHAR003 usa `animate_image` diretamente com a referênciaDown e instrução curta de caminhada completa; sem poses à mão ou framefinalforçado. São4fasesgeradas+entrada por192×256, custo3 confirmado. A dimensão menor remove somente padding lateral transparente, sem rescalar a arte. A quantidade de fases é parâmetro do ensaio, não aceite da qualidade. A reserva continua20com rejeitadas incluídas:7utilizadas/reservadas nesta altura.


CHAR003 concluída: amostra direta limpa, duas pernas alternadas; leve variação de cabelo/rosto em relação à entrada. Prévia humana solicitada antes de expandir para as3direções restantes. Uso confirmado7/20personagem,13disponíveis; saldo total30e17paraobjetosintactos. O loop mostra os4framesgerados, sem repetir oechoindex0 como frame de caminhada.


Usuário aprovou a aparência/movimento da CHAR003 («Esta boa») e a expansão pelo mesmo método para laterais/costas. Gerar as outras3direções, custo3cada confirmado na amostra idêntica192×256/4frames. A integração permanece posterior à revisão do conjunto.

## Integração aprovada

Usuário aprovou o conjunto e autorizou a integração nesta sessão: «Pode por no mapa». A execução segue diretamente com plano e validação na V2, sem nova pausa de aprovação do plano.

As quatro direções foram geradas e inspecionadas. Prévias completas: `docs/evidence/elias-walk-review/four-directions.gif` e `four-directions-slow.gif`. Fonte: CHAR-003/Down, CHAR-004/Left, CHAR-005/Right e CHAR-006/Up, todos por animate_image direto, custo confirmado de 3 por direção. O método inicial descrito em ELIAS-05 é histórico; o limite de 20 continua vigente. Uso final 16/20 incluindo rejeitadas, restam 4; saldo MCP 21 com 17 reservadas aos objetos. Não gerar mais imagens nesta integração.

O aceite abrange o conjunto e estes comportamentos, com os detalhes técnicos abaixo propostos pelo agente:

- **ELIAS-01/02:** quatro sprites de caminhada por direção, na ordem nativa 1–4, sem flipX nem flipY. Pequenas variações de traço/cabelo entre vistas são apresentadas na prévia; a variação frontal já foi aceita. O estado inicial olha para frente.
- **ELIAS-03:** novos PNGs derivados em pasta própria do Elias, sem alterar a prancha original ou suas metas. Referências de entrada por direção servem de idle. Import pelo Editor, filtro Point, transparência, sem compressão com perda; escala inicial 256 pixels/unidade (personagem com aproximadamente uma unidade de altura), pivô nos pés com alinhamento do corpo. Conferir a troca idle/caminhada no Editor, pois o desenho gerado varia levemente da referência.
- **ELIAS-04:** o aceite atual é artístico; a integração ainda exige observação em Play Mode na V2, com movimento nas quatro direções, diagonais, paradas, retomadas e contato com obstáculos. Mostrar captura animada em contexto. Não declarar validado no Unity só com estes GIFs.
- **ELIAS-06:** apresentação acoplada às referências explícitas do Rigidbody2D e SpriteRenderer existentes, sem mover o personagem ou modificar a entrada. Animação acompanha o deslocamento real: equivalente a 8 quadros/s na velocidade atual de 5 unidades/s, reduzindo com o deslocamento e parando em idle ao cessar movimento. Ao parar, mantém a última direção. Diagonais usam o eixo predominante; empate conserva o eixo anterior para evitar oscilação. Sem root motion.
- **ELIAS-06:** aplicar somente ao player existente na `Assets/Scenes/PlazaTerrainV2Prototype.unity`, preservando suas referências de câmera, controles, velocidade 5 e collider. O SpriteRenderer passa a Simple para não esticar a arte. Não modificar o prefab compartilhado de outras cenas. Preservar o estado do cenário Before/After e todas as edições de posição do usuário; concluir com a cena salva em Before, fora de Play.

Escopo excluído: importar a branch antiga, novos controles ou Animator complexo, mudar câmera/física/cenário, abrir mapas antigos para regressão, gastar créditos adicionais, commit/push/merge. Após o aceite, escrever o plano e executar nesta sessão; não há necessidade de nova escolha de método.

## Conclusão da integração

ELIAS-01 a ELIAS-06 implementados na V2. Três testes PlayMode passaram, captura real das quatro direções/idle concluída, 1.656 componentes protegidos e 536 transforms preservados; cena salva Before, fora de Play. Evidências e limitações em `docs/elias-walk-evidence.md`. Sem gerações adicionais ou integração Git.
