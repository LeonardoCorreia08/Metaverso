# ISS — modelo externo NASA

## Arquivo de origem

Modelo 3D da International Space Station disponibilizado pela NASA Visualization Technology Applications and Development (VTAD).

- Formato escolhido para Unity: glTF Binary (`.glb`).
- Arquivo esperado: `ISS_stationary.glb`.
- O arquivo USDZ é uma alternativa para fluxos Apple/AR e não deve ser importado junto com o GLB neste projeto.

## Instalação local do modelo

O binário original não é incluído neste commit. Copie o arquivo baixado da NASA para esta pasta, mantendo exatamente o nome:

`Assets/Models/ISS/ISS_stationary.glb`

A dependência Unity glTFast (`com.unity.cloud.gltfast`) foi adicionada ao `Packages/manifest.json` para permitir a importação de `.glb` no Editor. Aguarde o Package Manager concluir a instalação e o Unity importar o modelo. O arquivo deve aparecer como asset 3D na janela Project.

## Integração planejada

1. Manter `Assets/Scenes/ISS.unity` como ambiente interno explorável.
2. Usar o GLB como representação externa da estação na experiência do Sistema Solar.
3. Posicionar e dimensionar o modelo somente após inspecionar seus bounds e orientação no Unity; não assumir escala em metros sem validar o arquivo.
4. Manter o exterior e o interior como ambientes/representações separados para evitar carregar a geometria externa completa durante a exploração interna.
5. Validar materiais, iluminação, colisões e desempenho em desktop antes de habilitar o modelo em XR.

## Créditos

NASA Visualization Technology Applications and Development (VTAD). Preserve os créditos e os termos de uso apresentados na página original de download da NASA.
