# Metaverso

Projeto Unity de exploração espacial com Sistema Solar, estação espacial ISS e missão de viagem galáctica.

## Versão oficial única

A única versão de desenvolvimento e distribuição é a branch **`main`** deste repositório. Não use ZIPs de branches de correção ou versões antigas.

- Unity: **6000.3.6f1**
- Renderização: **HDRP**
- Pastas centrais: `Assets/`, `Packages/` e `ProjectSettings/`

## Instalação

A distribuição completa acompanha um instalador único chamado **Metaverso_Instalador_Unico.zip**.

1. Extraia o instalador.
2. Execute `Instalar_Metaverso.bat`.
3. O instalador baixa a versão oficial da branch `main`, incorpora os modelos e recursos complementares e monta a pasta `Metaverso`.
4. Abra essa pasta pelo Unity Hub, usando Unity 6000.3.6f1.

O instalador precisa de conexão com a internet para buscar o código da branch `main`. Os modelos grandes já acompanham o instalador e não precisam ser baixados separadamente.

## Configuração automática na primeira abertura

Com os recursos instalados, o primeiro carregamento do projeto no Unity executa automaticamente:

- Conversão dos oito planetas/satélite que estavam em `SpriteRenderer` para esferas 3D com `MeshFilter` e `MeshRenderer`.
- Criação dos materiais compatíveis com HDRP.
- Configuração do fundo espacial estrelado com seis faces de textura.
- Geração da terceira cena `Assets/Scenes/ViagemGalactica.unity`.
- Inclusão da terceira cena nas Build Settings.

A configuração automática preserva os objetos, as posições, os scripts de rotação/translação e as trilhas já existentes no Sistema Solar.

Se a configuração automática não for executada, os comandos manuais estão disponíveis no menu **Metaverso**:
- **Corrigir Sistema Solar: planetas 3D + fundo estrelado**
- **Criar 3ª cena — viagem galáctica**

## Cenas do projeto

- `Assets/Scenes/sistemasolar.unity`: Sistema Solar com oito planetas e órbitas visuais.
- `Assets/Scenes/ISS.unity`: ambiente interno explorável da estação espacial.
- `Assets/Scenes/ViagemGalactica.unity`: módulo espacial, rota de Plutão ao Sol e fundo estrelado; criada automaticamente na primeira abertura.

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

## Navegação

Na cena do Sistema Solar, use **VISITAR ESTAÇÃO**. Dentro da ISS, use **EMBARCAR NO MÓDULO**. Na cena galáctica, use **VOLTAR À ESTAÇÃO**.

## Recursos e arquivos .meta

O instalador preserva os arquivos `.meta` do modelo NASA da ISS, nave cargueira e imagens do fundo estrelado. Não apague nem regenere esses arquivos: os GUIDs mantêm as referências do Unity.

Os mapas de superfície planetária detalhados do pacote `Sistema-Solar` original vieram como ponteiros Git LFS, e não como imagens. Sem esses mapas, os materiais HDRP exibem cores-base de fallback; a geometria 3D, o fundo estrelado e a terceira cena continuam disponíveis.

## TextMesh Pro

Se o Unity exibir o aviso de recursos essenciais ausentes, execute **Window → TextMesh Pro → Import TMP Essential Resources**.

## Validação

O código e os recursos estão integrados na branch `main). A configuração inicial gera os objetos e a terceira cena no Editor. A validação visual final deve ser conferida no Unity 6000.3.6f1.
