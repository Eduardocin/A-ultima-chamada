# Inventário de assets e lacunas da história

Data: 2026-10-28. Auditoria de repositório; não é spec de implementação nem aprovação de produção de arte.

## Decisão desta conversa

O usuário escolheu fechar primeiro a Praça com Caio, pistas e transformação; depois Cafeteria e Torre. Informou que a maioria dos outros personagens fica parada e pode ter animação simples. Quantidade de frames, direções e gestos abaixo são propostas, ainda sem aprovação.

Atualização aprovada pelo usuário em 2026-10-28:

- O portão permanece na posição e direção da versão atual da V2 (saída norte). A referência ao sul do protótipo antigo não deve orientar a migração.
- A arte e a animação atuais do personagem principal Elias serão preservadas.
- Para os demais personagens, a arte antiga serve de inspiração para gerar novas animações; o usuário considera ruim a animação antiga. Não importar seus ciclos antigos como resultado final. O padrão continua simples para NPCs parados; frames/direções ainda são proposta.
- Trazer diálogos e os sistemas narrativos relacionados para o mapa atual. A prioridade continua sendo a Praça.

Decisões consolidadas na [ADR-010](../decisions/ADR-010-integracao-narrativa-v2.md). A [spec de integração](../specs/aurora-narrative-integration.md) e o [plano](../superpowers/plans/2026-10-28-aurora-narrative-integration.md) distinguem essas decisões das escolhas técnicas propostas. Produção de animações não foi executada nesta atualização.

Atualização de 2026-10-29: spec/plano já aprovados em 2026-10-28; integração parcial e pausada pelo usuário. Plano revisado a pedido para reduzir testes e concentrar checagens no final, com roteiro manual para o usuário. Esta revisão documental não retoma a implementação.

Atualização de 2026-10-30: implementação retomada por solicitação do usuário. Diálogos, Caio estático, três pistas, Amizade, HUD, transformação e portão foram integrados à V2; 7/7 testes finais curtos passaram. [Evidências e aceite manual pendente](../aurora-narrative-integration-evidence.md). As tabelas abaixo preservam o diagnóstico anterior à integração, não o estado atual dos módulos. Novas animações dos NPCs e arte narrativa final continuam como lote futuro.

## Base comparada

| Referência local | Revisão | Resultado da inspeção |
| --- | --- | --- |
| `main` e `origin/main` | `8801397` | Projeto inicial e specs da fundação; sem o mapa V2 ou os personagens da narrativa |
| `codex/aurora-large-map` e `origin/codex/aurora-large-map` | `a919c7f` | Praça V2, cenário Before/After e Elias animado; 13 commits à frente de main, nenhum exclusivo de main |
| `development` | `f027472` | Referência local antiga; não representa o conteúdo atual de `origin/development` |
| `origin/development` | `5cdc0b7` | Fundação, personagens e protótipo narrativo `PracaTeste`; 17 commits exclusivos desta linha e 12 exclusivos da branch do mapa |
| `origin/codex/sprint-02` | `7cb6291` | Fonte adicional dos personagens, pistas e sistemas narrativos, incorporada à linha de development |

Foram usadas as referências já disponíveis no Git, sem fetch; não se afirma que representam o estado atual do servidor. O worktree de `codex/aurora-large-map` contém alterações locais, incluindo a cena V2. O diff de nomes mostra `Presentation_Before` → `Presentation_After`; o restante da autoria local não foi certificado. Nenhuma alteração existente foi restaurada ou sobrescrita.

## O que existe e o que falta

“Existe” significa encontrado no repositório ou descrito em evidências anteriores. Não significa aceite visual atual ou integração na V2.

