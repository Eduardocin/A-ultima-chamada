# Consolidação da development antes de main — desenho

Data: 2026-11-12. Status: aprovado para o escopo de aposentadoria; decisões de layout V2 seguem pendentes.

## Intenção

Preparar `development` para uma integração mais previsível em `main`, aposentando cenas antigas, retirando testes presos a cenas obsoletas e atualizando expectativas de layout V2. O objetivo é manter cobertura para comportamentos e rotas que ainda fazem parte do jogo.

## Fatos verificados

- A cena ativa de gameplay é `PlazaTerrainV2Prototype`; `Foundation.unity` não consta na lista atual de cenas de build.
- O usuário decidiu manter `SampleScene` e `Title` e aposentar somente `NarrativaTeste` entre essas cenas adicionais. `SampleScene` está configurada como `templateDefaultScene`. `NarrativaTeste` não aparece na lista de build nem tem referências textuais por GUID no código/configuração pesquisados.
- `Title.unity` permanece na posição zero do Build Settings. A V2 inicia nela após o vídeo introdutório; Pause e `CafeteriaEmBreve` retornam a ela. `Ui04SceneTests` valida esses fluxos. Essa navegação e a cena Title ficam preservadas nesta consolidação.
- `FoundationSceneTests` e `FoundationRoomTests` carregam `Foundation.unity`. `FoundationPrefabTests` tem um teste que verifica as instâncias dessa cena e outros que verificam prefabs, Input Actions e diálogo persistente.
- Scripts de movimento, entrada e interação desenvolvidos para a Foundation também aparecem no fluxo V2; apagar todos os testes com “Foundation” no nome poderia remover cobertura de comportamento ainda utilizado.
- S01-INTG e o aceite de sprint 1 são históricos e descrevem a Foundation como entrega da fundação; a spec UI04 posterior reserva sua remoção/refatoração para esta atividade. A direção atual do usuário é remover a cena não utilizada.
- `docs/qa/bugs.md` identifica BUG-003..011 como expectativas ligadas a specs antigas, e BUG-001/002 como possíveis bloqueios de percurso. A mesma lista registra falhas de suíte anteriores a esta integração; não representa uma execução atual.
- A spec UI04 deixou a refatoração de cenas e testes antigos para esta atividade.
- O checkout tem alterações locais não relacionadas a esta proposta. Arquivos binários rastreados por LFS não puderam ser distinguidos com uma verificação Git normal devido ao filtro LFS/temp local. Essas alterações devem ser preservadas e excluídas de qualquer limpeza sem revisão explícita.

## Abordagens consideradas

1. **Limpeza conservadora:** remover somente `NarrativaTeste` e testes diretamente dependentes dela, adiando a consolidação da Foundation e os testes V2 antigos.
2. **Consolidação completa — escolhida pelo usuário:** aposentar `Foundation` e `NarrativaTeste`; revisar testes da Foundation e expectativas de layout V2 contra specs e decisões posteriores, mantendo as cenas `SampleScene` e `Title`, seus usos e a navegação UI04 atual.
3. **Manter tudo e documentar falhas conhecidas:** não reduz a dívida nem atende ao pedido de tirar os testes obsoletos.

## Escopo proposto

### CONS-01 — Cena Foundation

Tratar a indicação do usuário e a spec UI04 como aposentadoria da Foundation para o fluxo atual. Confirmar referências por caminho e GUID em cenas, prefabs, build settings, código e ferramentas de Editor. Remover `Assets/Scenes/Foundation.unity` e seu `.meta` juntos quando a auditoria confirmar que não há dependência ativa. Remover assets de suporte exclusivos da cena, como `Assets/Art/Placeholders/FoundationWall.asset`, somente depois de confirmar que não há dependências ativas. Preservar prefabs, scripts, Input Actions e dados ainda consumidos por cenas atuais ou por testes de contrato reutilizáveis. Aposentar auxiliares de autoria usados exclusivamente para gerar/alterar a cena Foundation, preservando `FoundationAssetSetup` e `FoundationSetup` se necessários para conteúdo ou controles compartilhados. Atualizar README/documentação ativa para não instruir o usuário a abrir a Foundation como fluxo principal; manter registros de sprint 1 como histórico e anotar que S01-INTG não é critério de release da linha atual.

### CONS-02 — Testes vinculados à Foundation

