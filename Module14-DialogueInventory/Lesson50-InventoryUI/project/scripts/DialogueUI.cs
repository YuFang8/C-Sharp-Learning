using Godot;

/// <summary>
/// UI layer that displays dialogue text with a typewriter effect,
/// speaker name, and choice buttons.
/// </summary>
public partial class DialogueUI : CanvasLayer
{
    private PanelContainer _panel;
    private Label _speakerLabel;
    private RichTextLabel _textLabel;
    private VBoxContainer _choicesContainer;

    // Typewriter state
    private float _typewriterTimer = 0.0f;
    private float _charDelay = 0.03f;
    private string _fullText = "";
    private int _visibleChars = 0;
    private bool _isTyping = false;
    private bool _hasChoices = false;
    private string[] _pendingChoices = null;

    public override void _Ready()
    {
        _panel = GetNode<PanelContainer>("Panel");
        _speakerLabel = GetNode<Label>("Panel/MarginContainer/VBox/SpeakerLabel");
        _textLabel = GetNode<RichTextLabel>("Panel/MarginContainer/VBox/TextLabel");
        _choicesContainer = GetNode<VBoxContainer>(
            "Panel/MarginContainer/VBox/ChoicesContainer");

        _panel.Visible = false;

        // Connect to DialogueManager signals
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        dm.DialogueStarted += OnDialogueStarted;
        dm.DialogueChoices += OnDialogueChoices;
        dm.DialogueEnded += OnDialogueEnded;
    }

    private void OnDialogueStarted(string speaker, string text)
    {
        _panel.Visible = true;
        _speakerLabel.Text = speaker;

        // Start typewriter effect
        _fullText = text;
        _textLabel.Text = text;
        _textLabel.VisibleCharacters = 0;
        _visibleChars = 0;
        _isTyping = true;
        _hasChoices = false;
        _pendingChoices = null;
        _typewriterTimer = 0.0f;

        // Clear old choice buttons
        ClearChoices();
    }

    private void OnDialogueChoices(string[] choices)
    {
        _hasChoices = true;

        if (!_isTyping)
        {
            // Text already finished, show choices immediately
            DisplayChoices(choices);
        }
        else
        {
            // Store choices to show after typing finishes
            _pendingChoices = choices;
        }
    }

    private void OnDialogueEnded()
    {
        _panel.Visible = false;
        _isTyping = false;
        _pendingChoices = null;
        ClearChoices();
    }

    private void DisplayChoices(string[] choices)
    {
        ClearChoices();

        for (int i = 0; i < choices.Length; i++)
        {
            var button = new Button();
            button.Text = $"{i + 1}. {choices[i]}";
            button.Alignment = HorizontalAlignment.Left;

            int choiceIndex = i; // Capture for lambda
            button.Pressed += () => OnChoiceSelected(choiceIndex);

            _choicesContainer.AddChild(button);
        }
    }

    private void ClearChoices()
    {
        foreach (Node child in _choicesContainer.GetChildren())
        {
            child.QueueFree();
        }
    }

    private void OnChoiceSelected(int index)
    {
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        dm.SelectChoice(index);
    }

    public override void _Process(double delta)
    {
        if (!_isTyping)
            return;

        _typewriterTimer += (float)delta;
        if (_typewriterTimer >= _charDelay)
        {
            _typewriterTimer = 0.0f;
            _visibleChars++;
            _textLabel.VisibleCharacters = _visibleChars;

            if (_visibleChars >= _fullText.Length)
            {
                _isTyping = false;

                // Show pending choices now that typing is done
                if (_pendingChoices != null)
                {
                    DisplayChoices(_pendingChoices);
                    _pendingChoices = null;
                }
            }
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_panel.Visible)
            return;

        if (@event.IsActionPressed("interact"))
        {
            if (_isTyping)
            {
                // Skip typewriter, show full text immediately
                _textLabel.VisibleCharacters = -1;
                _isTyping = false;

                if (_pendingChoices != null)
                {
                    DisplayChoices(_pendingChoices);
                    _pendingChoices = null;
                }
            }
            else if (!_hasChoices)
            {
                // Advance to next dialogue line
                var dm = GetNode<DialogueManager>("/root/DialogueManager");
                dm.AdvanceLine();
            }

            GetViewport().SetInputAsHandled();
        }
    }
}
