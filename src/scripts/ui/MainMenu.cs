using Godot;
using System.Linq;
using HiddenWatts.Scripts.Gameplay.Data;
using HiddenWatts.Scripts.Gameplay;

namespace HiddenWatts.Scripts.Ui;

public partial class MainMenu : Control
{
	private Control caseFilePage;
	private Control settingsPage;
	private Control progressPage;
	private Button startButton;
	private ScenarioData scenario;
	private Label captionText;
	private SubViewportContainer housePreview;
	private OptionButton caseSelector;
	private Label recordLabel;
	private bool randomSituation = true;

	[Export]
	public Godot.Json ScenarioFile { get; set; }

	public override void _Ready()
	{
		ScenarioCatalog.Initialize(ScenarioFile);
		scenario = ScenarioCatalog.GetSelectedScenario();
		Theme = UiKit.CreateTheme();
		AddChild(UiKit.Fill(new ColorRect { Color = new Color("252d28"), MouseFilter = MouseFilterEnum.Ignore }));
		BuildHousePreview();
		BuildPaper();
		BuildMenu();
		BuildCaption();
		startButton.GrabFocus();
		SoundEffects.StartMenuMusic(this);
	}

	private void BuildPaper()
	{
		var paper = new ColorRect { Color = new Color("eee5ce"), MouseFilter = MouseFilterEnum.Ignore };
		AddChild(paper);
		paper.AnchorRight = 0.365f;
		paper.AnchorBottom = 1;
		var edge = new ColorRect { Color = new Color("aa8e58"), MouseFilter = MouseFilterEnum.Ignore };
		AddChild(edge);
		edge.AnchorLeft = 0.365f;
		edge.AnchorRight = 0.365f;
		edge.AnchorBottom = 1;
		edge.OffsetRight = 3;
	}

	private void BuildMenu()
	{
		var margin = new MarginContainer { Name = "MenuContent" };
		AddChild(margin);
		margin.AnchorRight = 0.365f;
		margin.AnchorBottom = 1;
		margin.OffsetLeft = 34;
		margin.OffsetRight = -30;
		margin.OffsetTop = 28;
		margin.OffsetBottom = -28;
		var column = new VBoxContainer { Name = "MenuColumn" };
		column.AddThemeConstantOverride("separation", 10);
		margin.AddChild(column);
		column.AddChild(UiKit.Caption("ENERGY INVESTIGATIONS"));
		var title = UiKit.Text("Hidden\nWatts", 42, false);
		title.AddThemeConstantOverride("line_spacing", -6);
		column.AddChild(title);
		column.AddChild(UiKit.Text("Find the habits behind a household's rising electricity bill.", 16));
		AddCaseSelector(column);
		column.AddChild(new Control { SizeFlagsVertical = SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(0, 4) });
		startButton = UiKit.Primary("Begin investigation", BeginInvestigation);
		startButton.Name = "StartCase";
		column.AddChild(startButton);
		var progress = UiKit.Button("Progress", () => ShowProgress(scenario.LevelId));
		progress.Name = "OpenProgress";
		column.AddChild(progress);
		var lower = new HBoxContainer();
		var help = UiKit.Button("How to play", ShowCaseFile);
		help.Name = "CaseFile";
		help.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		lower.AddChild(help);
		var settings = UiKit.Button("Settings", ShowSettings);
		settings.Name = "OpenSettings";
		settings.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		lower.AddChild(settings);
		var quit = UiKit.Button("Quit", () => GetTree().Quit());
		quit.Name = "QuitGame";
		lower.AddChild(quit);
		column.AddChild(lower);
	}

