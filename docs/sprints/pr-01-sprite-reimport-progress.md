# PR #1 — Reimportação segura dos frames de personagens

Data: 2026-10-16. Base do PR: `3af1d47658240a88ad1cbf4f4872cfc68313458b`.
Escopo e desenho aprovados pelo usuário no chat antes da implementação.

## Requisitos aprovados e resultado

| ID | Critério | Evidência |
| --- | --- | --- |
| PR01-SPR-01 | Preservar IDs, recortes, pivôs e alinhamento dos 16 frames nomeados existentes em cada folha | Duas reimportações no Editor; 64 sprites estáveis |
| PR01-SPR-02 | Continuar criando frames na primeira importação e completar frames ausentes | 4 folhas novas com 16 frames; uma folha com 15 completada sem alterar os 15 restantes |
| PR01-SPR-03 | Preservar referências serializadas | Prefab com 64 SpriteRenderers instanciado em cena salva; recarga com 64 referências válidas e fileIDs estáveis |
| PR01-SPR-04 | Isolar a validação e registrar limitações | Texturas copiadas para pasta única temporária, cena aditiva, limpeza verificada; evidência JSON ao lado deste documento |

Esses critérios concretizam a regra de preservação de GUIDs/referências do `AGENTS.md`; não alteram gameplay ou o escopo das sprints.

## Causa e correção

`PracaTesteSetup.ImportSprites` criava novos `SpriteRect`/`spriteID` e restaurava a grade inicial em toda chamada. Agora recupera o `SpriteRect` pelo nome esperado, preservando seus dados; somente frames ausentes recebem nova identidade e recorte inicial. O contrato continua sendo as quatro direções por quatro frames. Frames com nomes fora desse contrato não são mantidos pela rotina.

Removido o `AssetDatabase.SaveAssets()` global desta operação: cada TextureImporter já é persistido por `SaveAndReimport()`, inclusive o mapa. Isso evita salvar outros assets sujos ao reimportar personagens.

## Reprodução e validação

Executado no Unity **6000.5.9f1**, com o Pipeline já instalado, no Editor conectado ao checkout principal. O código C# em teste veio deste checkout do PR; somente as duas constantes de caminho foram redirecionadas para cópias descartáveis. A verificação aborta antes de chamar o Editor se não localizar exatamente uma declaração de cada constante.

- **RED**, rotina original: `idsStable=false`, `geometryStable=false`. `fileIdsStable=true` e `referencesValid=true`. Portanto a troca de IDs e perda dos ajustes foram reproduzidas, mas a quebra de referências alegada como risco na revisão **não foi reproduzida**: nesta versão, o importador recuperou os fileIDs pelo nome.
- **GREEN**, rotina corrigida: primeira importação de 64 frames; preenchimento de frame ausente preservando os demais; duas reimportações com IDs/fileIDs/geometria estáveis; 64 referências válidas após recarga.
- Console: **0 erros**, compilação sem falha. Um aviso da API de contas do Unity AI Toolkit, sem relação com a importação.
- Limpeza: nenhuma pasta `Assets/__SpriteReimport_*` restante; cena anterior `Foundation` novamente ativa, fora de Play Mode.
- SHA-256 dos 27 PNGs materializados conferido contra os OIDs LFS: nenhuma divergência. Os assets originais não foram editados.
- Revisão independente: aprovada após adicionar a proteção dos caminhos do teste; nenhuma pendência de código apontada.

Reproduzir em um Editor conectado (caminhos absolutos devem apontar para seus checkouts):

```sh
python3 AgentScripts/verify_sprite_reimport.py \
  --project-path /caminho/do/projeto/aberto/no/Unity \
  --output /tmp/sprite-reimport-result.json
```

Execute a partir de um checkout com as imagens Git LFS materializadas e fora de Play Mode. O verificador retorna código 1 se o comando ou seu resultado interno falhar.

## Limitações e entrega

A validação usou cópias das imagens reais, recortes/pivôs de teste e referências SpriteRenderer em prefab/cena descartáveis. Não reimportou as folhas originais nem executou a cena real `PracaTeste` ou o ciclo visual de `SpriteWalkAnimator`; estabilidade de suas referências segue a mesma identidade de subasset verificada no teste, mas não constitui um roteiro visual da cena. A suíte geral de gameplay e build standalone não foram executados nesta correção de autoria de Editor.

A correção está em checkout isolado para revisão e integração pela equipe. Push e atualização remota do PR dependem de autorização; o PR não foi atualizado durante esta implementação.
