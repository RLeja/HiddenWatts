using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using HiddenWatts.Scripts.Gameplay;
using HiddenWatts.Scripts.Gameplay.Data;

namespace HiddenWatts.Scripts.Ui;

public partial class GameHud : Control
{
    private Label status;
    private Label objective;
    private PanelContainer counter;
    private PanelContainer prompt;
    private Label promptText;
    private PanelContainer toast;
    private Label toastText;
    private float toastTime;
    private Control modal;
    private PanelContainer paper;
    private Label title;
    private Label context;
    private Button closeButton;
    private ScrollContainer scroll;
    private VBoxContainer body;
    private HBoxContainer navigation;
    private HBoxContainer footer;
    private Button notesButton;
    private Tween transition;
    private bool nightUsage = true;

    public event Action InspectRequested;
    public event Action<int> ActionRequested;
    public event Action CloseRequested;
    public event Action NotesRequested;
    public event Action ResumeRequested;
    public event Action RestartRequested;
    public event Action MenuRequested;
    public event Action FinishRequested;
    public event Action NewCaseRequested;
    public event Action NextLevelRequested;

    public Func<int, Texture2D> DevicePreview { get; set; }
    public CasePanel OpenPanel { get; private set; } = CasePanel.None;
    public bool ModalOpen => OpenPanel != CasePanel.None;

    public override void _Ready()
    {
        Theme = UiKit.CreateTheme();
        MouseFilter = MouseFilterEnum.Ignore;
        BuildHud();
        BuildModal();
    }

