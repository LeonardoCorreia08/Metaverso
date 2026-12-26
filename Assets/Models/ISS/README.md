# ISS — modelo externo NASA

Modelo 3D da International Space Station disponibilizado pela NASA Visualization Technology Applications and Development (VTAD).

## Arquivo necessário

- Formato principal: glTF Binary (`.glb`).
- Nome esperado: `ISS_stationary.glb`.
- O modelo USDZ é a alternativa para fluxos Apple/AR; não importe os dois formatos simultaneamente.

O binário GLB não é armazenado neste repositório. Baixe o GLB na página original da NASA e copie-o para esta pasta. O arquivo deve ficar exatamente em:

`Assets/Models/ISS/ISS_stationary.glb`

O projeto mantém um arquivo `.meta` com o GUID esperado pelo Prefab e pela cena. Não apague ou regenere esse arquivo depois de copiar o GLB. A preservação do GUID é necessária para manter as referências do Unity.

## Prefab e cena

- `ISS_Exterior.prefab` é o Prefab reutilizável enviado a partir do Unity Editor.
- A cena `Assets/Scenes/sistemasolar.unity` usa o modelo GLB como representação externa da estação, vinculada à Terra na posição visual anteriormente ocupada pelo prefab ausente.
- A cena `Assets/Scenes/ISS.unity` permanece como ambiente interno explorável e não foi substituída.

## Escala

A cena do Sistema Solar é esquemática e não está em escala astronômica real. A estação usa escala visual local de 0,02, preservando a posição aproximada que existia para o modelo anterior. Ajustes finos devem ser feitos no Unity após inspeção visual.

## Importador

O projeto usa Unity glTFast (`com.unity.cloud.gltfast`) para importar o GLB no Editor. Após copiar o arquivo, aguarde o Unity terminar a importação antes de abrir a cena.

## Créditos

NASA Visualization Technology Applications and Development (VTAD). Preserve os créditos e os termos de uso apresentados na página original de download da NASA.