	private void AddCaseSelector(VBoxContainer column)
	{
		var levels = new OptionButton { Name = "LevelSelector", CustomMinimumSize = new Vector2(0, 38) };

		for (int index = 0; index < ScenarioCatalog.Levels.Count; index++)
		{
			LevelData level = ScenarioCatalog.Levels[index];
			levels.AddItem(level.Name + " / " + level.Difficulty);

			if (level.Id == scenario.LevelId)
			{
				levels.Select(index);
			}
		}
		levels.ItemSelected += index =>
		{
			scenario = ScenarioCatalog.SelectScenario(ScenarioCatalog.Scenarios.First(item => item.LevelId == ScenarioCatalog.Levels[(int)index].Id).Id);
			randomSituation = true;
			PopulateCases();
			RefreshSelection();
		};
		levels.GetPopup().CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Linear;
		column.AddChild(levels);
		caseSelector = new OptionButton { Name = "CaseSelector", CustomMinimumSize = new Vector2(0, 38) };
		PopulateCases();
		caseSelector.GetPopup().CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Linear;
		caseSelector.ItemSelected += index =>
		{
			ScenarioData[] cases = ScenarioCatalog.Scenarios.Where(item => item.LevelId == scenario.LevelId).ToArray();
			randomSituation = index == 0;

			if (!randomSituation)
			{
				scenario = ScenarioCatalog.SelectScenario(cases[(int)index - 1].Id);
			}
			RefreshSelection();
		};
		caseSelector.TooltipText = "Choose a random case or a specific investigation.";
		column.AddChild(caseSelector);
		recordLabel = UiKit.Text(RecordText(), 14);
		column.AddChild(recordLabel);
		RefreshSelectionText();
	}

	private void PopulateCases()
	{
		caseSelector.Clear();
		caseSelector.AddItem("Random case");
		caseSelector.Select(0);
		ScenarioData[] cases = ScenarioCatalog.Scenarios.Where(item => item.LevelId == scenario.LevelId).ToArray();

		for (int index = 0; index < cases.Length; index++)
		{
			caseSelector.AddItem($"{cases[index].Number:00} / {cases[index].Title}");

			if (!randomSituation && cases[index].Id == scenario.Id)
			{
				caseSelector.Select(index + 1);
			}
		}
	}

	private string RecordText()
	{
		return $"{scenario.RequiredFindings} problems / {scenario.InspectionBudget} inspections";
	}

	private void RefreshSelection()
	{
		RefreshSelectionText();
		captionText.Text = scenario.LevelName.ToUpperInvariant();
		RemoveChild(housePreview);
		housePreview.QueueFree();
		BuildHousePreview();
		MoveChild(housePreview, 1);
	}

	private void RefreshSelectionText()
	{
		recordLabel.Text = RecordText();
	}

	private void BeginInvestigation()
	{
		if (randomSituation)
		{
			scenario = ScenarioCatalog.SelectRandomScenario(scenario.LevelId);
		}
		GetTree().ChangeSceneToFile("res://scenes/core/game_manager.tscn");
	}

