# Bordas dos caminhos centrais — V2

2026-10-27. Direção final do usuário: barreiras físicas com aberturas, principalmente nos caminhos centrais; não fechar tudo. Execução autorizada por «vamos terminar a task». Spec CENT e plano em `docs/superpowers`.

## Aplicação

Foram acrescentados16conjuntos nas laterais dos braços norte/sul/leste/oeste:8muretas,32floreiras,37grupos florais e37apoios baixos de pedra. Total114pares novos anexados aos153anteriores, sem novo runtime. Antes seco/envelhecido; After restaurado/florido. Jardins, comércio, recantos e periferia continuam abertos. A proposta anterior de cerco geral e250células de conectores foi descartada. Nenhuma célula ou cor de piso alterada pelo helper. Zero novas gerações PixelLab; reserva20personagem intacta.

Backups pelo Editor: `Assets/_Recovery/BeforeCentralRouteBorders-20261027.unity` e, após detectar uma diferença durante a revisão, `Assets/_Recovery/CentralBordersCurrentReview.unity`. O segundo preserva o estado que estava aberto; não foi usado restaurador histórico.

## Validação

- Testes novos: RED0/2 por ausência do grupo; depois **2/2GREEN**. Referências, quatro braços, novos sólidos fora do piso claro/pátio/anel, aberturas laterais2×2, troca/reversão, contato e afastamento.
- Integração: primeira execução8/11. Os testes de mobiliário confundiam as8muretas adicionais com as34originais; passaram a identificar os45objetos pelo baseline de autoria. O teste de contato supunha aproximação sempre pelo sul, que outro vaso do mesmo conjunto pode ocupar; agora seleciona uma face com todo o volume varrido do jogador livre. Continua exigindo contato, bloqueio, afastamento e frente/trás para **todos** os sólidos.
- Nova integração: **11/11Village**, incluindo mobiliário, vegetação, água, luzes,493amostras de corredores2×2 e os novos40sólidos.
- Fontes: `tests-red.json`, `tests-green.json`, `tests-integration-first.json` e `tests-village.json` em `docs/evidence/village-route-borders`.

Snapshot semântico preserva poses, sprites Before, materiais, colliders,153ligações e3072células/cores. Foi necessário comparar pela mesma representação JSON usada no arquivo: tiposCLR de null/float geravam falso diferencial sem diferença serializada. Nenhum dado foi omitido para acomodar mudança física.

## Capturas e situação final

As capturas finais `before-central-south.png`, `after-central-south.png`, `after-central-west.png` e `after-overview.png` foram feitas em **Edit Mode**, conforme playing:false nosJSONs. Sustentam a composição estática; frames/tempos crescentes não comprovam Play. A primeira série estava emPlay, mas teve o enquadramento corrigido e foi substituída. Falta recapturar com guarda explícita de Play após resolver o alinhamento do piso. Inspeção mostra plantio apoiado em recipientes e muretas, espaços laterais amplos e piso central legível. Uma primeira captura teve o enquadramento sobrescrito por Camera.CopyFrom; o helper foi corrigido e as imagens refeitas antes da entrega.

Na última conferência, a cena estava dirty com o Tilemap do piso deslocado de(0;0) para(-0,33;-0,21), além da prévia After ainda ativa fora doPlay. Só o estado de apresentação foi devolvido aBefore; o deslocamento não foi sobrescrito. Foi solicitada a escolha do usuário entre restaurar o alinhamento ou manter o deslocamento e alinhar somente os novos grupos. O arquivo salvo da integração contém o alinhamento original; não alegar preservação final do Editor até resolver essa diferença.

Revisão independente e condição final em conclusão. O percurso histórico V2 previamente bloqueado permanece registrado; não houve regressão em mapas antigos, suíte integral, build de plataforma ou commit/push/merge.


## Revisão independente

Revisor confirmou1.361blocos anteriores do backup preservados no arquivo salvo: somente o Transform deVillageDressing ganhou um filho e o apresentador114bindings; conteúdo anterior íntegro. Piso salvo permanece(0;0). Nenhum defeito funcional confirmado. Achado importante: captura final éEditMode e precisa prova correta emPlay(CENT-05). Correção documental já feita, captura pendente da decisão do piso. Menor adiado: proposal.json ainda contém status histórico awaiting design approval; a aprovação/integração autoritativa está na spec final. Não houve segundo review ou publicação.


## Encerramento após decisão do usuário

O usuário escolheu «Restaurar o alinhamento original do piso(0,0)». Foi restaurado somente oTransform local desseTilemap, comUndo, de(-0,33;-0,21) para(0;0), sem reabrir/restaurar uma cena antiga. A validação completa passou:405objetos anteriores,153ligações e3072células/cores preservados. Cena final salva limpa emBefore e fora dePlay; detalhes/hash emfinal.json.

O achado importante da revisão foi resolvido: Capture agora recusa execução fora dePlay. As quatro imagens foram refeitas emPlay verdadeiro: frames13607→14976→15614→16399, tempos42,28→48,00→50,46→53,75s, todosplaying:true. O histórico de imagensEditMode acima descreve a tentativa descartada, não a entrega final. Capturas finais inspecionadas após a correção.

CritériosCENT01–05 atendidos no recorte central autorizado. Não houve geração adicional, alteração de configurações, commit/push/merge. O percurso histórico continua fora desta conclusão; nenhum mapa antigo oubuildfoi certificado. Próxima etapa solicitada: revisar animação do personagem aproveitando sprites existentes, começando por localizar/diagnosticarframes e configuração.
