using Godot;

/// <summary>
/// NPC that the player can interact with to start dialogue.
/// Uses an Area2D to detect when the player is nearby.
/// </summary>
public partial class NPC : Area2D
{
    [Export]
    public string DialogueId = "default";

    [Export]
    public string NpcName = "NPC";

    [Export]
    public string DialogueFilePath = "res://dialogue/merchant.json";

    private bool _playerInRange = false;
    private Label _promptLabel;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;

        _promptLabel = GetNodeOrNull<Label>("PromptLabel");
        if (_promptLabel != null)
        {
            _promptLabel.Visible = false;
        }

        // Load the dialogue file for this NPC
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        dm.LoadDialogueFile(DialogueId, DialogueFilePath);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            _playerInRange = true;
            if (_promptLabel != null)
            {
                _promptLabel.Visible = true;
            }
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            _playerInRange = false;
            if (_promptLabel != null)
            {
                _promptLabel.Visible = false;
            }
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_playerInRange && @event.IsActionPressed("interact"))
        {
            var dm = GetNode<DialogueManager>("/root/DialogueManager");
            if (!dm.IsActive)
            {
                dm.StartDialogue(DialogueId);
                GetViewport().SetInputAsHandled();
            }
        }
    }
}