| ID | Conteúdo | Já existe | Lacuna para a Praça V2 | Ação proposta |
| --- | --- | --- | --- | --- |
| MAP-01 | Elias | 4 direções, 16 frames de caminhada e 4 idles na V2; evidências ELIAS-01..06 | Revalidar ao integrar interação e bloqueio durante diálogo | Preservar arte e animação atuais |
| MAP-02 | Caio | Folha `Caio.png` com 16 recortes nomeados, prefab e diálogos em `origin/development` | Ausente da branch do mapa; animação antiga rejeitada como resultado final | Usar arte antiga como inspiração para novo idle simples; preservar conteúdo de diálogo |
| MAP-03 | Dona Marta | Folha com 16 recortes em `origin/development`; aparece decorativamente na PracaTeste | Ausente da V2; participação narrativa ainda não detalhada nas specs inspecionadas | Referência para nova animação simples; não bloquear a Praça pela animação dela |
| MAP-04 | Helena | Folha com 16 recortes em `origin/development`; aparece decorativamente na PracaTeste | Ausente da V2; participação narrativa ainda não detalhada nas specs inspecionadas | Referência para nova animação simples; papel narrativo ainda a detalhar |
| MAP-05 | Carta rasgada / fragmento inicial | `Carta_Normal.png`, prefab `ClueLetter`, conteúdo `Clue_fragment` e `LetterExamine` na linha narrativa | Sem sprite derivado/prefab narrativo identificado na V2 | Conferir reaproveitamento e legibilidade; integrar coleta e desaparecimento — S04-FRAG |
| MAP-06 | Banco e bilhete | Bancos artísticos na V2; sprites provisórios `Banco_Normal`, `Banco_Examinar`, `Banco_Examinado`, prefab `ClueBench` e texto na linha narrativa | Banco de investigação não ligado à pista; apresentação do bilhete na arte atual por definir | Reusar banco da V2 e decidir como destacar a pista — S02-CLUE |
| MAP-07 | Fotografia da fonte | `Foto_Normal`, `Foto_Destaque`, prefab `CluePhoto` e conteúdo na linha narrativa; pranchas da Praça também contêm candidatos | Sem fotografia narrativa integrada à V2; qualidade dos recortes antigos não aprovada como final | Avaliar os candidatos antes de produzir outra imagem — S02-CLUE |
| MAP-08 | Conversa e memória Amizade | Conteúdo de Caio por estágio e `Memory_friendship`; exige três pistas | Sistemas e dados não estão na branch do mapa | Integrar conteúdo existente e revisar texto final — S01-DIA, S03-REC/NPC |
| MAP-09 | Fonte, postes e transformação | Arte Before/After, água e decoração na V2; `StateSpriteSwap` na linha narrativa | Painel Before/After é ferramenta do Editor; a recuperação de memória ainda não dirige o mundo da V2 | Definir ligação entre estado narrativo e pares aprovados — S04-TRANS, respeitando escopo visual da V2 |
| MAP-10 | Portão e acesso à Cafeteria | Portão fechado na V2; sprites aberto/fechado e `MemoryGate` na linha narrativa | Falta aberto compatível com a V2 ou aprovação do antigo; falta integração do desbloqueio | Conferir arte, colisor e destino antes de produzir — S04-GATE |
| MAP-11 | Interface narrativa | Prompt, diálogo, objetivo, pistas e notificações na linha narrativa | Ausente da V2; apresentação final ainda por revisar | Reaproveitar a interface funcional antes de encomendar molduras/ícones novos — S01-INT, S02-HUD, S04-OBJ/FEED |
| MAP-12 | Áudio | Nenhum conteúdo encontrado sob `Assets/Audio` nas duas linhas inspecionadas | Ambiência e feedback narrativo ainda não inventariados/produzidos | Lote posterior de áudio; detalhar sons e gatilhos antes da produção |

As folhas de Caio, Dona Marta e Helena possuem 4 direções × 4 recortes nos metadados. Isso não comprova ciclos consistentes, idle adequado ou animação funcionando. A folha local de Caio foi inspecionada visualmente; não houve validação visual equivalente das outras duas nesta auditoria.

## Animação econômica para NPCs — proposta

| Situação | Proposta mínima | Produzir só se necessário |
| --- | --- | --- |
| NPC parado em posição fixa | Uma pose voltada para a área de aproximação, com idle de 2–4 frames para respiração/piscada | Uma direção por personagem inicialmente |
| NPC conversa sem sair do lugar | Reusar idle; texto e identificação do falante fornecem o feedback básico | Gesto curto específico se a narrativa exigir |
| NPC precisa encarar o jogador de qualquer lado | Avaliar poses estáticas existentes por direção | Idle adicional só nas direções realmente usadas |
| NPC caminha em uma cena aprovada | Ciclo de caminhada próprio | Caminhada não é requisito presumido para todos os NPCs |

Para Caio, começar com uma pose e conferir no enquadramento real antes de gerar frames. Não reutilizar frames de caminhada como se fossem respiração. Manter rosto, roupa, acessórios, apoio dos pés e escala consistentes. Retratos animados, sincronização de boca e cutscenes não são necessários para o escopo identificado.

## Organização dos próximos lotes