	private void BuildCaption()
	{
		var caption = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
		caption.AddThemeStyleboxOverride("panel", UiKit.Box("333b30", 10));
		AddChild(caption);
		caption.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomRight);
		caption.OffsetLeft = -236;
		caption.OffsetRight = -28;
		caption.OffsetTop = -56;
		caption.OffsetBottom = -24;
		captionText = UiKit.Text(scenario.LevelName.ToUpperInvariant(), 12, false);
		captionText.AddThemeColorOverride("font_color", new Color("e5dcc4"));
		caption.AddChild(captionText);
	}

	public string GetCaseId() => scenario.Id;

	private void BuildHousePreview()
	{
		var container = new SubViewportContainer { Name = "HousePreview", TextureFilter = TextureFilterEnum.Nearest, Stretch = true, MouseFilter = MouseFilterEnum.Ignore };
		housePreview = container;
		AddChild(container);
		container.AnchorLeft = 0.365f;
		container.AnchorRight = 1;
		container.AnchorBottom = 1;
		var viewport = new SubViewport { Size = new Vector2I(730, 648), TransparentBg = true, GuiDisableInput = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
		container.AddChild(viewport);
		var house = GD.Load<PackedScene>(scenario.LevelScene).Instantiate<Node2D>();
		house.Modulate = new Color(0.83f, 0.82f, 0.75f);
		viewport.AddChild(house);
		var frames = new SpriteFrames();
		frames.RemoveAnimation("default");
		frames.AddAnimation("Idle");
		var texture = GD.Load<Texture2D>("res://assets/characters/Bob_idle_anim.png");

		for (int i = 0; i < 6; i++)
		{
			frames.AddFrame("Idle", new AtlasTexture { Atlas = texture, Region = new Rect2((18 + i) * 16, 0, 16, 32) });
		}
		frames.SetAnimationSpeed("Idle", 4);
		var investigator = new AnimatedSprite2D { Name = "Investigator", Position = house.GetNodeOrNull<Marker2D>("PlayerSpawn")?.Position ?? new Vector2(336, 408), Offset = new Vector2(-8, -32), Centered = false, SpriteFrames = frames, TextureFilter = TextureFilterEnum.Nearest };
		house.AddChild(investigator);
		investigator.Play("Idle");

		foreach (Sprite2D sprite in ElectronicDevice.ResolveAll(house, scenario.Appliances))
		{
			sprite.AddChild(new ApplianceIndicator { DeviceSize = sprite.GetRect().Size, DeviceOrigin = sprite.GetRect().Position, ZIndex = 5 });
		}
	}

	private void ShowCaseFile()
	{
		if (caseFilePage != null)
		{
			return;
		}

		caseFilePage = UiKit.Fill(new Control { Name = "CaseFilePage" });
		AddChild(caseFilePage);
		caseFilePage.AddChild(UiKit.Fill(new ColorRect { Color = new Color("14271edb") }));
		var panel = new PanelContainer();
		caseFilePage.AddChild(panel);
		panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
		panel.OffsetLeft = -370;
		panel.OffsetRight = 370;
		panel.OffsetTop = -278;
		panel.OffsetBottom = 278;
		var layout = new VBoxContainer();
		panel.AddChild(layout);
		layout.AddChild(UiKit.Caption("HIDDEN WATTS / FIELD GUIDE"));
		layout.AddChild(UiKit.Text("How to investigate", 28));
		var scroll = new ScrollContainer
		{
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		layout.AddChild(scroll);
		var content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		scroll.AddChild(content);
		string[] titles = { "1  Observe", "2  Inspect", "3  Resolve" };
		string[] descriptions =
		{
			"Approach a device and press E. Its first impression is free.",
			"Spend one inspection to compare the readings with the household routine. Extra history expands when you need it.",
            "Choose the fix supported by the evidence, then apply it. Review saved readings as often as you need."
		};

		for (int i = 0; i < titles.Length; i++)
		{
			content.AddChild(UiKit.Text(titles[i], 20));
			content.AddChild(UiKit.Text(descriptions[i], 16));
		}
		content.AddChild(UiKit.Caption("Need a lead? N opens the case file, including an optional room usage comparison."));
		content.AddChild(UiKit.Caption("WASD / arrows  Move     E  Examine     N  Case file     Esc  Return"));
		var close = UiKit.Primary("Back to the household selection", CloseCaseFile);
		layout.AddChild(close);
		close.GrabFocus();
	}

	private void ShowProgress(string levelId)
	{
		if (progressPage != null)
		{
			RemoveChild(progressPage);
			progressPage.QueueFree();
		}
		progressPage = UiKit.Fill(new Control { Name = "ProgressWindow" });
		AddChild(progressPage);
		progressPage.AddChild(UiKit.Fill(new ColorRect { Color = new Color("14271edb") }));
		var panel = new PanelContainer { Name = "ProgressPanel" };
		progressPage.AddChild(panel);
		panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
		panel.OffsetLeft = -440;
		panel.OffsetRight = 440;
		panel.OffsetTop = -292;
		panel.OffsetBottom = 292;
		var layout = new VBoxContainer();
		panel.AddChild(layout);
		var header = new HBoxContainer();
		var heading = UiKit.Text("Your progress", 28);
		heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		header.AddChild(heading);
		header.AddChild(UiKit.Text(ProgressStore.CompletionSummary, 14, false));
		layout.AddChild(header);
		var columns = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
		columns.AddThemeConstantOverride("separation", 24);
		layout.AddChild(columns);
		var levels = new VBoxContainer { CustomMinimumSize = new Vector2(190, 0) };
		columns.AddChild(levels);

		foreach (LevelData level in ScenarioCatalog.Levels)
		{
			bool selected = level.Id == levelId;
			int caseCount = ScenarioCatalog.Scenarios.Count(item => item.LevelId == level.Id);
			string text = level.Name + $"\n{ProgressStore.CompletedCaseCount(level.Id)}/{caseCount} cases solved";
			Button button = selected ? UiKit.Primary(text, () => ShowProgress(level.Id)) : UiKit.Button(text, () => ShowProgress(level.Id));
			button.Name = "ProgressLevel" + level.Number;
			button.CustomMinimumSize = new Vector2(190, 64);
			levels.AddChild(button);
		}
		var details = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
		columns.AddChild(details);
		LevelData selectedLevel = ScenarioCatalog.Levels.First(level => level.Id == levelId);
		ScenarioData[] cases = ScenarioCatalog.Scenarios.Where(item => item.LevelId == levelId).ToArray();
		int solved = ProgressStore.CompletedCaseCount(levelId);
		var levelTitle = UiKit.Text(selectedLevel.Name, 23);
		levelTitle.Name = "ProgressLevelTitle";
		details.AddChild(levelTitle);
		var summary = UiKit.Text($"{solved}/{cases.Length} cases solved", 16);
		summary.Name = "ProgressCaseCount";
		details.AddChild(summary);
		details.AddChild(new ProgressBar { Value = 100.0 * solved / cases.Length, ShowPercentage = false, CustomMinimumSize = new Vector2(0, 7) });
		var scroll = new ScrollContainer
		{
			HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		details.AddChild(scroll);
		var list = new VBoxContainer { Name = "CaseRecords", SizeFlagsHorizontal = SizeFlags.ExpandFill };
		list.AddThemeConstantOverride("separation", 6);
		scroll.AddChild(list);

		foreach (ScenarioData item in cases)
		{
			ProgressStore.Record record = ProgressStore.Get(item.Id);
			var row = new HBoxContainer { CustomMinimumSize = new Vector2(0, 32) };
			var label = UiKit.Text(item.Title, 16);
			label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			row.AddChild(label);
			string result = record.Completions > 0 ? $"{record.Medal} / {record.Score} pts" : "Not solved";
			var score = UiKit.Text(result, 14, false);
			score.CustomMinimumSize = new Vector2(145, 0);
			score.HorizontalAlignment = HorizontalAlignment.Right;
			row.AddChild(score);
			list.AddChild(UiKit.Card(row, "ffffff", 6));
		}
		var footer = new HBoxContainer();
		var note = UiKit.Caption("Solve any case to complete a household. Each case keeps its own best score.");
		note.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		footer.AddChild(note);
		var back = UiKit.Primary("Return", CloseProgress);
		back.Name = "CloseProgress";
		back.CustomMinimumSize = new Vector2(150, 44);
		footer.AddChild(back);
		layout.AddChild(footer);
		back.GrabFocus();
	}

	private void CloseProgress()
	{
		progressPage?.QueueFree();
		progressPage = null;
		startButton.GrabFocus();
	}

	private void ShowSettings()
	{
		if (settingsPage != null)
		{
			return;
		}

		settingsPage = UiKit.Fill(new Control { Name = "AudioSettings" });
		AddChild(settingsPage);
		settingsPage.AddChild(UiKit.Fill(new ColorRect { Color = new Color("14271edb") }));
		var panel = new PanelContainer();
		settingsPage.AddChild(panel);
		panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
		panel.OffsetLeft = -280;
		panel.OffsetRight = 280;
		panel.OffsetTop = -170;
		panel.OffsetBottom = 170;
		var content = new VBoxContainer();
		panel.AddChild(content);
		content.AddChild(UiKit.Caption("HIDDEN WATTS / SETTINGS"));
		content.AddChild(UiKit.Text("Audio", 28));
		content.AddChild(SoundEffects.CreateMusicVolumeControl());
		content.AddChild(SoundEffects.CreateVolumeControl());
		content.AddChild(UiKit.Caption("Menu music plays while choosing a household. Move a slider fully left to mute it."));
		var back = UiKit.Primary("Back", CloseSettings);
		back.Name = "CloseSettings";
		content.AddChild(back);
		back.GrabFocus();
	}

	private void CloseSettings()
	{
		settingsPage?.QueueFree();
		settingsPage = null;
		startButton.GrabFocus();
	}

	private void CloseCaseFile()
	{
		if (caseFilePage == null)
		{
			return;
		}

		caseFilePage.QueueFree();
		caseFilePage = null;
		startButton.GrabFocus();
	}

	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is not InputEventKey key || !key.Pressed || key.Keycode != Key.Escape)
		{
			return;
		}

		if (progressPage != null)
		{
			CloseProgress();
		}
		else if (settingsPage != null)
		{
			CloseSettings();
		}
		else if (caseFilePage != null)
		{
			CloseCaseFile();
		}
	}
}
