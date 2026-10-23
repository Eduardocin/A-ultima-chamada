# Praça — organização dos originais

## Escopo autorizado e executado

O usuário solicitou mover `C:\Users\Eduar\Downloads\assets` para a estrutura do jogo. Os 7 PNGs foram transferidos para `Assets/Art/Environment/Plaza/Source`, com nomes e conteúdo originais preservados. Não havia arquivos `.meta` na origem.

Critério desta transferência: preservar todos os arquivos byte a byte. O manifesto `plaza-source-manifest.json` registra nomes, tamanhos e SHA256 calculados antes da movimentação e conferidos no destino. A pasta original deixou de existir após a transferência.

`Tileset da Praça de Aurora.png` e `Tileset da Praça de Aurora-1.png` possuem o mesmo SHA256. Ambos foram preservados conforme o pedido de mover a pasta inteira.

## Diagnóstico e limites

O checkout contém `SampleScene`, mas não contém `PracaTeste`, `StateSpriteSwap` ou `MemoryGate` mencionados no texto de referência. A referência não corresponde à integração atualmente disponível neste checkout.

Esta etapa organiza fontes; não certifica sprites reutilizáveis nem conclui o aceite visual do anexo. Não foram feitos recortes, alterações de cena, configurações de importação, prefabs ou mudanças de gameplay.

O Editor não foi executado nesta transferência. A geração dos `.meta` e a validação da importação no Unity permanecem pendentes; não foram escritos arquivos serializados manualmente. Os assets e seus `.meta` gerados pelo Editor devem ser versionados juntos pela equipe.

Atualização de 2026-10-22: as pendências acima descrevem o momento da transferência. Na etapa posterior autorizada, o Editor gerou os `.meta`, importou sete derivados e criou a cena separada PlazaArtPrototype. A validação executada e os limites atuais constam em [evidências do protótipo](plaza-art-prototype-evidence.md).

## Integração futura proposta

1. Inspecionar visualmente os PNGs em `Source`, verificando transparência, espaçamento e viabilidade dos recortes.
2. Registrar na spec da Praça os elementos aproveitáveis, escala e critérios visuais; revisar as decisões antes de implementar comportamento.
3. Após aprovação, preparar somente as pastas utilizadas em `Plaza`, gerar sprites pelo fluxo suportado e configurar importação no Editor.
4. Construir uma variante visual preservando `SampleScene`; integrar transformações apenas quando os sistemas correspondentes estiverem disponíveis e especificados neste checkout.

Nenhuma etapa futura está marcada como concluída. As alterações locais preexistentes de ProjectSettings foram preservadas.