| Ordem proposta | Lote | Saída verificável |
| --- | --- | --- |
| 1 | Seleção visual da Praça | Pose do Caio e candidatos de carta, fotografia e bilhete avaliados junto do Elias e do cenário; decisão reaproveitar/ajustar/produzir por asset |
| 2 | Produção mínima da Praça | Apenas derivados/idle/estado aberto do portão que a seleção demonstrar necessários, com `.meta`, origem e aceite visual registrados |
| 3 | Integração narrativa | Fragmento → banco → fotografia → Caio → memória → transformação → portão, com objetivo e controles funcionando na V2 |
| 4 | Cafeteria | Spec de conteúdo e inventário específico antes de produzir interior, objetos, personagens e estados visuais |
| 5 | Torre e conclusão | Spec do percurso final, pistas, memória e transformação; inventário específico antes da arte |

Essa ordem era a proposta inicial da auditoria. A atualização acima registra a autorização posterior para trazer o conteúdo narrativo e a direção para novas animações dos NPCs. Integração técnica e produção de arte são entregas distintas; esta atualização não executou código, jobs de geração nem integração de branches.

## Cafeteria e Torre: limites do que sabemos

| Área/conteúdo | Fato verificado | Ainda falta definir ou localizar |
| --- | --- | --- |
| Cafeteria | Prefab/fachada existe ao norte da V2. BLD-05 declara explicitamente: sem interior, abertura ou desbloqueio | Interior navegável, entrada/retorno, objetos ligados à história, personagens envolvidos, textos e estados antes/depois |
| Torre | Prevista na visão do MVP; nenhuma cena ou conjunto de assets dedicado identificado nas árvores inspecionadas | Cenário, acesso, percurso, objetos narrativos, apresentação da memória final e encerramento |
| Memórias Música e Final | Nomes presentes na visão; somente Amizade possui conteúdo de memória localizado | Pistas exigidas, dono/NPC, diálogos, consequências e assets correspondentes |
| Elenco do MVP | Visão prevê 3–5 NPCs; há artes de Caio, Helena e Dona Marta além do player | Papéis e distribuição por área; não atribuir automaticamente Dona Marta à Cafeteria ou Helena à Torre sem fonte/decisão |

As specs inspecionadas detalham a Praça, não o roteiro completo das outras áreas. A visão cita como origem `Última Chamada (1).docx`, fora do repositório; esse original não foi relido nesta auditoria. Portanto, esta lista não certifica a completude dos assets do roteiro original.

## Pontos a resolver antes da integração

1. **Saída da Praça — decisão resolvida:** o usuário confirmou a posição/direção atual da V2, ao norte. NAR-01 e ADR-010 registram a adaptação de S04-GATE para esta cena; preservar o layout atual.
2. **Animação do player — decisão resolvida:** preservar a versão atual da V2. As branches têm `SpriteWalkAnimator` com campos, API e GUID de script diferentes; reconciliar os testes sem substituir o script/metadados aceitos do Elias.
3. **Entrada e diálogo:** a V2 usa router sem os destinos narrativos; development possui roteamento de E/Escape e bloqueio durante conversa. Essa diferença é trabalho de integração, não falta de arte.
4. **Apresentação do mundo:** a ferramenta Before/After do Editor não substitui progressão em runtime. Decidir quais pares acompanham a memória e validar água/luzes/decoração junto da mudança.
5. **Autoria local:** a cena do worktree já está modificada. Registrar um baseline atual pelo Editor antes de qualquer alteração futura; não reaplicar restauradores ou baselines antigos.

## Fontes e verificação

- Comparação por `git log`, `git rev-list`, `git ls-tree`, `git diff`, leitura dos metadados de sprites e `git status`, sem checkout, merge ou fetch.
- Visão: `docs/product/vision.md` (mesmo conteúdo narrativo nas referências inspecionadas).
- V2: `docs/elias-walk-evidence.md`, `docs/specs/aurora-buildings-3a.md`, `docs/superpowers/specs/2026-10-27-plaza-presentation-panel-design.md`, `docs/aurora-ground-hierarchy-missing-assets.md` e inventário artístico existente.
- Linha narrativa: `origin/development:docs/specs/sprint-02-memories-clues.md`, `sprint-03-investigation.md`, `sprint-04-plaza-vertical-slice.md`, e registros `docs/sprints/sprint-02-03-progress.md` / `sprint-04-progress.md`.
- Os registros antigos relatam testes de Elias e do ciclo narrativo em cenas distintas; não são prova da integração entre elas. Nesta auditoria não se executou Unity nem testes de gameplay. Nenhum backlog foi marcado como concluído.
- Pendências secundárias de piso (textura de caminho, bordas, anel e grade) já constam em `docs/aurora-ground-hierarchy-missing-assets.md`; devem ficar atrás da Praça narrativa na prioridade escolhida.
