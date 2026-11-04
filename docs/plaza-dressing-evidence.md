# Praça — composição artística das cinco regiões

Status: implementação aplicada, **composição visual rejeitada pelo usuário** por repetição excessiva do piso e preenchimento insuficiente. Verificação anterior interrompida para preparar a [correção de level design](specs/plaza-level-design-revision.md); não considerar esta entrega concluída. Spec [PLAZA-DRESS](specs/plaza-visual-dressing.md) e [plano](superpowers/plans/2026-10-22-plaza-visual-dressing.md) foram aprovados pelo usuário, respectivamente «Vamos continuar» e «Sim». Execução nativa no checkout `development`, com alterações locais preservadas e sem commit/push/merge.

## Mudança aplicada

Foram extraídos e importados **11 sprites novos Before**, com **71 instâncias** adicionadas exclusivamente em `Plaza/Environment/Dressing` na cena PlazaExplorationPrototype. Os cinco grupos são Fountain, Garden, Commerce, Investigation e Exit. Os 19 objetos de cenário anteriores permanecem presentes: total atual de 90 objetos de cenário com SpriteRenderer, além do player.

Comércio recebeu duas fachadas diferentes, caixas, barris e jardineiras; jardim recebeu arbustos/sebes secos, vasos, jardineiras e muro; fonte recebeu jardineiras e vasos; investigação recebeu vaso, sebe e muro; saída recebeu portão fechado e cercas laterais. Portas e portão são cenário estático, sem interação/transição ou sistema de desbloqueio.

## Arte e proveniência

[Catálogo dos recortes](plaza-dressing-slices.json): fonte/hash, retângulo medido com origem superior esquerda, dimensões, PPU, pivô, destino, tratamento e decisão. [Layout](plaza-dressing-layout.json): instâncias, footprints e pontos auxiliares do roteiro. Todos os recortes conservam RGB/alpha originais. Importação Single/Point, sem compressão/mipmaps, pivô na base e escala uniforme.

Os painéis `*-review.png` em [evidence/plaza-dressing](evidence/plaza-dressing/) mostram cada peça sobre branco, preto e piso. As fachadas usam PPU 48,5 e 49, com aproximadamente quatro unidades de altura em relação ao player de uma unidade. O portão usa PPU 110 para caber inteiramente na borda norte, preservando a aproximação em (0,21).

Recortes iniciais foram ajustados para retirar fragmentos vizinhos. A segunda fachada usa a quarta loja da fileira fria da prancha de arquitetura; o muro usa uma peça limpa da prancha de terreno. Mesa foi rejeitada por fragmentos de cadeira, e folhas por fragmentos de outra mancha. A borda opcional foi usada como o muro obrigatório, evitando duplicar o mesmo derivado. Nenhuma imagem nova foi gerada por IA nesta etapa. Os sprites de árvore reconstruídos na etapa anterior permanecem com sua proveniência original.

## Verificações automatizadas

- [EditMode](evidence/plaza-dressing/tests-editmode.json): 17/17, zero falhas/ignorados.
- [PlayMode](evidence/plaza-dressing/tests-playmode.json): 40/40, zero falhas/ignorados, incluindo os 37 casos anteriores e três novos testes sobre a cena salva.
- Antes da composição, os três novos testes falharam pela ausência da subárvore Dressing. Após aplicação, verificaram famílias/referências, rotas de duas unidades e contato/afastamento dos novos footprints.
- As rotas originais são consultadas na cena completa com caixa 2×2 a cada 0,5 unidade. Cada novo sólido também é copiado da cena real para física isolada e pressionado em quatro faces e diagonal: distância entre colliders >= -0,035; recuo >0,2 unidade. As consultas da cena completa e os testes físicos anteriores permanecem intactos.
- [Assets](evidence/plaza-dressing/assets-green.json) e [guardas](evidence/plaza-dressing/assets-guards.json): 11 imports válidos, hashes/PPU/pivôs corretos; destinos duplicados, hash de fonte errado e recorte fora da fonte são rejeitados antes de escrita.
- [Reexecução](evidence/plaza-dressing/safe-reruns.json): cena/metas não mudam numa chamada equivalente; cena suja é recusada. [Validador da base](evidence/plaza-dressing/base-validator-mutations.json): seis defeitos temporários continuam sendo rejeitados e os originais foram restaurados.

