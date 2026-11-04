# Água da fonte — integração e evidências

Data: 2026-10-27. Spec `aurora-fountain-water.md` aprovada pelo usuário com execução nesta sessão. **Integração salva e testes aprovados; conferência visual de profundidade, retorno do Editor e revisão final ainda pendentes.**

## Resultado implementado

`PlazaTerrainV2Prototype.unity` foi salva em Before com `FountainWaterEffect` na fonte original. O componente local acompanha o sprite After, ativa brilho/filetes/respingos e limpa partículas ao voltar a Before. Não cria estado global de transformação.

Prefab `Assets/Prefabs/Environment/FountainWaterEffects.prefab`, três shaders em `Assets/Shaders/FountainWater` e três materiais em `Assets/Materials/FountainWater`. Produção não referencia `Assets/Experiments/`. Material iluminado da fonte e footprint existentes preservados. SortingGroup acompanha a profundidade externa da fonte; overlays têm ordenação interna.

Respingos entre 0,07 e 0,13 unidade; anéis de impacto em 1,6; quatro filetes descendentes e taxas anteriores preservadas (WATER-01..06).

## Validação executada no Editor

| Verificação | Resultado e evidência |
|---|---|
| RED controlador | 4 falhas pela ausência do tipo, `evidence/fountain-water/controller-red.json` |
| GREEN controlador | 4/4; emissão real, reversão, referências ausentes/desativação e profundidade |
| RED integração | 3 falhas por ausência dos bindings da cena, `integration-red.json` |
| GREEN água integrada | 7/7, `water-playmode.json` |
| Play Mode completo | **71/71**, `playmode-full.json`; inclui prédios, chão, restauração e percursos das cenas atuais e antigas |
| Edit Mode completo | **22/22**, `editmode-full.json` |
| Preservação na integração | 282 objetos originais e oito hashes idênticos, `baseline.json` e `integration.json` |
| Contexto na praça atual | 72 frames, jogo 2785→3245, 5,919 s, ortho7,5, sem erros durante gravação |
| Detalhe na praça atual | 72 frames, jogo 14896→15040, 5,918 s, ortho3,2, sem erros durante gravação |
| GIFs | 72 frames/6 s cada; diferenças visíveis localizadas na água, `export-context.json`/`export-detail.json` |
| Estado After de autoria | World.Validate: 3072 células, 5/5 zonas, 138 verdes, componentes protegidos preservados |

Os testes isolados de partículas não têm câmera; o fixture usa AlwaysSimulate para não confundir suspensão por visibilidade com ausência de emissão. A configuração da cena usa os emissores reais. Duas advertências antigas de ContactFilter2D permanecem; erros de tentativas da ponte CLI e do auxiliar de captura não são erros da execução do efeito. As duas gravações concluídas registraram zero erros.

## Capturas

- [Contexto em movimento](evidence/fountain-water/plaza-context.gif)
- [Detalhe em movimento](evidence/fountain-water/plaza-detail.gif)
- [Detalhe estático com efeito](evidence/fountain-water/plaza-detail.png)

## Preservação e interrupção da finalização

A praça estava dirty antes da tarefa. O Editor fez backup em `Assets/_Recovery/BeforeFountainWaterIntegration-20261026.unity` e preservou essas alterações ao salvar a integração. O snapshot inclui o conteúdo original; só foram acrescentados o controlador, SortingGroup e os seis objetos visuais. A cena experimental foi fechada após salvar o prefab próprio.

A suíte completa usa cenas antigas durante a regressão; isso foi explicado ao usuário. A gravação da água usou somente a praça atual. Nenhuma cena antiga foi editada para integrar a água.

Durante a gravação, a praça recebeu uma **prévia After não salva**, câmera temporária em runtime e reposicionamento temporário do player. A última ação executada foi colocar o player atrás da fonte para conferir profundidade. A chamada seguinte (`CaptureDepth("behind")`, seguida de preparar a pose front) não executou: a revisão automática de permissões atingiu o limite de uso. Não houve tentativa de contornar essa revisão.

O arquivo da cena permanece em Before. **Não salvar a prévia After como entrega.** Ainda é necessário: capturar frente/trás, sair de Play, executar `RestoreSavedBefore` (verifica hash e restaura somente a prévia pertencente ao auxiliar), validar estado/backup/hashes e obter revisão independente final. Se o usuário editar a cena antes disso, preservar suas novas alterações antes de qualquer reabertura. Não declarar WATER-04 visual/WATER-07 concluídos até esse fechamento.

Sem commit, push, PR ou merge nesta integração.
