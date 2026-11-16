# VILA — Jardins e iluminação da Praça de Aurora

Data: 2026-10-27. Status: **aprovada para implementação pelo usuário nesta sessão**, incluindo execução direta do plano derivado. Direção visual e cota PixelLab incorporadas. Restrição posterior do usuário: foco exclusivo em PlazaTerrainV2Prototype; sem testes de regressão em mapas antigos.

## Intenção e decisões da conversa

O usuário quer povoar melhor a praça, principalmente ornamentar a fonte com vegetação e melhorar postes/luzes no cenário. A ambientação é de uma **vila**. O usuário reposicionou objetos manualmente; essas posições serão a nova base de autoria e não devem ser substituídas pelos manifestos antigos.

Foi escolhida a sugestão de vegetação ornamental, complementação dos jardins e iluminação 2D real, quente e suave, mantendo a claridade geral atual. Não há pedido de ciclo de dia/noite.

Decisão posterior do usuário: PixelLab pode ser testado para gerar objetos quando o agente julgar os assets existentes inadequados. Orçamento informado: 40 gerações gratuitas, até 20 disponíveis para objetos desta fase e 20 reservadas ao personagem/animações. Isso autoriza testes seletivos dentro do limite; não obriga consumir a cota nem aprova automaticamente os resultados para a cena. Controle em `docs/pixellab-generation-budget.md`.

Sucesso: a fonte parece um ponto cuidado da vila; os jardins têm acabamento e variedade; os postes criam pontos acolhedores reconhecíveis na Game View sem esconder a água, dominar a composição ou obstruir caminhos.

## Referência visual fornecida depois da escolha da abordagem

Em 2026-10-27 o usuário forneceu `C:/Users/Eduar/Downloads/Twilight Blossom Town Plaza.png`, pedindo observar a vegetação e o cenário After mais preenchido. A imagem é referência artística, não uma planta que substitua o layout atual nem aprovação de implementação desta spec.

Leitura da referência: a densidade vem de bordaduras floridas que percorrem limites, arbustos com flores em pequenos volumes, vegetação ao pé das árvores e junto de muros/bancos/fachadas, com diferença de altura e concentração. O piso dos trajetos continua visível e os postes marcam acessos e locais de permanência. A fonte tem uma moldura floral envolvente. Copas rosadas e flores claras/rosas/amarelas dão unidade, sem tornar todo elemento da mesma cor.

Direção incorporada ao rascunho: **After visivelmente mais preenchido e florido**, com continuidade entre pequenos conjuntos de vegetação, em vez de somente poucos vasos isolados. Manter a leitura de vila e as posições definidas pelo usuário. A referência não altera automaticamente chão, edifícios, quantidade de árvores, horário/claridade geral ou dimensões da praça.

## Fatos verificados e limites da inspeção

- Projeto Unity 6000.5.9f1, URP 2D 17.6.0; alvo `Assets/Scenes/PlazaTerrainV2Prototype.unity`.
- Existem os pares aceitos `StreetLampBefore/After`, fonte e árvores. As pranchas de origem contêm flores, arbustos, vasos e jardineiras. Sua existência não significa que os novos recortes já sejam utilizáveis.
- A fase de terreno aceitou somente `Shrub_00`; outros arbustos/sebes foram adiados por problemas de contorno. Esta etapa precisa rever candidatos individualmente, sem reintroduzir peças rejeitadas automaticamente.
- O manifesto histórico enumera dez postes. Isso não certifica a quantidade nem a localização atual no Editor após as edições do usuário.
- O Renderer2D existente oferece estilos Multiply e Additive. Não é necessário atualizar pacotes ou trocar o pipeline para avaliar Light2D. A resposta dos materiais e a preservação da luz ambiente exigem teste real no Editor.
- A integração anterior da água tem relatórios 71/71 Play Mode e 22/22 Edit Mode. Faltaram conferir profundidade visual, retornar o Editor ao Before e a revisão final após indisponibilidade da revisão automática de permissões. Não usar a restauração daquela tarefa sobre novas mudanças do usuário.
- Nenhuma inspeção de coordenadas do Editor nem certificação das mudanças recentes faz parte desta preparação. A primeira ação de execução será proteger e registrar o estado atual, não restaurar uma cena antiga.

## Alternativas consideradas

