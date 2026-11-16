# Praça V2 — integração narrativa

Data: 2026-10-30. Unity 6000.5.9f1. Branch `codex/aurora-large-map`, alterações locais sem commit.
Contrato: [NAR-01..08](specs/aurora-narrative-integration.md). Execução: [plano revisado](superpowers/plans/2026-10-28-aurora-narrative-integration.md).

## Entrega implementada

| Requisito | Resultado |
| --- | --- |
| NAR-01 | Mapa, posição do portão norte e animação atual do Elias preservados |
| NAR-02 | Caio usa uma pose estática provisória; ciclos antigos não foram ligados ao NPC |
| NAR-03 | Diálogo e interação ligados ao player atual; E inicia/avança, Escape fecha; sessão bloqueia/libera controle |
| NAR-04/05 | Carta rasgada, bilhete no banco e fotografia; memória Amizade exige as três pistas; quatro estágios de Caio, HUD, objetivo e notificações |
| NAR-06 | Apresentação começa Before em runtime e acompanha a memória para After; 116 ligações de sprites, dois tilemaps, 36 pares de tiles e controladores existentes de decoração/água |
| NAR-07 | Portão atual recebe bloqueio por memória; ao abrir, seus pilares são apresentados por dois recortes da textura existente; sem arte gerada ou mudança de posição |
| NAR-08 | Verificação técnica final executada; percurso interativo completo e aceite humano permanecem pendentes |

Fonte dos módulos/conteúdo: `origin/development` na revisão fixa `5cdc0b7`. Manifestos em `docs/evidence/aurora-narrative-integration/{dialogue,investigation}-import-manifest.json`. Adaptações locais: router da V2, objetivo apontando para o norte, apresentação de mundo e representação aberta do portão. Não há dependência de AgentScripts/UnityEditor no fluxo de produção.

Posições registradas: carta `(1,5; -16,5)`, banco `(-23,09; 5,24)`, fotografia `(-19,09; 2,24)` e Caio `(-20,69; 4,14)`. O portão permanece em `(0; 22,15)`.

## Verificação final executada

| Verificação | Evidência | Resultado |
| --- | --- | --- |
| Bloqueio/liberação de controle na sessão | `dialogue-final.json` | 1/1 EditMode passou |
| Descoberta única, entradas inválidas, requisitos de memória, NPC correto, repetição e HUD | `investigation-final.json` | 6/6 EditMode passaram |
| Referências e scripts | `final-validation.json` | 0 ausentes |
| Preservação do cenário | `final-validation.json` | 0 transforms originais de mundo alterados; 0 células originais alteradas |
| Arquivos protegidos de Elias/câmera/movimento/pacotes | `final-validation.json` | Nenhum hash alterado |
| Metadados de assets novos do escopo | Conferência do filesystem | 79 assets com `.meta`; nenhum ausente |
| Estado inicial em Play | `smoke-before.json` | Frame 142: 0 pistas, Before, água/luzes locais desligadas, portão bloqueado |
| Estado após recuperação por comando | `smoke-after.json` | Frame 2997: Amizade recuperada, After, água ativa, 14 luzes locais e portão aberto com pilares |
| Erros novos após retomada válida do Play | `console-after-live-play.json` | Nenhuma entrada nova de erro; nenhuma falha de compilação |
| Prévia salva antes/depois do Play | `saved-preview-after-play.json` | SHA-256 da cena idêntico |
| Revisão independente do código | Registro desta execução | Nenhum Critical/Important/Minor identificado |

As duas diferenças de RectTransform em `Plaza/UI` e `Plaza/UI/Instructions` são o layout calculado do overlay antigo, reportadas separadamente pelo validador. Nenhum auxiliar desta integração altera esse grupo. A cena terminou salva, limpa e fora do Play; `runInBackground` voltou para o valor do projeto.

Capturas reais em 1280×720: [Before](evidence/aurora-narrative-integration/before-1280.png) e [After](evidence/aurora-narrative-integration/after-1280.png). A checagem de avanço de frames confirmou 2→9 antes da captura válida. A recuperação do smoke chamou o estado diretamente: **não demonstra coleta física, diálogo com Caio ou passagem do jogador**. A carta ainda pode aparecer nessa captura After porque a interação coletável não foi acionada no smoke.

## Aceite manual — usuário

Abrir `Assets/Scenes/PlazaTerrainV2Prototype.unity` no worktree desta branch.

- [ ] Entrar em Play: começa Before; andar com WASD/setas e conferir Elias/câmera.
- [ ] Aproximar-se de Caio na região oeste do banco, iniciar com E e cancelar com Escape. Confirmar primeira fala intacta, bloqueio e retorno do movimento.
- [ ] Coletar carta e fotografia, examinar o banco em qualquer ordem e reexaminar o banco. HUD deve chegar a 3/3 sem duplicação; coletáveis somem.
- [ ] Mostrar pistas ao Caio e concluir a conversa. Conferir Amizade, objetivo, transformação da praça, água e luzes.
- [ ] Confirmar bloqueio antes da memória e passagem efetiva depois no portão norte, mantendo pilares/cercas.
- [ ] Sair e reiniciar Play. Prévia de edição preservada; partida nova com Before e pistas zeradas.
- [ ] Conferir diálogo e HUD em 1280×720 e 1920×1080; informar qualquer texto cortado ou problema de contraste.

Resultado humano: **pendente**. Não foi usada entrada física para certificar o percurso completo, nem executada regressão ampla. O revisor também deixou física do percurso, passagem e leitura nas duas resoluções para esse aceite acordado.

## Decisões técnicas e limites

- Portabilidade seletiva, preservando script/GUID/frames do Elias; sem merge de branches ou restauração da cena antiga.
- `NpcInteractable` foi trazido como dependência das fixtures antigas de diálogo; Caio de produção usa `InvestigationNpc`.
- Recursos essenciais TMP vieram do pacote já instalado, via importador oficial não interativo. Nenhuma versão foi alterada.
- Os pilares abertos são Sprite assets criados pelo Editor com recortes da textura original. Abertura visual e Caio ainda são provisórios; animação nova e arte final ficam para outro lote.
- Baseline/backup originais preservados, incluindo `Assets/_Recovery/BeforeNarrativeIntegration-20261028.unity`; cópia da retomada em `BeforeNarrativeResume-20261030.unity`. Não usar esses backups para substituir autoria atual automaticamente.
- O workspace/ledger desta execução foi mantido porque o trabalho ainda não foi commitado; não existe snapshot Git desta entrega. Index e stage do usuário permaneceram intactos.
- A fixture curta de EditMode precisou chamar o ciclo de vida gerenciado do router por reflexão. As duas tentativas de preparação inválida foram corrigidas na fixture; os critérios e o router não foram afrouxados para fazer o teste passar.
- O CLI consultou um comando indisponível (`editor status`) ao aguardar o Play e disparou pausa por erro. Capturas congeladas foram substituídas após retirar a pausa e confirmar avanço real. O erro da ferramenta permanece no histórico do Console; não se afirma histórico vazio.
- O comando de captura gravou inicialmente sob `Assets/docs`; as imagens foram copiadas para `docs/evidence` e apenas as cópias temporárias foram removidas pelo Editor.

Sem interior da Cafeteria, Torre, áudio novo, persistência, novas memórias, novas animações, commit, push ou merge. Nenhuma sprint foi marcada como entregue. Para retomada, o próximo passo é registrar o resultado do roteiro manual e corrigir somente os problemas encontrados.
