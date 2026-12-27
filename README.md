# Metaverso

Projeto Unity de exploração espacial com Sistema Solar, ambiente interno da ISS e uma missão de viagem galáctica.

## Versão do Unity

- **Unity 6000.3.6f1**
- Abra o projeto pela pasta que contém `Assets/`, `Packages/` e `ProjectSettings/`.

## Download do projeto

1. Abra o repositório: https://github.com/LeonardoCorreia08/Metaverso
2. Selecione **Code → Download ZIP** para obter o conteúdo da branch `main`.
3. Extraia o ZIP em uma pasta local.
4. Para completar os modelos externos, também importe o pacote complementar de recursos descrito abaixo.

## Correção visual do Sistema Solar e fundo espacial

O pacote complementar **Metaverso_Recursos_Completos.zip** contém também as seis faces reais do céu estrelado, além da nave cargueira e do modelo da ISS. Extraia-o na raiz do projeto e mescle a pasta `Assets`, preservando todos os arquivos `.meta`.

No Unity Editor, execute:

1. **Metaverso → Corrigir Sistema Solar: planetas 3D + fundo estrelado**. Isso substitui os oito componentes `SpriteRenderer` dos planetas/satélite por malhas esféricas 3D, preservando os objetos, as transformações e os scripts de órbita.
2. **Metaverso → Criar 3ª cena — viagem galáctica**. A terceira cena é gerada como `Assets/Scenes/ViagemGalactica.unity` e adicionada às Build Settings.

Se a barra inferior do Unity mostrar o aviso de recursos do TextMesh Pro ausentes, execute **Window → TextMesh Pro → Import TMP Essential Resources**. Isso resolve o aviso de recursos TMP, que é independente dos planetas e do fundo espacial.

O projeto está usando HDRP; os materiais criados por esses comandos são adaptados para HDRP. As cores de base servem como fallback. Para texturas detalhadas, o Editor procura os mapas reais nos caminhos originais do pacote (por exemplo, `Assets/Textures/Planets/Earth/2k_earth_daymap.jpg`, `Assets/Textures/Planets/Jupiter/2k_jupiter.jpg`, `Assets/Textures/Saturn/2k_saturn.jpg` e `Assets/Textures/Sun/2k_sun.jpg`). O ZIP `Sistema-Solar` enviado contém ponteiros Git LFS de 131 bytes nesses caminhos, não as imagens. Baixe os mapas completos na página oficial do [Solar System Scope](https://www.solarsystemscope.com/textures/) (licença CC BY 4.0), mantendo os nomes e as pastas; depois execute novamente o comando de correção visual.

## Recursos externos necessários

Os arquivos binários grandes ficam fora do histórico Git para evitar aumentar excessivamente o repositório. Para esta distribuição, use o arquivo **`Metaverso_Recursos_Completos.zip`** (entregue separadamente do ZIP do repositório). Ele reúne os recursos necessários. O pacote complementar contém:

- `Assets/Cargo Ship/`: nave cargueira FBX, materiais, texturas, mapas normais e seus arquivos `.meta`.
- `Assets/Models/ISS/ISS_stationary.glb`: modelo externo da ISS.
- `Assets/Models/ISS/ISS_stationary.glb.meta`: mantenha o GUID `502989718688ab64fa5864f2ea5cc0f6`.

**Importante:** extraia o pacote complementar na raiz do projeto e mescle a pasta `Assets`. Não apague nem regenere arquivos `.meta`, pois eles preservam as referências dos objetos no Unity. Aguarde a importação terminar.

## Cenas

- `Assets/Scenes/sistemasolar.unity`: Sistema Solar com oito planetas e órbitas visuais.
- `Assets/Scenes/ISS.unity`: ambiente da estação espacial.
- `Assets/Scenes/ViagemGalactica.unity`: terceira cena, gerada pelo Editor depois da importação dos recursos da nave.

### Gerar a cena galáctica

No Unity Editor, execute:

**Metaverso → Construir cena de viagem galáctica**

O construtor cria `Assets/Scenes/ViagemGalactica.unity` e adiciona a cena às Build Settings.

## Controles da missão galáctica

| Ação | Controle |
|---|---|
| Acelerar | W |
| Frear | S |
| Turbo | Shift ou Espaço |
| Virar | A / D |
| Inclinar | R / F |
| Rolar | Q / E |
| Direcionar | Mouse (clique para capturar) |
| Liberar o cursor | Esc |

A missão tem duas fases: aproximação de Plutão e, em seguida, viagem em direção ao Sol.

## Fluxo de navegação

A cena da ISS permite embarcar no módulo e iniciar a viagem. Na cena galáctica, use **VOLTAR À ESTAÇÃO** para retornar à ISS.

## Validação

A integração do código e dos ajustes de órbita foi feita na branch principal. A cena galáctica é montada pelo menu do Editor e precisa ser gerada e validada visualmente no Unity 6000.3.6f1 antes de considerar a experiência finalizada.

## Observações sobre os arquivos

- Não remova os arquivos `.meta` incluídos no projeto ou no pacote complementar.
- Se o Unity solicitar reimportação, aguarde antes de abrir as cenas.
- O pacote complementar de recursos é um download separado do ZIP do repositório.
