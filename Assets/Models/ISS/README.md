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


## Terceira cena — viagem galáctica

A terceira cena é gerada pelo menu do Unity Editor:

`Metaverso > Construir cena de viagem galáctica`

Antes de executar o menu, importe o pacote de recursos da nave para preservar os GUIDs:

`Assets/Cargo Ship/Space_Cargo_Ship_FBX.fbx`

O pacote `Metaverso_CargoShip_Assets.zip` inclui o FBX, materiais, texturas, mapas normais e respectivos arquivos `.meta`. Extraia a pasta `Assets` do pacote para a raiz do projeto.

O construtor cria `Assets/Scenes/ViagemGalactica.unity`, adiciona a cena às Build Settings e monta:
- módulo cargueiro posicionado próximo à ISS na órbita da Terra;
- planetas com materiais do projeto, Plutão e Sol;
- linhas orbitais magenta, cinturão de asteroides e campo de estrelas;
- câmera de perseguição e HUD de missão.

A missão tem duas fases: decolagem da ISS até Plutão e, depois, voo pilotado de Plutão em direção ao Sol.

Controles: W acelera, S freia, Shift/Espaço ativa turbo, A/D vira, R/F inclina, Q/E rola. Clique na janela Game para capturar o mouse e pressione Esc para liberá-lo.

A cena é criada localmente pelo Editor e precisa ser testada no Unity 6.3 antes de ser considerada validada ou enviada para distribuição.


## Referência de mecânicas de voo

A mecânica de aceleração, frenagem, rotação e câmera de perseguição foi planejada tendo como referência conceitual o repositório público [vnario/Unity3D-Scripts](https://github.com/vnario/Unity3D-Scripts). Os scripts `GalacticFlightController` e `GalacticFlightCamera` desta aplicação foram escritos para o Metaverso, mantendo os controles e a navegação necessários para a missão Plutão → Sol.