Classificar cada caso como (a) teste de conteúdo exclusivo da cena, (b) contrato de asset reutilizável, ou (c) comportamento compartilhado. Apagar (a) quando não houver fluxo atual que o substitua; manter (b) se o asset continuar em uso; manter ou migrar (c) para fixture isolada ou cena atual se o comportamento seguir relevante. Evitar remover uma classe inteira apenas pelo nome.

### CONS-03 — Expectativas de layout V2

Para BUG-003..011, registrar numa matriz a expectativa atual, sua fonte normativa mais recente, a decisão aprovada que a substitui (quando existir), o resultado esperado e o destino do teste: manter, atualizar ou remover. Alterar uma spec ou teste só com evidência de decisão aprovada; divergências sem decisão ficam explícitas para o usuário/equipe, sem mudar a cena para satisfazer um teste antigo nem enfraquecer um critério silenciosamente.

| Bug/teste | Evidência normativa posterior | Direção preliminar para a matriz |
| --- | --- | --- |
| BUG-003 — caminho do Jardim | GROUND-01/05 e JAR-04 preservam caminhos; JAR-02/03 adicionam dois jardins localizados | Manter a circulação como regra. Confirmar se a célula verde indicada é uma exceção de composição aprovada ou uma regressão. |
| BUG-004 — sete canteiros | FULL-02 aprova sete; JAR-02/03 acrescentam dois jardins explicitamente | Propor atualizar a regra de contagem para distinguir os sete canteiros originais dos dois jardins adicionados, sem trocar a regra por um número cego de conectividade. |
| BUG-005 — dois arbustos | FULL-03 é anterior; VILA-02/03 e JAR-02/03 aprovam vegetação adicional usando famílias existentes | Remover a contagem global de dois. Preservar whitelist/qualidade dos tipos aprovados e evitar reintroduzir assets rejeitados. |
| BUG-006 — fonte e árvores | FULL-05 pede pares Before/After para a fonte e árvores; README/evidência de 2026-11-01 registra 62 árvores | Atualizar a cobertura para verificar todos os objetos atuais e reversibilidade; confirmar o inventário atual pelo Editor antes de fixar contagem. |
| BUG-007 — Wall3 | MOB-01 exige pares para os 11 bancos e 34 muretas; ADR-009 aprova esses pares | Manter; não é expectativa obsoleta. Investigar a ligação que não troca. |
| BUG-008 — aberturas centrais | CENT-02 exige aberturas amplas e corredores livres 2×2; não fixa largura nominal de 12 | Manter circulação 2×2 e aberturas aprovadas; não preservar um limiar 12 sem fonte normativa. Confirmar amostras com usuário/equipe. |
| BUG-009 — prédios | BLD-04/05 especifica espaçamento mínimo e collider somente na base | Manter; verificar a cena e ajustar a cena se a regra vigente for violada. |
| BUG-010 — posições/rotas da decoração | VILA-01/06 estabelece baseline da execução e circulação; edições posteriores do usuário devem prevalecer sobre baselines históricos | Substituir manifesto antigo pelo baseline vigente apenas com evidência confiável; manter o contrato de rota/collider. Confirmar quais posições são a referência atual. |
| BUG-011 — móveis e pares | MOB-01 exige 11 bancos e 34 muretas com pares; ADR-009 aprova os 45 objetos | Manter contratos de completude, pares e reversibilidade. Atualizar somente a fonte da lista se ela for um manifesto histórico, não a quantidade aprovada sem nova decisão. |

As direções preliminares não são critérios aprovados. Qualquer linha sem correspondência inequívoca entre estado atual e decisão normativa deve ser levada à equipe antes de alterar spec, cena ou expectativa.

### CONS-04 — Rotas e integração

Manter cobertura dos contratos aprovados de circulação, física e interação na V2. BUG-001/002 exigem reprodução no estado atual antes de serem considerados defeitos ou testes obsoletos; expectativas P1 de rota não serão removidas apenas por serem inconvenientes ou antigas. Se confirmados, corrigir o bloqueio conforme contrato vigente e preservar teste de regressão.

### CONS-05 — Integridade de release

Validar cenas incluídas no build, referências de assets, ausência de scripts faltantes, Console e fluxo manual na cena atual. Registrar baseline de testes antes da poda e relatório depois, discriminando testes removidos, migrados, corrigidos e ainda falhando. Nenhuma contagem de aprovação será declarada sem execução real no Unity 6000.5.9f1.

