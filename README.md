# Bianjing Guild · 汴京行会

**A 3D strategy board game for 2–4 players** · Windows x64 · Hot seat or LAN · [中文说明](README.zh-CN.md)

You sold a restaurant to your rival. Why are you still sending customers there? In *Bianjing Guild*, the builder earns a fee on every order the shop fills, even after it changes hands.

Inspired by the Northern Song scroll *Along the River During the Qingming Festival*, the board follows the river from farmland and docks to the busy stalls of Rainbow Bridge. Over six days and nights, players must work together to keep the capital supplied. Fall short of the delivery quota and everyone loses. Meet it and the same partners become rivals in three sealed-bid auctions for imperial contracts.

## Player guides

[Illustrated rulebook in Simplified Chinese (PDF)](docs/rulebook-zh-CN.pdf) · [Print booklet (PDF)](docs/booklet-zh-CN.pdf)

The 16-page guide covers the six-day game. Use the linked contents on page 2, follow the four-player delivery on page 10, or keep page 16 open for actions and costs. To print the booklet, use four A4 sheets in landscape, double-sided, flip on the short edge, then fold the stack in half. The pages are already arranged for folding.

### Citywide delivery targets

| Seats | Standard | Strict | Total actions |
| --- | ---: | ---: | ---: |
| 2 | 12 | 16 | 24 |
| 3 | 18 | 20 | 36 |
| 4 | 22 | 24 | 48 |

Everyone contributes to the same target. Finish all six days even if the city meets its target early. Use the same build on every LAN client. When you resume a saved game, its original target stays in effect.

## How to play

- **Choose a trade.** Six of ten professions appear each game. Builders can design shops cheaply, merchants earn more from sales, and boat owners profit when others use their fleets.
- **Plan for nightfall.** You get one action each day and one each night. Construction stops at dusk, but you can still buy a shop, fulfill an order or rest. The starting player rotates and production capacity resets between shifts.
- **Share the proceeds.** Ship rice from a farm to a restaurant or raw silk from a mulberry grove to a silk shop. The supplier, carrier, shopkeeper, designer and courier can all earn money from the same delivery.
- **Bid for the win.** Only winning bidders pay. Each contract brings prestige, but every three coins left in your purse are worth a point. The highest total of prestige, cash points and property levels wins.

## Run the game

1. Open the repository root in Unity Hub with **Unity 2022.3.50f1c1**. Install Windows Build Support for standalone builds.
2. Open [Assets/Street.unity](Assets/Street.unity) and press Play. The interface is in Simplified Chinese. Choose 2–4 seats and a quota, then play against the computer, share a screen or host a LAN game.
3. For LAN play, host a game on one computer. Other players on the same network join using the host’s local IPv4 address. The game uses TCP port 29862.

## Build for Windows

Close the project in Unity before running these commands in PowerShell from the repository root. Set the editor path to match your installation. The build script regenerates the entry scene, so commit any scene edits first.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.50f1c1\Editor\Unity.exe'
$env:BIAN_BUILD = Join-Path $PWD.Path 'Build'
$proc = Start-Process -FilePath $unity -WindowStyle Hidden -ArgumentList '-batchmode -nographics -quit -projectPath "." -executeMethod Build.Make -logFile "Build.log"' -Wait -PassThru
if ($proc.ExitCode -ne 0) { throw 'Check Build.log in the project root.' }
```

Launch `Build/Play/Guild.exe`. Keep the full `Play` directory together. A file named `lite` in the parent of the repository activates the legacy prototype build.

For a Windows installer, install NSIS 3 and add `makensis.exe` to PATH. Run `./Tools/Windows/BuildInstaller.ps1` in PowerShell 7 after building the game. The unsigned Simplified Chinese installer is written to `Tools/Windows`.

## Project guide

| Path | Contents |
| --- | --- |
| [Guild.cs](Assets/Guild.cs) | Turns, professions, transactions, bidding and scoring |
| [Connection.cs](Assets/Connection.cs) and [Session.cs](Assets/Session.cs) | LAN sessions and local saves |
| [Town.cs](Assets/Town.cs) and [Market](Assets/Market) | Districts, buildings and scene assets |
| [Resources](Assets/Resources) | Textures, portraits, music, fonts and shaders |
| [Build.cs](Assets/Editor/Build.cs) | Unity build entry point |
| [Simulation.cs](Tests/Simulation.cs) | Automated rules simulation |

## Test the rules

Use a C# 7 compatible compiler and Mono from the repository root. These tests run without the Unity editor.

```powershell
csc -nologo -out:Tests/Simulation.exe Tests/Simulation.cs Assets/Guild.cs
mono Tests/Simulation.exe
```

The simulation runs 600 games across three player counts and two quota settings. It writes results to `Tests/results.csv`. Human playtesting is still needed to assess balance and enjoyment.

Run `mono Tests/Simulation.exe 101 1000` to reproduce the balance check using seeds 101–1100. The six configurations each ran 1,000 games. At 2, 3 and 4 seats respectively, the bots reached the auctions in 73.0%, 71.8% and 69.7% of standard games, and 55.0%, 53.9% and 53.6% of strict games. These rates measure the built-in strategy only.

## Credits

**Design and development** · Qingxuan · Version 1.0

Some textures come from [Poly Haven](https://polyhaven.com/). See [Fonts-OFL.txt](Assets/StreamingAssets/Fonts-OFL.txt) for font credits and license terms.
