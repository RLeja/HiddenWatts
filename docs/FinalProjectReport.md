# Final Project Report

**Game:** “Hidden Watts”

**Course:** Game development for social good

**Author:** Rolands Leja, rl23030

**Project type:** Individual project — social good game

**Date:** 02/12/2026

## Game Overview

Hidden Watts is a single-player 2D puzzle and deduction game for Windows PC. The player takes the role of an energy investigator visiting households with unusually high electricity bills. By exploring rooms, questioning the homeowner and examining appliance records, the player identifies unnecessary electricity use and selects appropriate corrective actions.

The motivation behind the project is that everyday electricity waste can be difficult to notice. A device may look switched off while using standby power, or an ordinary household routine may keep an appliance active longer than necessary. The game turns these situations into detective cases that connect practical energy knowledge with investigation and decision-making.

The main objective is to solve each household case using a limited number of inspections. The player should distinguish normal use from avoidable consumption, explain the important problems through evidence, and choose solutions that address their causes. Efficient investigation is rewarded through points, medals and personal records.

![The main menu showing household and case selection alongside the Garden Home map.](screenshots/final-report/01-main-menu.png)

*Figure 1. The main menu introduces the investigation theme and allows the player to choose a household and situation.*

## Gameplay and Rules

Each case begins with a briefing describing the household situation, the inspection budget and the number of major problems to find. The player then enters a furnished house and moves between rooms. Highlighted electrical devices can be approached and examined. Interaction requires the player to be within reach, with walls preventing interaction through neighbouring rooms.

The usual case flow is:

Enter household → observe devices → question the homeowner → choose an inspection → collect and interpret evidence → select corrective actions → review results.

**Player actions**

- Move using WASD or the arrow keys.
- Approach a device and press E to open its investigation window.
- Read a free visual observation and hear the homeowner’s account.
- Ask optional follow-up questions about daily routines, recent changes and overnight use.
- Spend an inspection to investigate a selected device.
- Connect the reader and complete a timing interaction to access its readings.
- Compare power, daily energy use, usage history and household routines.
- Select a fix and confirm it with “Apply selected fix.”
- Open the case file with N or return from a window with Esc.

Observations and conversations do not consume inspections. Starting an inspection consumes one opportunity, while returning to the same device costs nothing extra. A player who believes the existing clues are sufficient can choose a fix after starting the inspection without completing evidence collection.

A case is solved when the required number of major problems has been correctly addressed. Confirming that a normal device is reasonable does not count towards this objective. Incorrect fixes reduce the score, and the same incorrect option cannot be applied repeatedly. If all inspections have been used, the player can still finish decisions on inspected devices or close the case with the current findings.

![The investigator exploring the furnished Garden Home with a compact inspection counter and case-file button.](screenshots/final-report/02-household-exploration.png)

*Figure 2. Exploration keeps the interface compact while the player observes the household and chooses where to investigate.*

**Scoring and rewards**

| Event | Score effect before the difficulty multiplier |
| --- | --- |
| Resolve a major problem | +100 points |
| Unused inspection, if at least one major problem was resolved | +20 points |
| Solve cleanly, with no incorrect fixes and every inspected device being a resolved major problem | +50 points |
| Apply an incorrect fix | −50 points |
| Inspect a normal device | −10 points |

The household’s difficulty multiplier is applied to the total, which is rounded to a whole number and cannot fall below zero. Solved cases receive Gold, Silver or Bronze medals. Gold requires at least 95% of the maximum score and no incorrect fixes; Silver requires at least 75%. Unsolved cases are unranked. These rewards encourage careful investigation and replay rather than simply inspecting every device.

## Implemented Features

**Households and cases**

The final source version contains four playable maps, 23 authored cases and 39 inspectable device placements. Each household has a different layout, appliance combination and difficulty configuration.

| Household | Difficulty | Cases | Inspections | Major problems required | Score multiplier | Capture-zone width |
| --- | --- | --- | --- | --- | --- | --- |
| Garden Home | Easy | 5 | 6 | 2 | ×1 | 32% |
| Corner Apartment | Medium | 6 | 6 | 3 | ×1.25 | 24% |
| Terrace House | Hard | 6 | 5 | 3 | ×1.5 | 18% |
| Main House | Expert | 6 | 5 | 4 | ×2 | 12% |