Comandos pelo Editor: `unity command run_tests --mode editor` e `--mode playmode --async_tests true`; autoria via `run_script` nos auxiliares PlazaDressingAssets/PlazaDressingSetup. Todas as chamadas incluem `--caller plugin --skill unity-cli`. Contagens acima são resultados concluídos, não somente submissões. Nenhuma mudança em código de gameplay foi necessária.

## Preservação e decisões de execução

Foi criado backup da cena/metas antes da composição, em Logs/PlazaDressing/Backup. O [snapshot dos objetos anteriores](evidence/plaza-dressing/original-objects.json) contém 204 registros de objetos/componentes e referências por GlobalObjectId. A comparação ignora somente a lista de novos filhos da subárvore de autoria; hierarquia, propriedades e referências anteriores precisam continuar iguais. Snapshot foi arquivado em docs para permitir validação após checkout sem depender de Logs.

Os catálogos/auxiliares antigos não foram reexecutados sobre os novos sprites. O validador da base foi delimitado para deixar a validação da subárvore Dressing sob responsabilidade de seu próprio validador. Asserções da base e rotas não foram afrouxadas. Os testes de contato anteriores passaram sem precisar da refatoração condicional prevista no plano.

O auxiliar de percurso usa Newtonsoft já instalado: a serialização Unity do tipo efêmero retornou pontos nulos, enquanto o parser por reflexão leu corretamente os dois desvios. A criação do teclado foi movida para depois da validação do roteiro. Uma tentativa de aproximação diagonal atingiu uma jardineira: o roteiro recebeu um ponto intermediário ao sul dela, sem mover objetos nem mudar a circulação exigida.

A sessão sem foco apresentou inconsistências entre o buffer Editor e o buffer Dynamic do Input System. O código instalado confirma que Update() pode escolher Editor quando Game View não tem foco. O auxiliar recebeu uma tentativa de despacho explícito em Dynamic e emulação de foco após esse update; isso não resolveu o percurso 4:3. O percurso 16:9 concluído usou cópia temporária das mesmas InputActions serializadas, restaurando as referências originais ao terminar. Nenhum asset de controles ou script de gameplay foi editado. Políticas de foco/background são temporárias e restauradas, assim como teclado/callbacks. Tentativas interrompidas e diagnósticos foram mantidos sob Logs; não contam como percursos concluídos. A causa completa e o roteiro 4:3 permanecem pendentes. Isso não substitui teste de teclado físico/foco real.

A [revisão independente](evidence/plaza-dressing/review.md) identificou uma lacuna nas guardas de reexecução: estados inativos, componentes desabilitados e rotação divergente eram aceitos. A regressão [RED](evidence/plaza-dressing/review-regression-red.json) demonstrou cinco aceitações indevidas; após a correção, [GREEN](evidence/plaza-dressing/review-regression-green.json) rejeita as cinco, sem salvar ou deixar a cena suja.

## Aceite visual e revisão

O percurso 16:9 completou 69/69 pontos (frames 1163 → 18708; 79,28 s; aspecto 1,7781955). Cena foi reaberta e o validador voltou a passar. A tentativa 4:3 chegou a 52/69 e outras tentativas foram interrompidas por inconsistência de entrada virtual; não há percurso 4:3 completo desta composição. Revisão independente e correção das guardas estão registradas acima. O usuário rejeitou o resultado artístico, independentemente desses testes: piso repetido e grandes vazios continuam sendo defeitos de composição.

A inspeção foi encerrada, preset original restaurado, runInBackground=false, Edit Mode com cena limpa e dois dispositivos originais presentes. A próxima revisão começa pelo blockout e materiais, conforme a nova referência; não é continuação da distribuição esparsa anterior.

## Limites e pendências

A composição demonstra a integração desta rodada de imagens; pavimentação, fachadas e distribuição ainda são de protótipo. Comércio não abre, portão não desbloqueia, não há NPCs/pistas/diálogos/memórias integrados. O teste humano de teclado permanece pendente conforme resposta anterior «Vou testar depois». Versionamento pela equipe permanece pendente.