1. **Vegetação e postes apenas decorativos:** menor custo e sem comportamento de luz, mas não ilumina chão ou objetos próximos.
2. **Vegetação e Light2D local nos postes:** aproveita o URP 2D, produz luz quente visível e preserva o dia atual. **Escolhida pelo usuário** ao aceitar a recomendação.

Dia/noite, novo pós-processamento e conversão ampla de materiais não atendem ao recorte desta etapa.

## Proposta de composição

Começar pela fonte e só depois complementar jardim, comércio e aproximação sul. Usar a fonte e os trajetos em suas posições atuais como referências, sem copiar coordenadas históricas.

Ao redor da fonte, formar uma moldura de vegetação baixa mais abundante: quatro setores entre os acessos, com faixas floridas e pequenos volumes de folhagem que deem continuidade visual. Os quatro setores são uma proposta de organização, não um limite de quatro vasos ou quatro arbustos. Interromper a moldura onde houver acesso ou circulação; não construir uma barreira vegetal fechada. Misturar flores, folhagem e poucos recipientes compatíveis com a vila, com variação entre os setores. A direção dos trajetos e o espaço disponível prevalecem sobre a simetria. A vegetação deve parecer apoiada no chão ou em recipientes, sem invadir a água ou ficar sobre a borda desenhada da fonte.

Nos outros jardins, completar grupos já existentes e transições para bancos/fachadas: bordaduras floridas mais contínuas nas margens, pequenos arbustos em uma segunda camada e complementos baixos ao pé das árvores. Preservar intervalos de grama/pedra para evitar uma massa uniforme. Em trechos pavimentados, usar floreiras ou suportes coerentes em vez de colar manchas de grama sobre a pedra. Sem expandir a área de grama, mudar o piso ou criar outro parque. Vegetação alta nova, árvores adicionais e remodelagem dos canteiros ficam fora deste recorte.

Reaproveitar a família dos postes existentes. Acrescentar **até quatro postes**, somente onde a comparação visual mostrar uma lacuna; não há obrigação de adicionar quatro. Não deslocar postes ou outros objetos existentes. Colocar os novos nas margens dos trajetos e em apoios de permanência, evitando uma grade regular de postes pela praça.

Estas são escolhas iniciais do agente para tornar o escopo revisável. Quantidade final de peças, recortes aceitos e posições dos novos objetos serão apresentados no blockout antes de aplicar a arte definitiva.

## Requisitos e aceite

### VILA-01 — Preservar a autoria do usuário

Antes de qualquer mutação, identificar projeto/cena corretos e se há Play Mode ou alterações não salvas. Preservar a cena do Editor pelo Editor, registrar backup e snapshot de objetos existentes, incluindo raízes/overrides de prefabs. Se o estado editado não puder ser identificado, resolver a divergência antes de salvar/reabrir qualquer cena.

Registrar as posições atuais como baseline próprio desta etapa. Não usar `RestoreSavedBefore`, restauradores/guards antigos ou `PlazaBuildings` para reaplicar posicionamento histórico. Depois da captura do novo baseline, ele passa a ser a referência de preservação.

Aceite: Transforms/footprints existentes idênticos ao novo baseline. Se uma edição do usuário conflitar com requisito de rota ou composição anterior, registrar o conflito e obter decisão; não desfazer a edição nem enfraquecer testes silenciosamente.

### VILA-02 — Ornamento da fonte e jardins

Os quatro setores propostos da fonte devem compor uma moldura floral envolvente e baixa, proporcional ao personagem, mantendo água, borda e acessos visíveis. O After deve apresentar preenchimento claramente maior que o estado atual, seguindo o princípio de camadas e continuidade da referência. Usar pelo menos duas famílias visuais complementares aprovadas, sem transformar vasos grandes em arbustos por escala nem esticar desenhos. Poucas peças isoladas que não produzam a leitura de moldura não atendem à intenção.

Complementar somente os jardins existentes das regiões que precisarem de acabamento. Ajustar os novos grupos ao espaço livre; não mover árvores, bancos, fonte ou edifícios existentes para acomodá-los. Não colocar flores sobre a água ou a borda desenhada da fonte.

Aceite: comparação Antes da etapa/Depois da etapa em 16:9, na escala de jogo e em detalhe; legibilidade da água e dos quatro acessos preservada. Capturas do After devem mostrar a moldura da fonte e o preenchimento por camadas nos jardins, lado a lado com a referência artística para avaliar a intenção, sem exigir geometria idêntica à ilustração. A composição é aceita visualmente pelo usuário; contagem de peças não substitui esse aceite.

