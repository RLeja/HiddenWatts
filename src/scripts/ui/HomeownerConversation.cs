using System;
using System.Collections.Generic;
using Godot;
using HiddenWatts.Scripts.Gameplay.Data;

namespace HiddenWatts.Scripts.Ui;

public partial class HomeownerConversation : VBoxContainer
{
    private Label speech;
    private SpeakerPortrait portrait;
    private Button advance;
    private readonly Label[] messages = new Label[2];
    private readonly SpeakerPortrait[] portraits = new SpeakerPortrait[2];
    private PanelContainer replyCard;
    private HBoxContainer questions;
    private HBoxContainer actions;
    private readonly List<Button> questionButtons = new();
    private int selectedQuestion = -1;
    private int lineIndex;
    private float revealTime;
    private bool typing;
    private bool completed;
    private Tween transition;

    public HomeownerDialogueData Dialogue { get; set; } = new();
    public bool AlreadyHeard { get; set; }
    public int LastQuestion { get; set; } = -1;
    public IReadOnlySet<int> AnsweredQuestions { get; set; } = new HashSet<int>();
    public event Action<int> FollowUpAnswered;
    public event Action Completed;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 10);

        for (var index = 0; index < 2; index++)
        {
            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 12);
            var avatar = new SpeakerPortrait
            {
                Name = index == 0 ? "InvestigatorPortrait" : "HomeownerPortrait",
                Homeowner = index == 1,
                CustomMinimumSize = new Vector2(36, 36),
                MouseFilter = MouseFilterEnum.Ignore,
                TextureFilter = TextureFilterEnum.Nearest
            };
            portraits[index] = avatar;
            row.AddChild(avatar);
            var text = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
            text.AddThemeConstantOverride("separation", 6);
            text.AddChild(UiKit.Caption(index == 0 ? "YOU / INVESTIGATOR" : "HOMEOWNER"));
            var message = UiKit.Text(index == 0 ? Dialogue.Question : Dialogue.Reply, 16);
            message.Name = index == 0 ? "InvestigatorMessage" : "HomeownerMessage";
            messages[index] = message;
            text.AddChild(message);
            row.AddChild(text);
            var messageCard = UiKit.Card(row, index == 0 ? "ffffff" : "edf0e3", 12);
            AddChild(messageCard);

            if (index == 1)
            {
                replyCard = messageCard;
            }
        }

        actions = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        advance = UiKit.Button("", Advance);
        advance.Name = "AdvanceConversation";
        advance.CustomMinimumSize = new Vector2(130, 38);
        actions.AddChild(advance);
        AddChild(actions);
        questions = new HBoxContainer { Name = "FollowUpQuestions", Visible = false };
        questions.AddThemeConstantOverride("separation", 8);

        for (int index = 0; index < Dialogue.FollowUps.Count; index++)
        {
            int questionIndex = index;
            var button = UiKit.Button(Dialogue.FollowUps[index].Topic, () => SelectFollowUp(questionIndex));
            button.Name = "FollowUp" + index;
            button.ToggleMode = true;
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.CustomMinimumSize = new Vector2(0, 36);
            button.AddThemeFontSizeOverride("font_size", 14);
            questions.AddChild(button);
            questionButtons.Add(button);
        }

        AddChild(questions);
        selectedQuestion = LastQuestion >= 0 && LastQuestion < Dialogue.FollowUps.Count ? LastQuestion : -1;
        ShowLine(AlreadyHeard ? 1 : 0, AlreadyHeard);
    }

    public override void _Process(double delta)
    {
        if (!typing || !IsVisibleInTree())
        {
            return;
        }

        revealTime += (float)delta;
        speech.VisibleCharacters = Math.Min(speech.Text.Length, (int)(revealTime * 45));

        if (speech.VisibleCharacters >= speech.Text.Length)
        {
            RevealLine();
        }
    }

    private void ShowLine(int index, bool instant = false)
    {
        lineIndex = index;
        messages[0].Text = selectedQuestion < 0 ? Dialogue.Question : Dialogue.FollowUps[selectedQuestion].Question;
        messages[1].Text = selectedQuestion < 0 ? Dialogue.Reply : Dialogue.FollowUps[selectedQuestion].Reply;
        questions.Visible = false;
        revealTime = 0;
        speech = messages[index];
        portrait = portraits[index];
        messages[0].VisibleCharacters = index == 1 ? -1 : 0;
        portraits[0].Speaking = false;
        portraits[1].Speaking = false;
        replyCard.Visible = index == 1;
        speech.VisibleCharacters = 0;
        portrait.Homeowner = index == 1;
        portrait.Speaking = true;
        typing = true;
        advance.Text = "Show line";
        advance.Visible = true;
        actions.Visible = true;
        transition?.Kill();
        messages[0].Modulate = Colors.White;
        messages[1].Modulate = Colors.White;
        speech.Modulate = new Color(1, 1, 1, 0.3f);
        transition = CreateTween();
        transition.TweenProperty(speech, "modulate:a", 1, 0.12);

        if (instant)
        {
            RevealLine();
        }
    }

    private void RevealLine()
    {
        typing = false;
        speech.VisibleCharacters = -1;
        portrait.Speaking = false;
        advance.Text = "Hear reply";
        advance.Visible = lineIndex == 0;
        actions.Visible = advance.Visible;

        if (lineIndex == 1 && selectedQuestion >= 0)
        {
            FollowUpAnswered?.Invoke(selectedQuestion);
        }

        questions.Visible = lineIndex == 1 && questionButtons.Count > 0;

        for (int index = 0; index < questionButtons.Count; index++)
        {
            questionButtons[index].Text = (AnsweredQuestions.Contains(index) ? "✓ " : "") + Dialogue.FollowUps[index].Topic;
            questionButtons[index].SetPressedNoSignal(index == selectedQuestion);
        }

        if (lineIndex == 1 && !completed)
        {
            completed = true;
            Completed?.Invoke();
        }
    }

    public void SelectFollowUp(int index)
    {
        if (typing || !completed || index < 0 || index >= Dialogue.FollowUps.Count)
        {
            return;
        }

        selectedQuestion = index;
        ShowLine(1);
    }

    public void Advance()
    {
        if (typing)
        {
            RevealLine();
            return;
        }

        if (lineIndex == 0)
        {
            ShowLine(1);
        }
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (IsVisibleInTree() && (typing || lineIndex == 0) && @event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Space)
        {
            Advance();
            GetViewport().SetInputAsHandled();
        }
    }

    public bool IsRevealing() => typing;
    public int GetLineIndex() => lineIndex;
}
