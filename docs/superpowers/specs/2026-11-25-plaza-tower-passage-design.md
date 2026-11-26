# Passagem da Praça para a Torre — desenho curto

Data: 2026-11-25
Status: **aprovado pelo usuário em 2026-11-25**. O usuário escolheu a passagem na Praça, liberada por Música, sugeriu o sul da Praça para afastá-la do acesso à Cafeteria e aprovou iniciar o jogador entre Caio e a fonte. A coordenada exata será calibrada no Editor conforme os critérios abaixo.

## Intenção

Resolver P1 do PR #22: permitir chegar à Torre pelo jogo após recuperar a memória Música na Cafeteria. Preservar a porta atual como passagem livre entre Praça e Cafeteria, nos dois sentidos.

## Base verificada

- `PlazaTerrainV2Prototype` tem `ClosedGate` (`MemoryGate` de Amizade) e `GateExit` (`Door` para `Cafeteria`, chegada `from_plaza`).
- `Cafeteria` usa sua `EntranceDoor` para retornar à Praça; `SceneTravelSession` transporta pistas e memórias, e `SceneArrival` posiciona o jogador no destino.
- A Praça possui um marcador `from_cafe`. A Torre possui `EntranceThreshold` e jogador perto da entrada sul, mas não possui `SceneArrival`.
- A Praça tem eixo sul livre em direção à borda (`spawn` histórico em `(0,-18)` e eixo em `x=0` até `y=-22`). A borda sul foi fechada por decisão anterior do usuário; a passagem proposta exige uma abertura controlada nessa borda, sem abrir o restante do perímetro.
- Na cena atual, Caio está aproximadamente em `(-20.69, 4.14)`, a fonte central em `(-0.11, -2.05)` e o `PlazaPlayer` começa em `(0, -18)`. O retorno da Cafeteria usa o marcador `from_cafe` em `(0, 20.5)`, separado do spawn padrão.
- `Assets/Scripts/Investigation/MemoryGate.cs` já troca a apresentação do portão e o bloqueador 2D quando a memória vinculada é recuperada. `SceneExit` só atravessa se o portão referenciado estiver aberto.
- Há mudanças locais do usuário em `.vscode/settings.json`, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/EditorBuildSettings.asset` e uma imagem de evidência. Devem ser preservadas.

## Abordagens

1. **Passagem independente na Praça — escolhida pelo usuário.** Segundo `MemoryGate` ligado a `Memory_music`, com instância do prefab `Door` apontando para `Tower`. Mantém intacta a rota Praça ↔ Cafeteria e usa o estado já transportado.
2. **Saída da Cafeteria para a Torre — descartada pelo usuário.** Mudaria o papel da porta de retorno e separaria a progressão do hub da Praça.

## Proposta de implantação

- Colocar a nova passagem no eixo sul da Praça, aproximadamente em `x=0`, distante do portão norte da Cafeteria. Manter o ponto inicial do jogador fora do trigger. Abrir uma travessia apenas na largura do novo portão, ajustando pelo Unity Editor a apresentação e os colisores da borda sul; o restante do perímetro continua fechado. A antiga captura `docs/evidence/plaza-narrative-assets/south-gate.png` serve somente como referência de composição, não como estado atual da cena.
- Mover somente o **spawn padrão** do `PlazaPlayer` para uma área caminhável entre Caio e a fonte, tomando `(-10.4, 1.0)` como ponto inicial para calibração no Editor. O início pela cena ou pela tela de título usa esse ponto; o retorno da Cafeteria mantém `SceneArrival.from_cafe` no norte. Confirmar enquadramento da câmera, ausência de sobreposição física e rotas livres até Caio, pistas e ambos os portões.
- Usar um portão com apresentação fechada no Before e aberta no After da **memória Música**. A transformação da Praça por Amizade não abre esse segundo portão. Enquanto fechado, o jogador não atravessa; ao examiná-lo, recebe uma fala curta em português indicando que falta recuperar Música.
- Instanciar `Door` com `SceneExit` para `Tower`, ligado ao novo `MemoryGate`, ao `SceneFader` e ao `InvestigationState` da Praça. Transportar o estado por `SceneTravelSession` e indicar chegada `from_plaza`.
- Adicionar em `Tower.unity` um `SceneArrival` com marcador `from_plaza` na entrada sul, dentro do salão e fora de qualquer trigger, preservando o spawn padrão ao abrir a Torre diretamente.
- Manter `ClosedGate`/`GateExit` existentes e `PlazaReturnDoor` da Cafeteria sem mudança funcional. A correção cobre **Praça → Torre**; uma rota de retorno da Torre não foi solicitada.
- Editar cenas e assets serializados somente pelo Unity Editor ou ferramenta Unity suportada, preservando GUIDs e `.meta`. Não alterar pacotes, pipeline nem configurações globais.

## Critérios de aceite aprovados — S06-ENTRY

1. Sem Música recuperada, inclusive depois de recuperar Amizade, o novo portão sul permanece fechado, mostra seu texto de bloqueio e impede passagem física e `SceneExit`; o restante da borda sul continua sólido.
2. Após recuperar Música na Cafeteria e voltar à Praça, o novo portão aparece aberto e permite entrar na Torre. O jogador chega dentro do salão, sem troca automática de cena nem sobreposição com colisores.
3. Pistas e memórias descobertas permanecem no `InvestigationState` da Torre. Abrir `Tower.unity` diretamente usa o spawn padrão.
4. Praça ↔ Cafeteria continua funcionando antes e depois de Música; o portão de Amizade e a saída atual não mudam de destino.
5. Ao iniciar diretamente na Praça ou pela tela de título, o jogador aparece em espaço livre entre Caio e a fonte, com câmera válida e sem acionar passagens; ao voltar da Cafeteria, continua chegando no marcador norte `from_cafe`.
6. Em Unity 6000.5.9f1, testes EditMode/PlayMode e percurso real cobrem bloqueio, recuperação, transição, chegadas, novo spawn e ausência de referências quebradas/erros de Console. Registrar resultados e limitações; não marcar o requisito concluído sem essa evidência.

## Limites

Esta correção não altera pistas, memória ou final da Torre, nem resolve a divergência narrativa P2 apontada na revisão do PR #22.