### VILA-03 — Arte utilizável e pares de apresentação

Priorizar derivados das pranchas existentes, com catálogo de origem, retângulo, pivô, escala, tratamento e decisão de qualidade. Revisar contornos sobre fundos claro, escuro e chão da praça. PNGs/metas/importadores existentes permanecem intactos. Tratamento de franjas só em cópias derivadas, com regra e evidência registradas.

Se um candidato existente tiver contorno ruim, perspectiva/escala incompatível, falta de par ou não oferecer a família ornamental necessária, registrar a insuficiência e testar uma alternativa no **PixelLab**, conforme autorização posterior do usuário. Começar por um objeto representativo, avaliar estilo/paleta/perspectiva/transparência ao lado da arte atual e só então ampliar. Não gastar em duplicatas ou geração em lote antes de avaliar a primeira amostra. Registrar prompts, referências, IDs, resultados e consumo real/conservador no controle da cota. Até 20 gerações para objetos; as 20 do personagem ficam intocadas. Nenhuma despesa paga ou excedente fica autorizada.

Reutilizar peças já aceitas quando servirem. Para cada nova família, aceitar apenas pares Before/After que conservem apoio, proporção e footprint. Proposta do agente: Before com vegetação seca/menos viva; After com folhagem e flores restauradas. A mesma planta muda de apresentação sem mudar de posição.

Aceite: peças íntegras, sem pedaços vizinhos, halos chamativos ou diferença de apoio na troca, incluindo peças geradas. Resultados do PixelLab passam pela mesma avaliação antes de integrar. Se não houver duas famílias viáveis para VILA-02 dentro da cota, apresentar a lacuna e revisar o escopo; não completar a cena com peças ruins nem usar a reserva do personagem.

### VILA-04 — Postes e luz 2D real

Adicionar luz local 2D aos postes existentes que usem a família aceita; novos postes usam a mesma família e no máximo quatro novas posições. Origem e área iluminada devem ser coerentes com a lanterna e o chão, sem banhar toda a praça de amarelo.

Luz quente com transição suave e intensidade discreta. Raio, cor e intensidade finais são ajustes técnicos do implementador, avaliados na primeira amostra com dois postes, antes de aplicar ao restante. Não introduzir cintilação, sombras dinâmicas, bloom, novo Volume, HDR ou alterações no Renderer2D/URP.

Manter a claridade fora dos halos e a hierarquia atual do chão. Se a introdução de luzes exigir uma Global Light2D branca para reproduzir o ambiente atual, ela será um objeto **local desta cena**, com nível validado contra a captura sem luzes locais; sem escurecer a vila para tornar os halos visíveis. Selecionar os estilos existentes compatíveis e registrar a decisão, sem editar o asset do Renderer2D.

Materiais existentes responsivos à luz podem ser usados como estão. Não trocar indiscriminadamente materiais nem alterar os shaders da água para forçar reação à luz. Se a iluminação real exigir mudanças fora dessas condições, parar na amostra e apresentar a limitação antes de ampliar.

Aceite: no mesmo enquadramento After, ligar/desligar somente as luzes locais produz diferença visível no chão e em ao menos um sprite próximo responsivo. Fora da influência local, a claridade e o tom-base permanecem equivalentes; verificar comparativo no Editor. Não aceitar um simples sprite de halo como substituto de Light2D.

### VILA-05 — Before/After explícitos e reversíveis

**Escolha proposta pelo agente para aprovação:** postes apagados em Before e luzes quentes acesas em After, acompanhando seus sprites aceitos. Vegetação Before/After conforme VILA-03. A cena final é salva em Before, após preservar o trabalho do usuário.

Usar apresentação local à cena com referências serializadas: renderer da fonte e sprite After como referência explícita da apresentação já usada pelo efeito da água; pares de vegetação/postes e suas luzes ligados no Inspector. Fonte After ativa a apresentação After; Before/outro sprite aplica Before e apaga luzes locais. Referência ausente deve apagar as luzes, sem deixar emissão desacompanhada do poste.

Esta relação é somente o mecanismo do protótipo. Não acrescentar memória, progressão, relógio, interação ou um controlador global de jogo. Métodos de autoria/teste devem atualizar a nova apresentação explicitamente e não contar a vegetação/overlays como fontes ou árvores adicionais.

Aceite: Before→After→Before em Play Mode restaura sprites e luzes sem mover objetos, acumular luzes ou deixar partículas da fonte indevidas. Backup/reabertura não pode apagar novas edições do usuário. Novos componentes/prefabs funcionam na cena salva sem depender de AgentScripts ou Experiments.