All four households are selectable from the menu. A specific case can be selected, or a random authored situation can be assigned. Random selection changes the complete case, keeping its clues, device states and correct solutions consistent. Difficulty increases through more simultaneous problems, tighter inspection budgets and smaller capture zones.

Appliances include refrigerators, ovens, microwaves, coffee makers, computers, televisions, lamps, a game console, a toaster, an electric piano and a washing machine. Device behaviour changes between cases. Examples include an obstructed refrigerator door, a computer left active overnight, unnecessary quick-start television standby, lights following an outdated routine and several small washing loads.

**Homeowner conversations**

Device observations include short exchanges between the investigator and homeowner. Speaking portraits and gradually revealed text provide simple animation, while “Show line” allows the player to reveal the current line immediately. The question and reply are displayed vertically.

After the initial reply, the player can select “Daily routine,” “Recent changes” or “Overnight.” Answers are defined for the appliance’s current situation. Asked topics are marked, and the last completed answer is remembered when the device is reopened during the case. Conversations provide leads without spending inspections or automatically choosing a diagnosis.

![A refrigerator conversation with selectable follow-up questions about the household’s routine.](screenshots/final-report/03-homeowner-conversation.png)

*Figure 3. Follow-up questions help the player connect an observed device with the homeowner’s habits.*

**Interactive evidence collection**

After starting an inspection, the player drags a reader connector into a port beside the existing device picture. A marker then travels along a timing bar. Pressing “Capture readings” while it is inside the green zone saves the evidence and opens the readings.

The target’s position is randomized for each connection attempt, while its width is controlled by the household’s JSON configuration. A miss disconnects the reader and restarts the activity without consuming another inspection or adding a diagnosis penalty. A successful capture plays a short confirmation chime. A connect button and keyboard activation provide an alternative to dragging and clicking. Saved readings can subsequently be reviewed without repeating the activity.

This activity is a game representation of collecting appliance records. It does not connect to real electrical equipment or measure a real household.

![The reader connected to an appliance, with a moving marker and randomized green capture zone.](screenshots/final-report/04-evidence-collection.png)

*Figure 4. Connecting and timing the capture adds a short hands-on action before accessing the device’s evidence.*

**Evidence, decisions and feedback**

The evidence screen groups active power and recent daily energy use, followed by a concise finding from the usage log. Separate “Daily routine” and “Usage history” views provide operating time, recent changes, overnight behaviour, standby information and a seven-day usage chart.

Fix options use a consistent selection-and-confirmation interaction. Incorrect options are marked visibly and cannot be selected again. A small amber clock identifies devices where an inspection has been spent but the investigation is unfinished. Nearby prompts say “Continue,” and the case file distinguishes uncollected readings from devices awaiting a decision. A completed diagnosis replaces the clock with a resolved marker or normal-use shield.

![The refrigerator evidence summary displaying power, daily use and the finding about a blocked door seal.](screenshots/final-report/05-device-evidence.png)

*Figure 5. Evidence combines numerical readings with a household-specific explanation that supports a corrective action.*

The case file also contains an optional room-usage comparison for daytime and overnight demand. The main menu includes instructions, sound settings and a separate progress window showing completed cases, medals and best scores. Progress is saved locally between sessions. A household is marked completed after solving at least one of its cases; individual case completion records remain visible separately.

Other working features include animated movement, furniture and wall collisions, camera following, pixel-art rendering, interaction highlights, interface sounds, footsteps and looping main-menu music. Music and sound effects have separate saved volume controls.

## Thematic Aspects

**Social good theme and relevant SDGs**

Hidden Watts addresses unnecessary household electricity consumption and limited awareness of how everyday habits affect energy use. Its primary connections are:

- **SDG 7 — Affordable and Clean Energy:** encouraging efficient, responsible energy use and helping players understand opportunities to reduce avoidable consumption.
- **SDG 13 — Climate Action:** connecting reductions in electricity use with an illustrative reduction in associated emissions.

The theme is integrated into the decisions needed to complete each case. The player must compare consumption with household needs and identify avoidable use. A powerful appliance can be reasonable when it is needed, while a smaller load can waste considerable energy when left active for long periods. Normal devices act as plausible alternatives, so the player must interpret context rather than assume that every highlighted appliance is faulty.

