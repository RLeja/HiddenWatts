# Hidden Watts

A single-player 2D puzzle and deduction game by Rolands Leja (rl23030). Investigate an unusually high electricity bill, compare appliance usage with household habits, and choose fixes for the biggest sources of waste.

## Final playable version

### Play on Windows

1. [Download the Windows build](https://github.com/RLeja/HiddenWatts/releases/download/v1.0.0/HiddenWatts-Final-Windows-x64.zip).
2. Extract the entire ZIP into a folder.
3. Double-click **HiddenWatts.exe**.

Players do **not** need Godot, Visual Studio, the .NET SDK or a separate .NET installation. The Windows x64 build includes its runtime. Keep the executable, `HiddenWatts.pck` and the accompanying data folder together.

The game targets Windows 10/11 on Intel or AMD 64-bit PCs.

- [Final project report (PDF)](docs/FinalProjectReport.pdf)
- [Final presentation (PDF)](docs/presentation/HiddenWatts-Final.pdf)
- [Final presentation (PowerPoint)](docs/presentation/HiddenWatts-Final.pptx)
- [Game proposal](docs/GameProposal.md)
- [Scenario data](src/data/scenarios.json)

## Final version

The final version includes an investigator case file, guided appliance inspections, a digital piano and washing machine, and 23 cases. The device flow is **observe → inspect → choose a fix**. Room usage is an optional comparison inside **N: Case file**; it never blocks an inspection or repair. Sound effects and footsteps have a volume control in the pause screen and main-menu Settings. The compact main menu uses Inter and includes looping menu music with its own volume control.

The download above contains these final features. Earlier prototypes remain available on the [Releases page](https://github.com/RLeja/HiddenWatts/releases).

## Controls

| Input | Action |
| --- | --- |
| WASD / arrow keys | Move |
| E near a highlighted device | Read the free observation |
| E on the initial examination screen | Spend one detailed inspection |
| Mouse | Choose tabs and corrective actions |
| N | Open or close the case file |
| Esc | Close the current page or pause |

## Short demo walkthrough

1. Choose a household and leave **Random situation** selected, or choose a specific case.
2. Select **Begin investigation** and read the situation briefing, then enter the household.
3. Approach a highlighted device and press **E**. Read the free observation and ask the homeowner about **Daily routine**, **Recent changes** or **Overnight**. **Show line** reveals the current dialogue immediately, and **Hear reply** continues it. Conversations never spend inspections.
4. Start an inspection, drag the reader connector into the device’s port, then press **Capture readings** inside the moving green zone. A miss restarts the activity without another inspection cost. You can also use **Connect reader** and Space/Enter on the focused button. Compare the readings, **Daily routine** and **Usage history**, or choose a fix directly if the clues are sufficient.
5. Choose **Choose a fix**, select an option, then **Apply selected fix**. Inspected devices can be reviewed for free.
6. If you need a lead, open **N: Case file → Room usage** to compare daytime and overnight demand. A high reading can be normal; use device evidence to decide.
7. Solve the required problems, then review your monthly impact and case details.

An amber clock marks appliances with an inspection spent but no final decision. The case file distinguishes uncollected readings from devices awaiting a decision. Continuing these inspections is free. Saved readings are free to revisit. After using all inspections, you can still act on inspected devices or close the investigation through case notes. **Retry** keeps the same case. **New case** selects another case in that household. **Next home** advances to the next difficulty after solving a case.

## Features

- Four furnished households with animated movement, furniture collisions, a walkable garden patio and wall occlusion
- Twenty-three authored cases loaded from JSON, including a digital piano and washing machine
- Random case assignment with an entry briefing, plus manual case selection
- Free observations and animated homeowner conversations with follow-up questions
- A reusable reader-connection and timing activity with difficulty configured in JSON
- Detailed readings, seven-day usage charts and corrective actions
- Medals, personal bests and completed-household markers saved locally between sessions
- A household counts as completed after solving one of its cases; the menu also shows individual case completion counts

| Household | Difficulty | Inspections | Required problems | Score multiplier |
| --- | --- | --- | --- | --- |
| Garden Home | Easy | 6 | 2 | x1 |
| Corner Apartment | Medium | 6 | 3 | x1.25 |
| Terrace House | Hard | 5 | 3 | x1.5 |
| Main House | Expert | 5 | 4 | x2 |

All four households are available from the menu. A device can behave normally in one case and waste electricity in another. Random assignment chooses a complete case, keeping its clues, readings and correct actions consistent. Personal records persist, but an investigation in progress is not saved. Each level’s `TimingZoneWidth` in `src/data/scenarios.json` sets the green capture zone as a fraction of the bar: Garden Home 0.32, Corner Apartment 0.24, Terrace House 0.18, Main House 0.12. Valid values are greater than 0 and at most 1; smaller values make timing harder.

## Social good integration

The core puzzle asks the player to identify avoidable electricity use and select an appropriate corrective action. It supports **SDG 7 - Affordable and Clean Energy** through energy efficiency and **SDG 13 - Climate Action** through the relationship between electricity use and emissions.

The game uses `kWh = watts / 1000 * hours`. Results estimate 30 days of savings using each case's electricity price and emissions factor. Current cases use EUR 0.25/kWh and 0.20 kg CO2/kWh. These are illustrative game assumptions, not measured household savings or a verified environmental assessment.

Scoring awards 100 points per major problem and 20 per unused inspection after resolving a problem. A clean solved case earns another 50 points. Incorrect actions cost 50 and non-major inspections cost 10 before the household multiplier. Gold requires at least 95% of the maximum score with no wrong actions, Silver requires 75%, and other solved cases earn Bronze. Scores cannot fall below zero.

Records save locally in Godot's `user://progress.json`. Savings are separate from the score.

Menu music: [Unsolved Investigation](https://opengameart.org/content/unsolved-investigation) by isaiah658, CC0. UI font: [Inter](https://rsms.me/inter/), SIL Open Font License. Licence notices are included with the assets.

## Run from source

Players can use the Windows download above. To develop or run the source instead:

1. Install **Godot 4.7.2 .NET** and the **.NET 8 SDK** (a newer SDK that supports .NET 8 also works).
2. Clone this repository and open `src/project.godot` in Godot .NET.
3. Build the C# project, then press **F5** to run the game from the main menu.

Command-line build from the repository root:

```powershell
dotnet build src/HiddenWatts.csproj
```

The authored cases live in `src/data/scenarios.json`. To export a Windows build, install the matching Godot .NET export templates and use the **Windows Desktop** preset. The export includes the .NET runtime, so players do not need development tools.
