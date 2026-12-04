# PixelLab — animações da revisão da Torre

## Preparação

Entrada `bell-source.png`: derivado transparente de 256 × 256 da arte existente, com eixo em (128,22). Originais preservados; recorte e proporção em `bell-source.json`. As chamadas usaram o mesmo quadro de referência inicial/final.

## Sino, candidato 1

Ferramenta `animate_image_pixminimax`, 16 quadros solicitados, 17 retornados incluindo a entrada, seed 1162026. Job `ee42e899-01e4-4b1a-a3aa-62081b7a2be3`.

Movimento solicitado: um ciclo completo de oscilação pendular para frente em direção ao observador e para trás em profundidade, preso no eixo superior em (128,22), mantendo desenho da árvore, identidade do metal e câmera imóvel. Boca inferior muda de perspectiva; desaceleração nas extremidades e retorno à pose vertical. Sem translação lateral, rotação plana, suporte, partículas ou fundo.

O resultado mudou o acabamento. Após autorização explícita do usuário para essa variação, foram selecionados os índices consecutivos 3 a 10: um ciclo em profundidade, sem a transição inicial de estilo. Reprodução a 6 FPS. O primeiro quadro de entrada não é repetido na emenda. Arquivos, contato e seleção constam do manifesto.

## Sino, candidato 2

Ferramenta `animate_image`, 8 quadros solicitados, 9 retornados incluindo a entrada, seed 1162027. Job `88663d28-cd6b-436a-963d-9b48c2935632`.

Movimento solicitado: ciclo sutil de sino para frente/trás em profundidade, mantendo eixo, dourado pintado, sombreamento suave e árvore; sem alteração de estilo, cor vermelha, câmera, crescimento ou deslocamento lateral. Rejeitado porque o resultado quase não evidenciou a mudança de perspectiva e introduziu deformação lateral.

## Efeitos locais

Criados no PixelLab VFX Workbench, sem modelo generativo adicional ou alteração dos suportes:

- Chama: preset `flame`, 48 × 76, 8 quadros, 10 FPS; largura 14, altura 30, núcleo 5 e quantidade de brasas 0. Recorte técnico preserva o ponto de apoio do export.
- Flor: somente a parte `twinkles`, tamanho 0,5 e quantidade 0,4, paleta arcane, ciclo de 12 quadros a 12 FPS. Nenhum círculo mágico/runa do preset-base foi importado.
- Motes: primeira exportação `orbit_motes` mostrou pontos grandes demais em jogo. Substituída por receita própria de 256 × 144, 24 quadros a 12 FPS, origem (128,72), camera tilt 0,40, paleta arcane. Camadas: particles/orbit, count 8, radius 104, size [1,2], plane ground; particles/twinkle, count 4, radius 96, size [1,2], plane ground. Sem símbolos ou plataforma. Mesma sequência usada na plataforma e na ressonância, com escala/fase próprias.

IDs permanentes da galeria, metadados de exportação e parâmetros de importação estão em `generation-manifest.json`, `vfx-source/` e `sequences.json`. Nenhum arquivo de instruções recebido no export foi executado.
