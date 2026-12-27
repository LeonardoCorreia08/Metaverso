# Metaverso

Projeto Unity de exploração espacial com Sistema Solar, estação espacial ISS e missão galáctica.

## Versão oficial única

A única versão oficial é a branch `main` deste repositório.

- Unity: **6000.3.6f1**
- Renderização: **URP High Fidelity**
- Projeto completo: `Assets/`, `Packages/` e `ProjectSettings/`

## Download único

Use o arquivo **Metaverso_Instalador_Unico.zip**. Ele baixa a branch atual `main` e integra os recursos grandes (nave, ISS e fundo estrelado). Não use ZIPs de branches antigas nem pacotes de recursos separados.

Depois de extrair o instalador:

1. Execute `Instalar_Metaverso.bat`.
2. Aguarde a instalação terminar.
3. Abra a pasta `Metaverso` pelo Unity Hub com Unity **6000.3.6f1**.

## As três cenas já estão no projeto

Os três arquivos estão na pasta `Assets/Scenes` e registrados nas Build Settings:

1. `sistemasolar.unity` — Sistema Solar.
2. `ISS.unity` — interior da estação espacial.
3. `ViagemGalactica.unity` — missão no módulo espacial, saindo da região da Terra, seguindo até Plutão e retornando em direção ao Sol.

**A terceira cena não precisa ser criada por um menu.** Ela já existe como arquivo no repositório. Ao abri-la no Unity Editor, o componente `GalacticJourneySceneRuntime` monta e salva automaticamente a hierarquia 3D: Sol, oito planetas, Plutão, Lua, órbitas, anéis de Saturno, ISS de partida, módulo de voo, rota, cinturão de asteroides, estrelas e câmera de perseguição.

## Sistema Solar 3D e ambiente

A ferramenta **Metaverso → Corrigir Sistema Solar: planetas 3D + fundo estrelado** converte os objetos planetários que estavam com `SpriteRenderer` em esferas 3D e configura o céu estrelado com shaders URP. O fundo da terceira cena usa as seis faces do pacote Real Stars Skybox; também há partículas de estrelas como complemento.

A configuração gráfica ativa é URP High Fidelity (o projeto também contém pacotes HDRP instalados, mas eles não são o pipeline ativo). Os materiais das cenas usam shaders URP. Os mapas reais 2K de Mercúrio, Vênus, Terra, Marte, Júpiter, Saturno, Urano, Netuno, Sol e Lua agora estão versionados em `Assets/Textures/`. Os arquivos `.meta` preservam os GUIDs originais dos materiais do projeto e permitem que o Unity associe as imagens automaticamente. As texturas são do Solar System Scope e estão sob licença CC BY 4.0; a atribuição está registrada em `Assets/Textures/SOLAR_TEXTURES_LICENSE.txt`. A cena galáctica reconstrói seus materiais uma única vez quando detecta a nova versão dos recursos.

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

## Navegação entre cenas

No Sistema Solar, use **VISITAR ESTAÇÃO**. Dentro da ISS, use **EMBARCAR NO MÓDULO**. Na cena galáctica, use **VOLTAR À ESTAÇÃO**.

## TextMesh Pro

Se o Unity exibir o aviso de recursos essenciais ausentes, execute **Window → TextMesh Pro → Import TMP Essential Resources**.

## Validação

Os arquivos da terceira cena e das Build Settings estão versionados na `main`. A montagem da hierarquia 3D ocorre ao abrir a cena no Unity Editor. A validação visual final deve ser conferida no Unity 6000.3.6f1.