Correct solutions address the cause: removing an obstruction from a refrigerator door, enabling appropriate sleep behaviour, changing a lighting routine or disabling unnecessary standby features. The score rewards useful inspections and correct solutions, while incorrect diagnoses and unnecessary inspections reduce it.

**Results and intended impact**

A completed case shows estimated monthly electricity, money and emissions saved. “Your impact,” “Findings” and “Calculations” pages separate the main outcome from detailed explanations.

The calculations use:

- Energy in kWh = power in watts ÷ 1,000 × operating time in hours.
- Monthly energy saved = daily avoidable energy resolved × 30 days.
- Monthly bill reduction = monthly energy saved × electricity price.
- Monthly emissions reduction = monthly energy saved × emissions factor.

Current cases use EUR 0.25/kWh and 0.20 kg CO₂/kWh. These are illustrative game assumptions; actual tariffs, electricity sources and household behaviour vary.

For example, the Garden Home case shown below resolves 0.96 kWh/day of refrigerator waste and 2.00 kWh/day of unnecessary oven use. Together, this gives 88.8 kWh/month, EUR 22.20/month and approximately 17.8 kg CO₂/month in the game’s results.

![A completed Garden Home case showing a Gold medal and estimated monthly electricity, money and emissions savings.](screenshots/final-report/06-case-results.png)

*Figure 6. The result screen connects successful investigation with understandable energy, financial and environmental outcomes.*

The intended societal impact is to encourage players to notice inefficient routines, consider operating time as well as appliance power, and make more informed energy-use decisions at home. The report describes this intended educational effect; it does not claim a measured reduction in players’ real electricity use.

## Technical Details

**Platform and development tools**

The game is developed for Windows PC using Godot 4.7.2 with C#, targeting .NET 8. Visual Studio is used for C# development. Git provides version control. The Windows export uses an executable, a Godot resource package and the accompanying .NET files, which must be kept together when distributing an exported build.

**Scenes and presentation**

Godot scenes separate the main menu, game manager, player, interface and four household maps. TileMapLayer nodes provide the environment, while sprites reuse regions from shared texture sheets for furniture and appliances. The player uses CharacterBody2D, animated sprites and collision shapes. Furniture footprints and sorting help the character move around objects and appear correctly in front of or behind them.

The world is displayed through a SubViewport with a following camera, while the interface remains separately readable. Pixel-art textures use nearest filtering. The interface uses Inter, square-edged panels and a consistent green and cream palette. Evidence collection reuses each appliance’s existing picture, avoiding the need to draw a separate device illustration for every activity.

**Case data and game logic**

The scenario file, `src/data/scenarios.json`, defines households, appliance scene paths, possible device situations, observations, conversations, usage records, corrective actions and case assignments. Each case assigns states to existing devices; unspecified devices use their normal situation. The same file provides inspection budgets, required findings, score multipliers, savings assumptions and `TimingZoneWidth`.

`ScenarioCatalog` reads and validates the data, then resolves the selected case. `HouseholdCase` manages inspections, collected evidence, conversation state, diagnoses, scoring and savings. `Investigation` connects these rules to player proximity, scene objects and interface actions. `GameHud` presents the briefing, device windows, case file and results. Reusable conversation, connector and timing components handle their respective interactions.

Completed case records are stored in Godot’s `user://progress.json`, including personal best scores, medals and completion counts. Audio preferences are stored in `user://settings.cfg`. An unfinished investigation is not saved across application restarts. The game runs without an online service.

Implementation checks covered case solvability, scoring, data validation, resource loading, conversations, collection retries and interface transitions. Screenshots in this report were captured from the running source version in an isolated copy, preserving the developer’s normal saved progress.

**Asset credits**

The project also reuses existing visual and audio assets. Kenney sound packs supply interface and movement effects, and the menu track is “Unsolved Investigation” by isaiah658, released under CC0. Inter is distributed under the SIL Open Font License. Existing asset licences and source notices are retained in the project.

## AI Usage

OpenAI Codex assisted with C# refactoring, collision fixes, camera behavior and improvements to the user interface. This support helped make the existing implementation easier to maintain and improve how the player moves through and interacts with the households.

Codex also helped create JSON situations, device clues, usage history and corrective actions. This assistance supported the development of case content for the different household investigations.

## Individual Contributions and Responsibilities

This is an individual project by Rolands Leja (rl23030).