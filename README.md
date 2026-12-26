# RogueLikeProject

Jogo **survivors-like** em Unity: você se move, a arma atira sozinha no zumbi mais perto, a horda cresce sem parar e cada nível libera um upgrade. Sobreviva o máximo que conseguir.

## Como jogar

- **Mover:** WASD / setas (Input System)
- **Atirar:** automático — a mira trava no inimigo mais próximo dentro do alcance
- **Upgrade:** ao subir de nível, o jogo pausa e oferece 1 de 6 melhorias (ScriptableObjects)
- **Game Over:** sua run entra para as estatísticas persistentes (kills, melhor tempo, maior nível)

## Stack

- Unity **6000.2.6f2** (Unity 6.2), URP 17.2
- Input System 1.14, NavMesh (AI Navigation 2.0.9), TextMeshPro

## Sistemas

| Sistema | Script(s) |
|---|---|
| Mira automática (aim-lock + histerese) | `ShootController` |
| Pool de inimigos e projéteis | `EnemyPool`, `BulletPool` |
| Spawn fora da tela + curva de dificuldade (2 min) | `EnemySpawn` |
| Mapa infinito por chunks | `DynamicChunkLoader` |
| Nível / XP | `LevelSystem` |
| Upgrades (6, via ScriptableObject) | `UpgradeManager`, `ScriptableUpgrade` |
| Stats globais e escalonamento | `StatsManager`, `EnemyStatsSO` |
| Meta-progressão persistente (PlayerPrefs) | `MetaProgression` |

## Abrir o projeto

1. Clonar o repositório
2. Abrir a pasta no Unity Hub com a versão **6000.2.6f2**
3. Abrir a cena em `Assets/Scenes` e dar Play

## Roadmap

- [ ] Tela de estatísticas no menu principal
- [ ] Recompensas permanentes usando a meta-progressão
- [ ] Mais tipos de inimigo e de arma
- [ ] Build publicada (itch.io)
