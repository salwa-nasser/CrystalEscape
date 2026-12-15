# Test Checklist

**Status: NOT YET RUN.** The code was written without access to Unity, so none of these have been executed. Play the game and tick each line. Write the date and tester name when done.

| # | Test | How | Pass? |
|---|---|---|---|
| 0 | Project builds without console errors | Open in Unity 6.4, check the Console (no red errors) | [ ] |
| 1 | Main menu opens | Open `MainMenu`, press Play | [ ] |
| 2 | Start Game works | Click Start Game; GameScene loads | [ ] |
| 3 | Player moves in all directions | W, A, S, D and arrow keys | [ ] |
| 4 | Camera follows the player | Walk around | [ ] |
| 5 | Mouse controls the camera | Move the mouse | [ ] |
| 6 | Jump works | Press Space (on ground; not in mid-air) | [ ] |
| 7 | Cannot walk through walls/obstacles | Push against each wall and obstacle | [ ] |
| 8 | Can stand on platforms; stairs reachable | Climb platforms 1, 2 and 3 | [ ] |
| 9 | Camera does not go through walls | Stand against a wall, rotate camera | [ ] |
| 10 | All 5 crystals rotate and glow | Look at each one | [ ] |
| 11 | Crystals can be collected | Touch each one; it disappears | [ ] |
| 12 | Counter updates after each one | Reads 1/5 ... 5/5 | [ ] |
| 13 | A crystal cannot count twice | Collect one; count rises by exactly 1 | [ ] |
| 14 | Portal locked before 5 | Walk into it at 0-4 crystals: red, message appears, no win | [ ] |
| 15 | Portal unlocks after 5 | Turns green, status text and notification appear | [ ] |
| 16 | Player can reach portal; win screen appears | Walk in after unlock: "YOU ESCAPED!" | [ ] |
| 17 | Restart works (win screen and pause) | Click Restart: counter back to 0/5 | [ ] |
| 18 | Pause / Resume | Esc pauses (everything frozen), Esc or Resume continues | [ ] |
| 19 | Main Menu buttons work (pause and win) | Click Main Menu | [ ] |
| 20 | How to Play and Back; Exit Game | In the menu (Exit stops Play mode in the editor) | [ ] |
| 21 | Frame rate 30-60+ FPS | Game view > Stats | [ ] |
| 22 | No pink materials | Visual check | [ ] |
| 23 | Level can be finished in 3-5 minutes and no spot traps the player | Full playthrough | [ ] |

If a test fails, note what happened and which script is responsible (see the team sheet).
