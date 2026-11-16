# Spike — água da fonte em Unity puro

Data: 2026-10-26. **Experimento descartável concluído; sem integração definitiva.** O usuário aprovou a proposta da [spec do spike](specs/aurora-fountain-water-spike.md) nesta sessão.

## Resultado e recomendação

A combinação de brilho superficial mascarado e poucas gotas é viável com os recursos existentes do Unity. O movimento é discreto na escala normal de jogo e mais perceptível na aproximação. A recomendação do agente é manter essa abordagem como candidata e avaliar o resultado visual antes de propor sua integração à praça. Não há necessidade demonstrada de serviço externo para este efeito.

As duas fontes usam o mesmo sprite After original: estática à esquerda, efeito à direita. A comparação usa material unlit nas duas bases para isolar a água, fundo simples e ortho 7,5 (escala normal) ou 4,4 (aproximação). Isso não comprova ainda o resultado com a iluminação da praça nem orçamento de performance em produção.

- [Comparação animada aproximada](evidence/fountain-water-spike/comparison-detail.gif).
- [Comparação animada na escala normal](evidence/fountain-water-spike/comparison-normal.gif).
- [Máscara de inspeção da água](evidence/fountain-water-spike/water-mask.png).
- [Validação, contagem de frames e hashes](evidence/fountain-water-spike/validation.json).

## O que foi construído

- Cena aditiva `Assets/Experiments/FountainWaterSpike/FountainWaterSpike.unity`, identificada como descartável.
- Overlay com shader URP 2D sobre o sprite original. Regiões elípticas das três bacias e a pigmentação azul da própria imagem restringem os brilhos à água; não se distorce ou regrava o sprite.
- Três emissores de partículas 2D esparsos: bacia superior e duas bordas da bacia central. Movimento no plano XY, eixo Z zerado. Nenhum collider novo.
- Dois shaders e três materiais exclusivos do experimento; auxiliar autocontido em `AgentScripts/FountainWaterSpike.cs`.

## Verificação no Editor

Unity 6000.5.9f1 e URP 17.6.0 existentes. Sem instalação de pacotes ou serviço externo.

| Checagem | Evidência |
|---|---|
| Compilação dos shaders | `ShaderUtil.ShaderHasError` falso para os materiais da comparação |
| Aproximação | 72 frames, frames do jogo 104→277, 5,92 s de avanço real |
| Escala normal | 72 frames, frames do jogo 16598→17089, 5,92 s de avanço real |
| Exportação | GIFs com 72 frames e duração total de 6 s, 960×540 |
| Comparação de movimento | Nenhum pixel mudou no lado estático entre os frames comparados; diferenças presentes somente no lado animado |
| Partículas | 8 gotas ativas na amostragem registrada; Play Mode sem pausa |
| Console após correção | Nenhum erro novo depois da correção das curvas das partículas |
| Preservação | Sete arquivos protegidos com SHA-256 idêntico, incluindo cena entregue, sprite/meta, ProjectSettings e pacotes |

A primeira tentativa pausou no frame 12 porque as curvas X/Y usavam dois valores e Z usava valor único; o Unity exige o mesmo modo nos três eixos. Z foi corrigido para dois valores iguais a zero. A tentativa sem movimento foi descartada; somente as duas gravações concluídas servem como evidência.

O Console histórico foi preservado. Os erros anteriores da tentativa inicial e de testes antigos não foram apagados para produzir uma aparência de Console limpo.

## Preservação e estado final

A praça já estava com alterações não salvas no Editor quando o spike começou. O auxiliar salvou uma cópia de segurança pelo próprio Editor; o caminho está em `setup.json`/`validation.json`, dentro de `Assets/_Recovery/`. A cena original não foi sobrescrita e continua carregada com seu estado não salvo preservado. A cena experimental foi criada aditivamente e está salva.

Ao terminar, o Editor saiu de Play Mode e a opção temporária de execução em segundo plano foi restaurada. Cena da praça, fonte original, configurações e manifesto de pacotes passaram pela verificação de hashes novamente.

## Limites e próxima decisão

### Revisão — água visivelmente caindo (WATER-SPIKE-05)

O usuário considerou que havia movimento sem queda legível e pediu água caindo. A cópia experimental agora tem quatro filetes contínuos, dois da bacia superior para a central e dois da central para a inferior. As faixas luminosas percorrem os filetes de cima para baixo; pequenos anéis aparecem na água de recebimento. Os três emissores foram reposicionados e usam velocidade Y entre −0,95 e −0,7, com Z zerado.

- [Nova comparação aproximada com queda](evidence/fountain-water-spike/comparison-falling-detail.gif).
- [Nova comparação na escala normal](evidence/fountain-water-spike/comparison-falling-normal.gif).
- [Validação da revisão](evidence/fountain-water-spike/validation-falling.json).

As duas gravações têm 72 frames e 6 s; o lado estático permaneceu idêntico entre os frames comparados. Shaders compilados, nenhuma colisão adicionada, nenhum erro novo após a inclusão da queda e os sete hashes protegidos continuam iguais. A gravação de execução registrou nove gotas ativas, com movimento descendente. Os GIFs são registros do efeito Unity, não animações importadas para o jogo. A versão inicial foi mantida nos arquivos anteriores para comparação.

A máscara é ajustada especificamente a este sprite; não é um sistema genérico para qualquer fonte ou atlas. A iluminação e o custo no mapa de produção precisam de avaliação própria se o usuário quiser manter o efeito. Este spike não altera Before, gameplay, colisões, diálogo, memória ou progressão.

Nenhum commit, push, PR ou merge nesta etapa. O resultado permanece experimental até nova aprovação. O usuário pode aprovar uma proposta de integração, pedir ajustes visuais ou descartar a abordagem; o código do experimento não se torna implementação de produção automaticamente.