### CONS-06 — Aposentadoria de NarrativaTeste

Revisar testes que carregam, referenciam ou validam conteúdo exclusivo de `NarrativaTeste`, classificando-os como teste específico da cena, contrato de asset reutilizável ou comportamento compartilhado. Remover testes específicos apenas quando o fluxo não tiver mais uso; preservar ou migrar cobertura de contratos e comportamentos que continuem relevantes. Remover também a opção/função de autoria que recria exclusivamente `NarrativaTeste`, sem eliminar as operações de `NarrativeContentSetup` que atualizam diálogos ou importam sprites ainda necessários. Remover `Assets/Scenes/NarrativaTeste.unity` e seu `.meta` somente após conferir dependências serializadas pelo Editor. Preservar diálogos, scripts e outros assets ainda usados pelas cenas atuais. Manter a documentação de revisão histórica sem apresentá-la como fluxo ativo. `SampleScene`, incluindo sua configuração `templateDefaultScene`, permanece. `Title`, a primeira cena do Build Settings, o vídeo introdutório, `TitleMenu`, o retorno da pausa e da Cafeteria e os testes UI04 permanecem sem alteração.

## Fora de escopo

- Refatoração arquitetural geral, mudanças de gameplay ou arte não necessárias à consolidação.
- Atualização do Editor, pacotes, pipeline ou configurações globais sem relação com a aposentadoria. `EditorBuildSettings` e `templateDefaultScene` permanecem inalterados; só serão tocados se a auditoria do Editor revelar uma referência direta a `NarrativaTeste`.
- Remoção de `PracaTeste`, `SampleScene`, `Title` ou de outros protótipos não nomeados pelo usuário.
- Correção de bugs visuais P2 sem relação com contrato de layout/teste.
- Merge ou publicação em `main`.

## Restrições e preservação

- Seguir `AGENTS.md`: assets de Unity e `.meta` juntos; cenas e assets serializados editados pelo Unity Editor/ferramenta suportada; preservar alterações locais e o stage do usuário.
- Não classificar arquivos LFS como lixo com base em diferenças de ponteiro/smudge.
- Não marcar itens do backlog concluídos sem evidência e registrar limitações de execução.

## Decisões ainda necessárias

O pedido atual confirma a aposentadoria da cena Foundation; o critério S01-INTG será mantido como histórico, sem exigir a cena na linha atual. A direção de remover a cena e retirar o aceite antigo do gate de release fica explícita na matriz de consolidação.

O usuário esclareceu que `SampleScene` e `Title` devem permanecer e que apenas `NarrativaTeste` será aposentada entre as cenas adicionais. Assim, Build Settings, template default, fluxo de início, vídeo introdutório, pausa e retorno da Cafeteria permanecem inalterados; referências serializadas e testes dependentes de `NarrativaTeste` serão revisados antes de removê-la.

Permanecem sem decisão normativa inequívoca: BUG-003 (grama sobre rota na célula indicada), BUG-006 (contagem exata do inventário atual) e BUG-008 (se há largura nominal aprovada além de corredores 2×2). BUG-010 requer novo baseline confiável para posições; se o Editor não puder comprovar a autoria atual, parar e pedir confirmação antes de atualizar o manifesto. Em BUG-004/005/011, as specs posteriores indicam como atualizar os contratos; a implementação ainda deve verificar os objetos atuais e apontar qualquer conflito concreto antes de editar expectativas.

## Aprovação

O usuário aprovou a execução da consolidação completa (“vamos executar”), incluindo a aposentadoria de `Foundation` e `NarrativaTeste`, a revisão dos testes ligados a essas cenas e a preservação de `SampleScene` e `Title`. Esse é o escopo implementado e registrado no plano de execução.

As propostas preliminares de atualização de expectativas de layout V2 não foram tratadas como decisões aprovadas. BUG-003, BUG-006, BUG-008 e BUG-010 continuam pendentes conforme as questões acima; mudanças de cena ou de critérios para esses itens exigem decisão normativa da equipe. Depois da execução, o usuário autorizou abrir uma PR de `development` para `main`; o commit e o push da consolidação devem incluir somente seus arquivos, preservando as demais alterações locais.
