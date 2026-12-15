# Adventure verification

## Checks run outside the editor

The runtime C# compiled with Roslyn against third-party Unity 6000.0.75 reference assemblies with ENABLE_INPUT_SYSTEM. The editor C# also compiled using those engine references and Unity3D.SDK 2021.1.14.1 editor references. A separate compilation used the older SDK and legacy input branch. No external assemblies or tools are needed by the game beyond the listed Unity packages. Reference builds cannot validate the exact editor, import pipeline or rendering.

**119 route and timing assertions passed.** The standalone C# check reads the same AdventureMaps and CourseRules as the game. It integrates the controller's 6 m/s speed, 1.8 m jump setting and 20 m/s² gravity at 30, 60 and 120 fps. It budgets 0.6 m at both edges and half a second of ferry drift from docking. It checks support under objectives, checkpoint clearances, collapse deadlines, fire warnings, crossing windows and pursuit state transitions. The model tests individual jumps and encounters. It omits Unity collision response, side contacts and camera effects.

| Map | Portal distance along Z | Guardian patrol / chase speed | Detection | Chase time | Smallest modelled jump margin at 30 fps |
| --- | ---: | ---: | ---: | ---: | ---: |
| Caverns | 36 m | 1.10 / 2.10 m/s | 2.7 m | 1.10 s | 1.40 m |
| Forest | 102 m | 1.65 / 3.15 m/s | 3.9 m | 1.55 s | 0.80 m |
| Temple | 134 m | 2.25 / 4.20 m/s | 5.1 m | 2.10 s | 0.40 m |

The temple guardian projects the current run direction a quarter second ahead. The guardian check sampled 600 departure times at 0.05-second intervals per map, running straight through the guarded crystal lane at ground level. The model cleared 441, 355 and 315 crossings respectively. These samples represent varying patrol phases. They do not predict a human player's success rate.

**46 control-flow assertions passed.** These called the project's GameManager, Adventure, CrystalManager, PortalController, PauseMenu and MenuController with stand-ins for Unity events, cursor, scenes and storage. Checks included locked selections, navigation, pausing, a four-crystal refusal, a five-crystal unlock, duplicate collection limits, portal completion, replay and the final level boundary. Saving was checked in memory only.

The two isolated test programs live outside Assets. To repeat them with a .NET 8 SDK, run `dotnet run --project Tests/AdventureChecks.csproj` from the extracted project root. Unity ignores this folder. The project requires no test packages.

## Unity checks still pending

Use **Crystal Escape > Verify Generated Scenes** after generation. It reopens each scene, checks build order, missing scripts, cameras, menu cards, buttons, event systems, managers, crystals, portal parts, patrols, hazards and checkpoint references. This also runs at the end of Build Project.

- [ ] Start in MainMenu with a fresh save. Click How to Play, Back and Level Selection. Confirm only the caverns are available. Test Start Game and the exit button, which stops Play Mode in the editor.
- [ ] Check both movement key sets, mouse orbit, Space and Esc. Verify pause freezes the player, chase, platform and trap clocks. Click Resume, Restart Level and Main Menu in each world.
- [ ] Visit a locked portal, collect all five crystals once each, then enter the open portal. Check pickup tones, counters and the win panel. Repeat in each world.
- [ ] In the caverns jump onto both steps. Walk into the ghost, return to the last stripes with gems kept and wait for its retreat. Cross behind it.
- [ ] In the forest drop onto both moss floors and jump out. Stand still on a raft for a full cycle. Wait on a gold tile for the warning, fall and return. Test both sides of the stump. Cross the final raft-to-tile transfer.
- [ ] At the temple watch each vent change from cool to warning to flame. Test contact during each phase, jump over an ember and miss a platform. Check that the checkpoint is safe and the camera faces forward on return.
- [ ] Collect the left crystal under the final patrol and finish the vent, ember, vent and gap sequence. Verify Game Completed has no Next Level button.
- [ ] Quit and reopen after each portal. Confirm completion marks persist and replaying the caverns keeps later worlds unlocked. Check for console exceptions and missing materials.
- [ ] Playtest with a beginner and an experienced player. Compare retries and time per section before adjusting jump margins or warning periods.