    private void BuildHud()
    {
        var stack = new VBoxContainer();
        stack.AddThemeConstantOverride("separation", 3);
        status = UiKit.Text("", 16, false);
        objective = UiKit.Caption("");
        stack.AddChild(status);
        stack.AddChild(objective);
        counter = UiKit.Card(stack, "f5f6efed", 12);
        counter.Name = "InspectionCounter";
        counter.Position = new Vector2(20, 20);
        AddChild(counter);
        notesButton = UiKit.Button("N  Case file", () => NotesRequested?.Invoke());
        notesButton.Name = "OpenNotes";
        AddChild(notesButton);
        notesButton.SetAnchorsAndOffsetsPreset(LayoutPreset.TopRight);
        notesButton.OffsetLeft = -164;
        notesButton.OffsetRight = -20;
        notesButton.OffsetTop = 20;
        notesButton.OffsetBottom = 64;
        promptText = UiKit.Text("", 16, false);
        promptText.HorizontalAlignment = HorizontalAlignment.Center;
        prompt = UiKit.Card(promptText, "f5f6eff5", 12);
        prompt.Name = "InteractionPrompt";
        prompt.Visible = false;
        prompt.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(prompt);
        prompt.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterBottom);
        prompt.OffsetLeft = -330;
        prompt.OffsetRight = 330;
        prompt.OffsetTop = -70;
        prompt.OffsetBottom = -22;
        toastText = UiKit.Text("", 15);
        toast = UiKit.Card(toastText, "e0eede", 16);
        toast.Visible = false;
        toast.MouseFilter = MouseFilterEnum.Ignore;
        AddChild(toast);
        toast.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop);
        toast.OffsetLeft = -210;
        toast.OffsetRight = 210;
        toast.OffsetTop = 20;
        toast.OffsetBottom = 74;
    }

    private void BuildModal()
    {
        modal = UiKit.Fill(new Control { Name = "Modal", Visible = false, MouseFilter = MouseFilterEnum.Stop });
        AddChild(modal);
        modal.AddChild(UiKit.Fill(new ColorRect { Color = new Color("14271edb") }));
        paper = new PanelContainer { Name = "CasePaper" };
        paper.AddThemeStyleboxOverride("panel", UiKit.Box("f5f6ef", 28));
        modal.AddChild(paper);
        paper.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        ResizeModal();
        Resized += ResizeModal;
        var layout = new VBoxContainer();
        layout.AddThemeConstantOverride("separation", 18);
        paper.AddChild(layout);
        var header = new HBoxContainer();
        var heading = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        heading.AddThemeConstantOverride("separation", 4);
        context = UiKit.Caption("HIDDEN WATTS / INVESTIGATION");
        title = UiKit.Text("", 28);
        heading.AddChild(context);
        heading.AddChild(title);
        header.AddChild(heading);
        closeButton = UiKit.Button("Return", () => CloseRequested?.Invoke());
        closeButton.Name = "ClosePanel";
        closeButton.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        header.AddChild(closeButton);
        layout.AddChild(header);
        navigation = new HBoxContainer();
        navigation.Name = "PageNavigation";
        layout.AddChild(navigation);
        scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        layout.AddChild(scroll);
        body = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        body.AddThemeConstantOverride("separation", 18);
        scroll.AddChild(body);
        footer = new HBoxContainer();
        footer.Name = "PageActions";
        layout.AddChild(footer);
    }

    private void ResizeModal()
    {
        Vector2 available = GetViewportRect().Size;
        float width = Mathf.Min(900, available.X - 48);
        float height = Mathf.Min(604, available.Y - 36);
        paper.OffsetLeft = -width / 2;
        paper.OffsetRight = width / 2;
        paper.OffsetTop = -height / 2;
        paper.OffsetBottom = height / 2;
    }

    public override void _Process(double delta)
    {
        if (toastTime <= 0)
        {
            return;
        }

        toastTime -= (float)delta;
        toast.Visible = toastTime > 0;
    }

    public void RefreshStatus(HouseholdCase session)
    {
        status.Text = $"{session.Resolved.Count} / {session.Scenario.RequiredFindings} problems solved";
        objective.Text = $"{session.InspectionsRemaining} inspections left";
    }

    public void SetNearby(string applianceName, bool inspected, bool unfinished = false)
    {
        prompt.Visible = applianceName != null && !ModalOpen;
        promptText.Text = applianceName == null ? "" : $"E  {(unfinished ? "Continue" : inspected ? "Review" : "Examine")} {applianceName}";

    }

    public void Message(string text)
    {
        toastText.Text = text;
        toast.Visible = true;
        toastTime = 5;
    }

    private void Open(CasePanel panel, string heading, string section)
    {
        bool entering = !ModalOpen;
        ClearChildren(body);
        ClearChildren(footer);
        ClearChildren(navigation);
        OpenPanel = panel;
        modal.Visible = true;
        counter.Visible = notesButton.Visible = false;
        prompt.Visible = toast.Visible = false;
        title.Text = heading;
        context.Text = "HIDDEN WATTS / " + section.ToUpperInvariant();
        closeButton.Visible = panel != CasePanel.Results;
        navigation.Visible = false;
        scroll.ScrollVertical = 0;

        if (entering)
        {
            transition?.Kill();
            modal.Modulate = new Color(1, 1, 1, 0);
            transition = CreateTween();
            transition.TweenProperty(modal, "modulate:a", 1, 0.16).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
        }
    }

    private static void ClearChildren(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            parent.RemoveChild(child);
            child.QueueFree();
        }
    }

    public void HideModal()
    {
        OpenPanel = CasePanel.None;
        modal.Visible = false;
        counter.Visible = notesButton.Visible = true;
    }

    private void Nav(string text, string name, bool selected, Action pressed, bool enabled = true)
    {
        navigation.Visible = true;
        Button button = selected ? UiKit.Primary(text, pressed) : UiKit.Button(text, pressed);
        button.Name = name;
        button.Disabled = !enabled;
        navigation.AddChild(button);
    }

    private Button PrimaryAction(string text, Action action, string name = "")
    {
        var spacer = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        foreach (Control child in footer.GetChildren())
        {
            if (child is Label)
            {
                child.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            }
        }
        footer.AddChild(spacer);
        Button button = UiKit.Primary(text, action);
        if (!string.IsNullOrEmpty(name))
        {
            button.Name = name;
        }
        button.CustomMinimumSize = new Vector2(210, 46);
        footer.AddChild(button);
        return button;
    }

    private static void Notice(VBoxContainer parent, string heading, string text, string color = "e8eee4")
    {
        var content = new VBoxContainer();
        content.AddThemeConstantOverride("separation", 6);
        content.AddChild(UiKit.Text(heading, 18));
        content.AddChild(UiKit.Text(text, 16));
        parent.AddChild(UiKit.Card(content, color));
    }

    public void ShowBriefing(HouseholdCase session)
    {
        ScenarioData scenario = session.Scenario;
        Open(CasePanel.Briefing, scenario.LevelName, "Your assignment / " + scenario.Difficulty);
        var assignment = new HBoxContainer { Name = "BriefingAssignment" };
        assignment.AddThemeConstantOverride("separation", 24);
        var caseBrief = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        caseBrief.AddThemeConstantOverride("separation", 8);
        var situation = UiKit.Text(scenario.Title, 23);
        situation.Name = "SituationTitle";
        caseBrief.AddChild(situation);
        caseBrief.AddChild(UiKit.Text(scenario.Summary, 17));
        assignment.AddChild(caseBrief);
        var goal = new VBoxContainer { CustomMinimumSize = new Vector2(155, 0) };
        goal.AddThemeConstantOverride("separation", 6);
        goal.AddChild(UiKit.Caption("YOUR GOAL"));
        goal.AddChild(UiKit.Text($"{scenario.RequiredFindings} problems\n{scenario.InspectionBudget} inspections", 18, false));
        assignment.AddChild(goal);
        body.AddChild(UiKit.Card(assignment, "ffffff", 16));
        body.AddChild(UiKit.Caption("HOW TO INVESTIGATE"));
        var steps = new HBoxContainer { Name = "BriefingFlow" };
        steps.AddThemeConstantOverride("separation", 10);
        string[] labels = { "Observe", "Inspect", "Resolve" };
        string[] descriptions =
        {
            "Approach a device and read its free first impression.",
            "Compare its usage with the household routine.",
            "Choose a fix supported by the evidence."
        };

        for (int i = 0; i < labels.Length; i++)
        {
            if (i > 0)
            {
                var arrow = UiKit.Text("→", 26, false);
                arrow.VerticalAlignment = VerticalAlignment.Center;
                arrow.CustomMinimumSize = new Vector2(28, 0);
                arrow.HorizontalAlignment = HorizontalAlignment.Center;
                steps.AddChild(arrow);
            }
            var column = new VBoxContainer();
            column.AddThemeConstantOverride("separation", 8);
            column.AddChild(UiKit.Text(labels[i], 20));
            column.AddChild(UiKit.Text(descriptions[i], 16));
            steps.AddChild(UiKit.Card(column, "e8eee4", 16));
        }
        body.AddChild(steps);
        body.AddChild(UiKit.Caption("Need a lead? Open N: Case file → Room usage."));
        var controls = new HBoxContainer { Name = "BriefingControls", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        controls.AddThemeConstantOverride("separation", 26);

        foreach (var control in new[] { ("WASD / arrows", "Move"), ("E", "Examine"), ("N", "Case file") })
        {
            var shortcut = new VBoxContainer();
            shortcut.AddThemeConstantOverride("separation", 2);
            var key = UiKit.Caption(control.Item1);
            key.AutowrapMode = TextServer.AutowrapMode.Off;
            shortcut.AddChild(key);
            shortcut.AddChild(UiKit.Text(control.Item2, 15, false));
            controls.AddChild(shortcut);
        }
        footer.AddChild(controls);
        var start = UiKit.Primary("Start investigating", () => CloseRequested?.Invoke());
        start.Name = "EnterHousehold";
        start.CustomMinimumSize = new Vector2(210, 46);
        start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        footer.AddChild(start);
        start.GrabFocus();
    }

    public void ShowDevice(HouseholdCase session, int selected, string feedback = "")
    {
        ShowDevicePage(session, selected, !string.IsNullOrEmpty(feedback), feedback);
    }

    private void ShowDevicePage(HouseholdCase session, int selected, bool choosing, string feedback = "", bool observing = false)
    {
        ApplianceData appliance = session.Appliances[selected];
        bool inspected = session.Inspected.Contains(appliance.Id);
        bool evidenceAvailable = session.EvidenceAvailable(appliance.Id);
        bool done = session.Resolved.Contains(appliance.Id) || session.Cleared.Contains(appliance.Id);
        Open(CasePanel.Device, appliance.Name, appliance.Room + " / Device investigation");
        Nav(inspected ? "Observed" : "Observe", "ObserveStep", !inspected || observing, () => ShowObservation(session, selected));
        Nav(evidenceAvailable ? "Evidence" : "Collect readings", "EvidenceStep", inspected && !choosing && !done && !observing, () => ShowDevicePage(session, selected, false), inspected);
        Nav(done ? "Complete" : "Choose a fix", "DecisionStep", (choosing || done) && !observing, () => ShowDevicePage(session, selected, true), inspected);
        if (inspected && !evidenceAvailable && !choosing && !observing)
        {
            var collection = new EvidenceCollection
            {
                Name = "EvidenceCollection",
                TimingZoneWidth = session.Scenario.TimingZoneWidth,
                DeviceTexture = DevicePreview?.Invoke(selected)
            };
            collection.Collected += () =>
            {
                if (session.CollectEvidence(appliance.Id))
                {
                    SoundEffects.Play(this, "Sample");
                    ShowDevicePage(session, selected, false);
                }
            };
            body.AddChild(collection);
            footer.AddChild(UiKit.Text("Inspection started / Resuming costs nothing.", 14, false));
            PrimaryAction("Choose a fix", () => ShowDevicePage(session, selected, true), "ChooseFix");
            return;
        }

        var columns = new HBoxContainer();
        columns.AddThemeConstantOverride("separation", 24);
        body.AddChild(columns);
        columns.AddChild(DeviceCard(appliance, selected, inspected, done, observing || !inspected, session.Cleared.Contains(appliance.Id)));
        var details = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        columns.AddChild(details);

        if (!string.IsNullOrEmpty(feedback) && !done && !choosing)
        {
            Notice(details, done ? "Investigation updated" : "Review your choice", feedback, done ? "deeddd" : "f6e8d2");
        }

        if (done && !observing)
        {
            bool solved = session.Resolved.Contains(appliance.Id);
            Notice(details, solved ? "\u2713 Waste stopped" : "\u2713 Normal use confirmed", solved
                ? $"This fix avoids approximately {appliance.DailySavingsKwh:0.00} kWh every day. Your case file has been updated."
                : "This device's routine is reasonable. Follow another lead.", "deeddd");
            details.AddChild(UiKit.Text(appliance.Evidence));
            PrimaryAction("Continue investigating", () => CloseRequested?.Invoke());
        }
        else if (!inspected || observing)
        {
            Observation(details, session, appliance, selected);
        }
        else if (choosing)
        {
            Decisions(details, session, appliance, !string.IsNullOrEmpty(feedback));
        }
        else
        {
            Evidence(details, appliance);
            footer.AddChild(UiKit.Caption("Saved evidence / reviewing costs nothing"));
            PrimaryAction("Choose a fix", () => ShowDevicePage(session, selected, true), "ChooseFix");
        }
    }

    private PanelContainer DeviceCard(ApplianceData appliance, int index, bool inspected, bool done, bool observing, bool cleared)
    {
        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 12);
        Texture2D texture = DevicePreview?.Invoke(index);

        if (texture != null)
        {
            var image = new TextureRect
            {
                Texture = texture,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                TextureFilter = TextureFilterEnum.Nearest,
                CustomMinimumSize = new Vector2(0, 110)
            };
            column.AddChild(image);
        }
        if (done || !inspected)
        {
            column.AddChild(UiKit.Caption(done ? (cleared ? "\u2713 NORMAL USE" : "\u2713 RESOLVED") : "FREE OBSERVATION"));
        }
        if (!observing)
        {
            column.AddChild(UiKit.Text(appliance.Observation, 16));
        }
        var panel = UiKit.Card(column, "e7ede2", 18);
        panel.CustomMinimumSize = new Vector2(205, 0);
        panel.SizeFlagsHorizontal = SizeFlags.Fill;
        panel.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        return panel;
    }

    private void ShowObservation(HouseholdCase session, int selected)
    {
        ShowDevicePage(session, selected, false, "", true);
    }

    private void Observation(VBoxContainer parent, HouseholdCase session, ApplianceData appliance, int selected)
    {
        var observation = new VBoxContainer();
        observation.AddThemeConstantOverride("separation", 6);
        observation.AddChild(UiKit.Caption("WHAT YOU SEE"));
        observation.AddChild(UiKit.Text(appliance.Observation, 17));
        parent.AddChild(UiKit.Card(observation, "ffffff", 14));
        var conversation = new HomeownerConversation
        {
            Name = "HomeownerConversation",
            Dialogue = appliance.Dialogue,
            AlreadyHeard = session.HasHeardConversation(appliance.Id),
            LastQuestion = session.GetLastQuestion(appliance.Id),
            AnsweredQuestions = session.GetAnsweredQuestions(appliance.Id),
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        conversation.FollowUpAnswered += index => session.RecordFollowUpAnswer(appliance.Id, index);
        Button inspect = null;
        conversation.Completed += () =>
        {
            session.HearConversation(appliance.Id);

            if (inspect != null)
            {
                inspect.Disabled = session.InspectionsRemaining == 0;
            }
        };
        parent.AddChild(conversation);
        bool inspected = session.Inspected.Contains(appliance.Id);
        footer.AddChild(UiKit.Caption(inspected ? "Inspection saved / review is free" : $"Free observation / {session.InspectionsRemaining} inspections left"));

        if (inspected)
        {
            PrimaryAction(session.EvidenceAvailable(appliance.Id) ? "Review evidence" : "Collect readings", () => ShowDevicePage(session, selected, false));
            return;
        }

        inspect = PrimaryAction("Inspect device / 1 inspection", () => InspectRequested?.Invoke(), "InspectButton");
        inspect.Disabled = session.InspectionsRemaining == 0;

        if (session.InspectionsRemaining == 0)
        {
            parent.AddChild(UiKit.Caption("No inspections left. Review devices you have already inspected."));
        }
    }

    private static void Evidence(VBoxContainer parent, ApplianceData appliance)
    {
        var overview = new VBoxContainer { Name = "EvidenceOverview" };
        parent.AddChild(overview);
        var details = new VBoxContainer { Name = "EvidenceDetails", Visible = false };
        parent.AddChild(details);
        overview.AddThemeConstantOverride("separation", 14);
        var metrics = new HBoxContainer { Name = "EvidenceReadings" };
        metrics.AddThemeConstantOverride("separation", 20);
        metrics.AddChild(EvidenceReading(appliance.Usage.Watts.ToString("N0"), "W", "Active power"));
        metrics.AddChild(new VSeparator());
        metrics.AddChild(EvidenceReading(appliance.Usage.DailyKwh[^1].ToString("0.###"), "kWh", "Latest daily use"));
        overview.AddChild(UiKit.Card(metrics, "ffffff", 16));
        var finding = new HBoxContainer();
        finding.AddThemeConstantOverride("separation", 14);
        finding.AddChild(new ColorRect
        {
            Color = UiKit.Accent,
            CustomMinimumSize = new Vector2(3, 0),
            MouseFilter = MouseFilterEnum.Ignore
        });
        var findingText = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        findingText.AddThemeConstantOverride("separation", 6);
        findingText.AddChild(UiKit.Caption("FROM THE USAGE LOG"));
        var findingBody = UiKit.Text(appliance.Evidence, 17);
        findingBody.Name = "EvidenceFinding";
        findingText.AddChild(findingBody);
        finding.AddChild(findingText);
        overview.AddChild(UiKit.Card(finding, "e7ede2", 16));
        var links = new HBoxContainer();
        links.AddThemeConstantOverride("separation", 12);
        overview.AddChild(links);

        void ShowDetails(bool history)
        {
            overview.Visible = false;
            details.Visible = true;
            ClearChildren(details);
            var header = new HBoxContainer();
            var heading = UiKit.Text(history ? "Usage history" : "Daily routine", 21);
            heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            header.AddChild(heading);
            var back = UiKit.Button("Summary", () =>
            {
                details.Visible = false;
                overview.Visible = true;
            });
            back.Name = "EvidenceSummary";
            header.AddChild(back);
            details.AddChild(header);

            if (history)
            {
                details.AddChild(UiKit.Card(new UsageHistoryChart
                {
                    Name = "DailyHistory",
                    Values = appliance.Usage.DailyKwh,
                    CustomMinimumSize = new Vector2(0, 110)
                }, "ffffff", 14));
                var notes = new VBoxContainer();
                notes.AddThemeConstantOverride("separation", 12);

                foreach (string entry in appliance.Usage.History)
                {
                    string[] parts = entry.Split(new[] { " / " }, 2, StringSplitOptions.None);
                    string value = parts[^1].Trim();

                    if (string.Equals(value, appliance.Evidence.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (parts.Length == 2)
                    {
                        var note = new VBoxContainer();
                        note.AddThemeConstantOverride("separation", 3);
                        note.AddChild(UiKit.Caption(parts[0]));
                        note.AddChild(UiKit.Text(value));
                        notes.AddChild(note);
                    }
                    else
                    {
                        notes.AddChild(UiKit.Text(value));
                    }
                }
                details.AddChild(notes);
            }
            else
            {
                var readings = new GridContainer { Name = "RoutineReadings", Columns = 2 };
                readings.AddThemeConstantOverride("h_separation", 20);
                readings.AddThemeConstantOverride("v_separation", 14);

                foreach (var reading in new[]
                {
                    ("Operating time", appliance.Usage.OperatingTime),
                    ("Recent change", appliance.Usage.RecentChange),
                    ("Overnight", appliance.Usage.Overnight),
                    ("Standby", appliance.Usage.Standby)
                })
                {
                    var label = UiKit.Caption(reading.Item1);
                    label.CustomMinimumSize = new Vector2(110, 0);
                    readings.AddChild(label);
                    var value = UiKit.Text(reading.Item2);
                    value.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                    readings.AddChild(value);
                }
                details.AddChild(UiKit.Card(readings, "ffffff", 18));
            }
        }

        var routine = UiKit.Button("Daily routine  →", () => ShowDetails(false));
        routine.Name = "OpenRoutine";
        routine.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        links.AddChild(routine);
        var history = UiKit.Button("Usage history  →", () => ShowDetails(true));
        history.Name = "OpenHistory";
        history.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        links.AddChild(history);
    }

    private static VBoxContainer EvidenceReading(string value, string unit, string label)
    {
        var column = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        column.AddThemeConstantOverride("separation", 6);
        column.AddChild(UiKit.Caption(label));
        var number = new HBoxContainer();
        number.AddThemeConstantOverride("separation", 7);
        number.AddChild(UiKit.Text(value, 30, false));
        var suffix = UiKit.Text(unit, 16, false);
        suffix.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        suffix.AddThemeColorOverride("font_color", UiKit.Muted);
        number.AddChild(suffix);
        column.AddChild(number);
        return column;
    }

    private void Decisions(VBoxContainer parent, HouseholdCase session, ApplianceData appliance, bool incorrect)
    {
        parent.AddThemeConstantOverride("separation", 10);
        parent.AddChild(UiKit.Text("Which change addresses the evidence?", 20));
        var instruction = UiKit.Caption(incorrect
            ? "\u2715 Incorrect fix / −50 points. Review the evidence and choose again."
            : "Select a fix, then apply it. An incorrect fix costs 50 points.");
        if (incorrect)
        {
            instruction.AddThemeColorOverride("font_color", new Color("a43c36"));
        }
        parent.AddChild(instruction);
        int selectedAction = -1;
        var apply = PrimaryAction("Apply selected fix", () => ActionRequested?.Invoke(selectedAction), "ApplyFix");
        apply.Disabled = true;
        var group = new ButtonGroup();

        for (int index = 0; index < appliance.Actions.Count; index++)
        {
            int choice = index;
            bool tried = session.WasActionTried(appliance.Id, index);
            var button = UiKit.Button("", () => { selectedAction = choice; apply.Disabled = false; });
            button.Name = "Action" + index;
            button.ToggleMode = true;
            button.ButtonGroup = group;
            button.CustomMinimumSize = new Vector2(300, tried ? 82 : 70);
            button.Disabled = tried;
            button.TooltipText = "";
            var chosen = UiKit.Box("c9ddcd", 12);
            chosen.BorderColor = UiKit.Accent;
            chosen.BorderWidthLeft = 3;
            button.AddThemeStyleboxOverride("pressed", chosen);
            button.AddThemeStyleboxOverride("hover_pressed", chosen);
            var rejected = UiKit.Box("f7e3df", 14);
            rejected.BorderColor = new Color("bc5147");
            rejected.BorderWidthLeft = 3;
            button.AddThemeStyleboxOverride("disabled", rejected);
            var row = UiKit.Fill(new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore });
            row.OffsetLeft = 14;
            row.OffsetRight = -14;
            row.OffsetTop = 10;
            row.OffsetBottom = -10;
            var icon = UiKit.Text(tried ? "\u2715" : "\u25cb", 18, false);
            icon.CustomMinimumSize = new Vector2(24, 0);
            icon.VerticalAlignment = VerticalAlignment.Center;
            icon.AddThemeColorOverride("font_color", tried ? new Color("a43c36") : UiKit.Accent);
            row.AddChild(icon);
            var copy = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter };
            copy.AddThemeConstantOverride("separation", 3);
            var text = UiKit.Text(appliance.Actions[index].Text, 16);
            text.AddThemeColorOverride("font_color", tried ? new Color("863c35") : UiKit.Ink);
            copy.AddChild(text);
            if (tried)
            {
                var verdict = UiKit.Caption("Incorrect / already tried");
                verdict.AddThemeColorOverride("font_color", new Color("a43c36"));
                copy.AddChild(verdict);
            }
            row.AddChild(copy);
            button.AddChild(row);
            button.Toggled += active => icon.Text = active ? "\u25cf" : "\u25cb";
            parent.AddChild(button);
        }
    }

    private static PanelContainer Metric(string value, string label, string color = "ffffff")
    {
        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 4);
        column.AddChild(UiKit.Text(value, 27));
        column.AddChild(UiKit.Caption(label));
        return UiKit.Card(column, color, 16);
    }

    public void ShowNotes(HouseholdCase session)
    {
        ShowCaseFile(session, "Case");
    }

    private void ShowCaseFile(HouseholdCase session, string page)
    {
        ScenarioData scenario = session.Scenario;
        Open(CasePanel.Notes, scenario.LevelName, "Case file");

        foreach (string name in new[] { "Case", "Room usage", "Evidence" })
        {
            string selected = name;
            Nav(name, name.Replace(" ", "") + "Page", page == name, () => ShowCaseFile(session, selected));
        }

        if (page == "Case")
        {
            body.AddChild(UiKit.Text(scenario.Title, 25));
            body.AddChild(UiKit.Text(scenario.Summary, 18));
            var row = new HBoxContainer();
            row.AddChild(Metric($"{session.Resolved.Count} / {scenario.RequiredFindings}", "problems solved"));
            row.AddChild(Metric(session.InspectionsRemaining.ToString(), "inspections left"));
            body.AddChild(row);
            int unfinished = session.Appliances.Count(item => session.Inspected.Contains(item.Id)
                && !session.Resolved.Contains(item.Id) && !session.Cleared.Contains(item.Id));
            Notice(body, unfinished > 0 ? $"{unfinished} unfinished inspection{(unfinished == 1 ? "" : "s")}" : "Your next step", unfinished > 0
                ? "An amber clock marks devices you inspected but have not finished. Return to collect readings or choose a fix. Continuing costs no extra inspection."
                : session.InspectionsRemaining > 0
                    ? "Walk up to a device and press E. Read the free observation before deciding to inspect."
                    : "Review the Evidence page. You can still fix devices you have already inspected.");
            body.AddChild(UiKit.Caption("Need a lead? Room usage compares daytime and overnight demand. It is an optional tool, not another task to complete."));
        }
        else if (page == "Room usage")
        {
            UsageOverview(session);
        }
        else
        {
            if (session.Inspected.Count == 0)
            {
                Notice(body, "No inspections yet", "Your device readings will be collected here. Walk up to a highlighted appliance and press E.");
            }

            foreach (ApplianceData appliance in session.Appliances.Where(item => session.Inspected.Contains(item.Id)))
            {
                var entry = new VBoxContainer();
                bool pending = !session.EvidenceAvailable(appliance.Id);
                string state = pending ? "Readings not collected" : session.Resolved.Contains(appliance.Id) ? "Resolved" : session.Cleared.Contains(appliance.Id) ? "Normal use" : "Needs a decision";
                entry.AddChild(UiKit.Caption(appliance.Room.ToUpperInvariant() + " / " + state));
                entry.AddChild(UiKit.Text(appliance.Name, 20));
                entry.AddChild(UiKit.Text(pending
                    ? "Return to this device to collect its readings. The inspection is already paid for."
                    : appliance.Evidence));
                body.AddChild(UiKit.Card(entry));
            }
        }

        if (session.InspectionsRemaining == 0)
        {
            footer.AddChild(UiKit.Button("Close case with current findings", () => FinishRequested?.Invoke()));
        }
        PrimaryAction("Back to the household", () => CloseRequested?.Invoke());
    }

    private void UsageOverview(HouseholdCase session)
    {
        body.AddChild(UiKit.Text("Compare rooms before choosing an inspection. High demand is a lead, not proof of waste.", 16));
        var modes = new HBoxContainer();
        var group = new ButtonGroup();
        var day = UiKit.Button("Daytime / 14:00", () => { nightUsage = false; ShowCaseFile(session, "Room usage"); });
        var night = UiKit.Button("Overnight / 02:00", () => { nightUsage = true; ShowCaseFile(session, "Room usage"); });
        day.ToggleMode = night.ToggleMode = true;
        day.ButtonGroup = night.ButtonGroup = group;
        day.ButtonPressed = !nightUsage;
        night.ButtonPressed = nightUsage;
        modes.AddChild(day);
        modes.AddChild(night);
        body.AddChild(modes);
        var readings = session.Appliances.Select(item => item.Room).Distinct()
            .Select(room => (Room: room, Watts: session.RoomPower(room, nightUsage))).OrderByDescending(item => item.Watts).ToArray();
        double maximum = Math.Max(1, readings.Max(item => item.Watts));

        var chart = new VBoxContainer();
        chart.AddThemeConstantOverride("separation", 14);
        body.AddChild(UiKit.Card(chart, "ffffff", 16));

        foreach (var reading in readings)
        {
            var row = new VBoxContainer();
            row.AddThemeConstantOverride("separation", 5);
            var heading = new HBoxContainer();
            var room = UiKit.Text(reading.Room, 17);
            room.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            heading.AddChild(room);
            heading.AddChild(UiKit.Text($"{reading.Watts:0} W", 17, false));
            row.AddChild(heading);
            row.AddChild(new ProgressBar { Value = reading.Watts / maximum * 100, ShowPercentage = false, CustomMinimumSize = new Vector2(0, 7) });
            chart.AddChild(row);
        }
        body.AddChild(UiKit.Caption("Illustrative recorded power for this case. Bars compare rooms in the selected period; fixes update the readings."));
    }

    public void ShowPause()
    {
        Open(CasePanel.Pause, "Take a moment", "Investigation paused");
        body.AddChild(UiKit.Text("WASD / arrows   Move\nE   Examine a device\nN   Case file and optional room usage\nEsc   Return to the household", 18));
        body.AddChild(SoundEffects.CreateVolumeControl());
        body.AddChild(UiKit.Button("Restart this case", () => RestartRequested?.Invoke()));
        body.AddChild(UiKit.Button("Return to main menu", () => MenuRequested?.Invoke()));
        PrimaryAction("Continue investigating", () => ResumeRequested?.Invoke()).GrabFocus();
    }

    public void ShowResults(HouseholdCase session, CaseResult result)
    {
        ShowReport(session, result, "Impact");
    }

    private void ShowReport(HouseholdCase session, CaseResult result, string page)
    {
        ScenarioData scenario = session.Scenario;
        Open(CasePanel.Results, session.Solved ? "You found the hidden watts." : "Investigation closed", scenario.LevelName + " / Case report");
        Nav("Your impact", "ImpactPage", page == "Impact", () => ShowReport(session, result, "Impact"));
        Nav("Findings", "DetailsPage", page == "Findings", () => ShowReport(session, result, "Findings"));
        Nav("Calculations", "CalculationsPage", page == "Calculations", () => ShowReport(session, result, "Calculations"));

        if (page == "Impact")
        {
            var hero = new HBoxContainer();
            var score = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
            var label = UiKit.Text($"{result.Medal} / {result.Score} pts", 34);
            label.AddThemeColorOverride("font_color", new Color("edf4df"));
            score.AddChild(label);
            var best = UiKit.Caption(result.IsNewBest ? "NEW PERSONAL BEST" : $"Personal best: {result.PreviousBest} points");
            best.AddThemeColorOverride("font_color", new Color("bfdbc9"));
            score.AddChild(best);
            hero.AddChild(score);
            var solved = UiKit.Text($"{result.Correct}/{scenario.RequiredFindings}\nproblems solved", 20);
            solved.CustomMinimumSize = new Vector2(180, 0);
            solved.AddThemeColorOverride("font_color", new Color("edf4df"));
            hero.AddChild(solved);
            body.AddChild(UiKit.Card(hero, "244d39", 22));
            var impact = new HBoxContainer();
            impact.AddChild(Metric($"{result.MonthlyKwh:0.0} kWh", "electricity saved / month"));
            impact.AddChild(Metric($"EUR {result.MonthlyCost:0.00}", "bill reduction / month"));
            impact.AddChild(Metric($"{result.MonthlyEmissions:0.0} kg", "CO2 avoided / month"));
            body.AddChild(impact);
            body.AddChild(UiKit.Caption($"{result.InspectionsUsed} inspections used  /  {result.Wrong} incorrect fixes "));
            body.AddChild(UiKit.Caption("Savings are estimates. Open Calculations to see how they were worked out."));
        }
        else if (page == "Findings")
        {
            foreach (ApplianceData appliance in session.Appliances.Where(item => item.MajorProblem))
            {
                var finding = new VBoxContainer();
                finding.AddChild(UiKit.Caption(session.Resolved.Contains(appliance.Id) ? "RESOLVED" : "MISSED"));
                finding.AddChild(UiKit.Text(appliance.Name + $" / {appliance.DailySavingsKwh:0.00} kWh per day", 20));
                finding.AddChild(UiKit.Text(appliance.CorrectAction.Text));
                body.AddChild(UiKit.Card(finding));
            }
            body.AddChild(UiKit.Button("Replay this case", () => RestartRequested?.Invoke()));
            body.AddChild(UiKit.Button("Try another case in this home", () => NewCaseRequested?.Invoke()));
        }
        else
        {
            ShowResultCalculations(session, result);
        }
        footer.AddChild(UiKit.Button("Main menu", () => MenuRequested?.Invoke()));

        if (session.Solved && ScenarioCatalog.HasNextLevel)
        {
            PrimaryAction("Next household", () => NextLevelRequested?.Invoke(), "NextHousehold").GrabFocus();
        }
        else
        {
            PrimaryAction("Try another case", () => NewCaseRequested?.Invoke()).GrabFocus();
        }
    }

    private void ShowResultCalculations(HouseholdCase session, CaseResult result)
    {
        ScenarioData scenario = session.Scenario;
        var columns = new HBoxContainer { Name = "ResultCalculations" };
        columns.AddThemeConstantOverride("separation", 20);
        body.AddChild(columns);
        var savings = new VBoxContainer();
        savings.AddChild(UiKit.Text("Estimated savings", 21));
        double daily = result.MonthlyKwh / 30;
        var formulas = new[]
        {
            ("ELECTRICITY / 30 DAYS", $"{daily:0.###} kWh/day × 30 days = {result.MonthlyKwh:0.0} kWh"),
            ("BILL REDUCTION", $"{result.MonthlyKwh:0.0} kWh × EUR {scenario.PricePerKwh:0.00}/kWh = EUR {result.MonthlyCost:0.00}"),
            ("EMISSIONS AVOIDED", $"{result.MonthlyKwh:0.0} kWh × {scenario.EmissionsPerKwh:0.00} kg CO2/kWh = {result.MonthlyEmissions:0.0} kg CO2")
        };

        foreach (var formula in formulas)
        {
            var block = new VBoxContainer();
            block.AddThemeConstantOverride("separation", 4);
            block.AddChild(UiKit.Caption(formula.Item1));
            block.AddChild(UiKit.Text(formula.Item2, 16));
            savings.AddChild(block);
        }
        savings.AddChild(UiKit.Caption("Based only on the problems you resolved. Values are rounded and use illustrative case assumptions."));
        columns.AddChild(UiKit.Card(savings));
        int fixes = result.Correct * HouseholdCase.PointsPerProblem;
        int unused = result.Correct > 0 ? session.InspectionsRemaining * HouseholdCase.UnusedInspectionBonus : 0;
        int normalInspections = session.Appliances.Count(item => session.Inspected.Contains(item.Id) && !item.MajorProblem);
        int clean = session.Solved && result.Wrong == 0 && result.InspectionsUsed == result.Correct ? 50 : 0;
        int mistakes = result.Wrong * HouseholdCase.WrongActionPenalty;
        int normalPenalty = normalInspections * HouseholdCase.UnhelpfulInspectionPenalty;
        int subtotal = fixes + unused + clean - mistakes - normalPenalty;
        var points = new VBoxContainer();
        points.AddThemeConstantOverride("separation", 6);
        points.AddChild(UiKit.Text("Your score", 21));
        var rows = new[]
        {
            ("Problems resolved", $"+{fixes}"),
            ("Unused inspections", $"+{unused}"),
            ("Clean investigation bonus", $"+{clean}"),
            ("Incorrect fixes", mistakes > 0 ? $"−{mistakes}" : "0"),
            ("Inspections of normal devices", normalPenalty > 0 ? $"−{normalPenalty}" : "0"),
            ("Subtotal", subtotal.ToString()),
            ("Difficulty multiplier", $"×{scenario.ScoreMultiplier:0.##}"),
            ("Final score", $"{result.Score} pts")
        };

        foreach (var entry in rows)
        {
            var row = new HBoxContainer();
            var label = UiKit.Text(entry.Item1, 15);
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            row.AddChild(label);
            row.AddChild(UiKit.Text(entry.Item2, 16, false));
            points.AddChild(row);
        }
        points.AddChild(UiKit.Caption("Clean bonus: no incorrect fixes or normal-device inspections. Scores are rounded to whole points, with a minimum of 0."));
        columns.AddChild(UiKit.Card(points));
    }

    public bool BlocksWorldClick(Vector2 point)
    {
        return ModalOpen || notesButton.GetGlobalRect().HasPoint(point);
    }
}