### VILA-06 — Circulação, física e profundidade

Preservar os corredores livres 2×2 e chegadas úteis aos bancos, fonte, comércio, saída e regiões. Canteiros baixos são decoração sem colisão. Novos vasos e postes sólidos usam collider 2D somente na base, com afastamento possível; nenhum collider de luz ou halo.

Aplicar profundidade por apoio com a convenção WorldDepthOrder existente; novos postes e recipientes respeitam a passagem do personagem. Não criar SortingGroups que juntem todo um jardim ou postes de apoios diferentes numa única profundidade. Vegetação baixa não deve cobrir o personagem nem a água.

Aceite: testes de rotas sobre a cena real; contato/afastamento nos novos sólidos; passagem frente/trás; comparação Before/After mantém footprints. Falha prévia causada por edição do usuário é registrada separadamente, não escondida por teste atualizado para passar.

### VILA-07 — Integração, preservação e evidências

Editar cenas, prefabs e materiais pelo Editor/ferramentas suportadas; versionar metas junto aos assets. Preservar Player, câmera, HUD, limites, velocidade, controles, tint do chão, prédios e água. A única troca dos objetos existentes prevista nesta spec é a apresentação dos postes/estado já descrita; os Transforms e materiais-base existentes permanecem.

Não alterar Editor, pacotes, renderer, configurações globais nem outras cenas. Snapshot/hashes antes/depois do novo baseline. Capturas reais de fonte, jardim e iluminação (Before/After), vista geral e percurso na cena atual. Por instrução expressa posterior do usuário, executar somente testes novos da funcionalidade e regressões que carreguem PlazaTerrainV2Prototype; não rodar a suíte completa nem carregar mapas antigos. Relatórios devem identificar esse recorte, sem apresentar a suíte integral como executada.

Registrar materiais que respondem à luz e efeitos unlit preservados, erros/avisos novos, contagem de luzes e medição comparativa de tempo de frame com luzes ligadas/desligadas, na mesma câmera/resolução após aquecimento. Não prometer FPS sem medir nem instalar ferramentas para essa medição. Sem código de apresentação que faça buscas globais ou reconstrua assets por frame.

Aceite: sem referências quebradas, erros novos conhecidos ou perda das edições recentes; teste real no Editor; salvar/reabrir Before e registrar a condição final. Só marcar concluído após aceite visual e evidências. Sem push/PR/merge/publicação; esta preparação não cria commit.

## Tamanho e sequência esperada

Projeto de composição e apresentação em três partes: seleção de arte e proteção do layout atual; amostra da fonte/dois postes e aceite visual; aplicação às demais regiões, testes e evidências. O plano técnico com arquivos, dependências e comandos será escrito **após aprovação desta spec**.

Detalhes delegados ao implementador: seleção dos recortes que passem nos critérios, número de peças por grupo, coordenadas dos objetos novos com base no layout atual, escala própria dos derivados, organização de prefabs e valores suaves de Light2D. Eles não autorizam mover objetos existentes, ampliar o mapa ou reduzir circulação.

## Fora de escopo e resultados indesejados

NPCs, personagem definitivo e suas animações (com reserva própria de 20 gerações), novas árvores grandes, interiores, reconstrução do terreno/anel, mobiliário geral, entrada sul redesenhada, áudio, dia/noite, clima, memória e progressão. Geração de objetos via PixelLab fica limitada a VILA-03 e à cota desta fase. Não transformar a vila em parque formal; não preencher todo vazio; não esconder a fonte atrás de arbustos; não colocar brilho sobre o HUD; não obter contraste apagando o resto do mapa.

## Aprovação necessária

O usuário autorizou «Vamos implementar» e reforçou «podemos implementar agora», após receber o escopo, a referência incorporada e a política de PixelLab. A implementação e o plano derivado ficam autorizados nesta sessão, preservando suas posições e restringindo os testes à cena PlazaTerrainV2Prototype. O aceite visual da composição aplicada continua sendo uma verificação de entrega, não uma nova aprovação do plano.

Revisão independente de viabilidade para planejamento realizada em 2026-10-27, antes da referência visual adicional: nenhum esclarecimento importante pendente. O rascunho recebeu depois a direção de maior preenchimento floral no After. A revisão anterior não equivale a aprovação do usuário, validação desta composição ou execução no Editor.
