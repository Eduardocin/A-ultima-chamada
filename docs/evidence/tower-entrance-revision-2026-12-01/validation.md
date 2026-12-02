# Entrada da Torre e inspeção do sino — 2026-12-01

Requisitos: S06-RETURN-REV e S06-ENDING-ALTAR. Unity Editor 6000.5.9f1, cena Tower em Play Mode.

- A abertura recebeu um arco de pedra e dois degraus baixos, com centro transparente sobre o piso existente. O par novo foi inspecionado em [captura Before](before.png) e [captura After](after.png): lanternas apagadas/discretas antes e acesas após Memory_tower. Os PNGs originais de EntranceThreshold permanecem intactos.
- Na frente do altar, PlayerInteraction selecionou SceneEndingInteractable com o prompt “Examinar sino” antes da memória. A interação abriu a fala Before e, ao fechá-la, o prompt continuou “Examinar sino”.
- Após recuperar Memory_tower, o prompt inicial continuou “Examinar sino”. A interação abriu a fala After; ao fechar o diálogo, mudou para “Concluir a história”. A segunda interação carregou Ending.
- A travessia pelo centro do novo arco com Memory_tower recuperada carregou PlazaTerrainV2Prototype e posicionou Elias em (0, -21.10); o collider e gatilho existentes não foram modificados. O retorno antes da memória e a reentrada também tinham sido verificados na revisão anterior.
- Auditoria final em Edit Mode: Tower salva sem alterações pendentes, zero scripts ausentes, zero referências vazias no arranjo de sprites, exatamente um binding para SouthEntranceArch (Before/After), zero scripts ausentes, diálogos Before/After e DialogueController vinculados. Console sem entradas ao final; compilação dos scripts sem erros.

Limite: a travessia e a interação foram exercitadas por scripts no Play Mode, reposicionando o Rigidbody2D e chamando PlayerInteraction.TryInteract; não foi usado teclado físico nesta validação.

## Ajuste de profundidade e escada sul

- O arco `SouthEntranceArch` passou à ordem de desenho 9100, acima dos seis segmentos do muro (9000). Sua posição foi ajustada para `(0, -7.45)` para mostrar a escada dentro da câmera sem deslocar o muro.
- Três degraus rasos adicionais (`SouthExitStep_1..3`) usam recortes da soleira original dos respectivos sprites Before e After, sem modificar os PNGs. Estão centrados no corredor e avançam para o sul; não possuem colliders.
- Capturas no Play Mode: [Before com escada](before-stairs.png) e [After com escada](after-stairs.png). O estado After foi acionado por `InvestigationState.TryReconstruct` com as pistas exigidas, e `PlazaNarrativePresentation` trocou o par de sprites.
- Auditoria em Edit Mode: 71 bindings de sprites, nenhum renderer ou sprite Before/After ausente; arco e três degraus presentes, com ordens 9100–9103. Compilação sem falha. Um erro do Console ocorreu apenas ao tentar salvar uma captura em caminho com `..`, rejeitado pela ferramenta; as capturas foram refeitas por caminho válido. Nenhum erro de gameplay foi observado após isso.

Limite desta revisão: a travessia física não foi repetida; os degraus novos são apenas visuais e o gatilho/colliders da passagem permaneceram como estavam.

## Recorte do piso após a escada

- O retângulo era piso do `TowerGround` revelado pela abertura sul da malha `Exterior.asset`, cuja borda inferior estava em `y = -11.10`. A borda foi encurtada para `y = -9.92`, logo abaixo do último degrau, sem apagar tiles nem alterar colliders ou o gatilho de retorno.
- Conferência visual na Scene View: [Before](before-floor-trim.png) e [After](after-floor-trim.png). O estado After foi acionado em Play Mode por `TryReconstruct` após descobrir as pistas exigidas. A mesma malha de recorte vale para ambos.
- O Console não registrou novos erros durante a revisão. A travessia para a Praça não foi repetida, pois o gatilho e a física não foram modificados.
