# Lesson 48: Dialogue System

## Learning Objectives
- Understand dialogue system architecture using a singleton manager
- Design a JSON-based dialogue data format for branching conversations
- Parse JSON dialogue files in C# using Godot's `Json` class
- Build a DialogueManager that tracks state and emits signals
- Implement a typewriter text effect using `VisibleCharacters`
- Create a Dialogue UI panel with speaker name, text, and player choices
- Wire up NPC interaction to trigger dialogue

## Content

### The Singleton Pattern

A dialogue system needs to be accessible from anywhere in the game. When the player interacts with an NPC, that NPC needs to tell the dialogue system to start a conversation. The UI needs to listen for dialogue events. The best way to handle this in Godot is with an **autoloaded singleton**.

An autoload is a node that Godot adds to the scene tree automatically when the game starts. Every other node can access it.

To set up an autoload in Godot:
1. Go to Project > Project Settings > Autoload
2. Add your script path and give it a name (e.g., "DialogueManager")

In code, other scripts access it like this:

```csharp
var dm = GetNode<DialogueManager>("/root/DialogueManager");
dm.StartDialogue("merchant_greeting");
```

### Architecture Overview

```
DialogueManager (Autoload Singleton)
  - Loads dialogue data from JSON files
  - Tracks current dialogue state
  - Emits signals when dialogue changes

DialogueUI (CanvasLayer)
  - Displays speaker name, text, and choices
  - Handles typewriter effect
  - Listens to DialogueManager signals

NPC (Area2D)
  - Has a dialogue ID
  - When player presses interact, tells DialogueManager to start
```

---

### JSON-Based Dialogue Data

#### Why JSON?

JSON is human-readable, easy to edit, and well-supported in C# and Godot. Storing dialogue in JSON files separates content from code, making it easy to add or modify conversations without changing scripts.

#### Dialogue Data Format

Here is the format we will use:

```json
{
    "dialogue_id": "merchant_greeting",
    "nodes": {
        "start": {
            "speaker": "Merchant",
            "text": "Welcome to my shop! What brings you here today?",
            "choices": [
                {
                    "text": "I want to buy something.",
                    "next": "buy_menu"
                },
                {
                    "text": "Just browsing, thanks.",
                    "next": "browsing"
                },
                {
                    "text": "Goodbye.",
                    "next": "end"
                }
            ]
        },
        "buy_menu": {
            "speaker": "Merchant",
            "text": "Take a look at my wares! I have potions, swords, and shields.",
            "choices": [
                {
                    "text": "I will take a health potion.",
                    "next": "buy_potion",
                    "action": "give_item:health_potion"
                },
                {
                    "text": "Never mind.",
                    "next": "end"
                }
            ]
        },
        "buy_potion": {
            "speaker": "Merchant",
            "text": "Here you go! One health potion. Stay safe out there.",
            "next": "end"
        },
        "browsing": {
            "speaker": "Merchant",
            "text": "No problem! Let me know if you need anything.",
            "next": "end"
        }
    }
}
```

#### Dialogue Node Structure

Each dialogue node has:
- **speaker**: The name displayed above the text
- **text**: The dialogue line
- **choices**: (Optional) Array of player choices, each with display text and the ID of the next node
- **next**: (If no choices) The ID of the next node, or "end" to close the dialogue
- **action**: (Optional) A string command like "give_item:health_potion"

#### Loading JSON in C#

```csharp
using Godot;
using System.Collections.Generic;

public class DialogueData
{
    public string DialogueId { get; set; }
    public Dictionary<string, DialogueNode> Nodes { get; set; }
}

public class DialogueNode
{
    public string Speaker { get; set; }
    public string Text { get; set; }
    public string Next { get; set; }
    public List<DialogueChoice> Choices { get; set; }
    public string Action { get; set; }
}

public class DialogueChoice
{
    public string Text { get; set; }
    public string Next { get; set; }
    public string Action { get; set; }
}
```

To load and parse the JSON:

```csharp
public DialogueData LoadDialogue(string path)
{
    using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
    if (file == null)
    {
        GD.PrintErr($"Failed to open dialogue file: {path}");
        return null;
    }

    string jsonText = file.GetAsText();
    var json = new Json();
    Error error = json.Parse(jsonText);

    if (error != Error.Ok)
    {
        GD.PrintErr($"JSON parse error: {json.GetErrorMessage()}");
        return null;
    }

    var data = new DialogueData();
    var root = json.Data.AsGodotDictionary();

    data.DialogueId = root["dialogue_id"].AsString();
    data.Nodes = new Dictionary<string, DialogueNode>();

    var nodes = root["nodes"].AsGodotDictionary();
    foreach (var key in nodes.Keys)
    {
        var nodeDict = nodes[key].AsGodotDictionary();
        var node = new DialogueNode
        {
            Speaker = nodeDict.ContainsKey("speaker")
                ? nodeDict["speaker"].AsString() : "",
            Text = nodeDict.ContainsKey("text")
                ? nodeDict["text"].AsString() : "",
            Next = nodeDict.ContainsKey("next")
                ? nodeDict["next"].AsString() : null,
            Action = nodeDict.ContainsKey("action")
                ? nodeDict["action"].AsString() : null,
        };

        if (nodeDict.ContainsKey("choices"))
        {
            node.Choices = new List<DialogueChoice>();
            var choices = nodeDict["choices"].AsGodotArray();
            foreach (var choice in choices)
            {
                var choiceDict = choice.AsGodotDictionary();
                node.Choices.Add(new DialogueChoice
                {
                    Text = choiceDict["text"].AsString(),
                    Next = choiceDict["next"].AsString(),
                    Action = choiceDict.ContainsKey("action")
                        ? choiceDict["action"].AsString() : null,
                });
            }
        }

        data.Nodes[key.AsString()] = node;
    }

    return data;
}
```

---

### The Dialogue Manager

The DialogueManager is the central controller. It holds the current dialogue state and emits signals that the UI listens to.

```csharp
using Godot;
using System.Collections.Generic;

public partial class DialogueManager : Node
{
    [Signal]
    public delegate void DialogueStartedEventHandler(string speaker, string text);

    [Signal]
    public delegate void DialogueChoicesEventHandler(string[] choices);

    [Signal]
    public delegate void DialogueEndedEventHandler();

    [Signal]
    public delegate void ItemReceivedEventHandler(string itemId);

    private Dictionary<string, DialogueData> _loadedDialogues = new();
    private DialogueData _currentDialogue;
    private string _currentNodeId;
    private bool _isActive = false;

    public bool IsActive => _isActive;

    public void LoadDialogueFile(string dialogueId, string filePath)
    {
        var data = LoadDialogue(filePath);
        if (data != null)
        {
            _loadedDialogues[dialogueId] = data;
        }
    }

    public void StartDialogue(string dialogueId)
    {
        if (!_loadedDialogues.ContainsKey(dialogueId))
        {
            GD.PrintErr($"Dialogue not found: {dialogueId}");
            return;
        }

        _currentDialogue = _loadedDialogues[dialogueId];
        _currentNodeId = "start";
        _isActive = true;

        ShowCurrentNode();
    }

    public void SelectChoice(int choiceIndex)
    {
        if (_currentDialogue == null || _currentNodeId == null)
            return;

        var node = _currentDialogue.Nodes[_currentNodeId];
        if (node.Choices == null || choiceIndex >= node.Choices.Count)
            return;

        var choice = node.Choices[choiceIndex];

        // Execute action if present
        if (!string.IsNullOrEmpty(choice.Action))
        {
            ExecuteAction(choice.Action);
        }

        // Advance to next node
        AdvanceToNode(choice.Next);
    }

    public void AdvanceLine()
    {
        if (_currentDialogue == null || _currentNodeId == null)
            return;

        var node = _currentDialogue.Nodes[_currentNodeId];

        // If the node has choices, do nothing (wait for choice selection)
        if (node.Choices != null && node.Choices.Count > 0)
            return;

        // Execute action if present
        if (!string.IsNullOrEmpty(node.Action))
        {
            ExecuteAction(node.Action);
        }

        // Advance to next node
        if (!string.IsNullOrEmpty(node.Next))
        {
            AdvanceToNode(node.Next);
        }
        else
        {
            EndDialogue();
        }
    }

    private void AdvanceToNode(string nodeId)
    {
        if (nodeId == "end")
        {
            EndDialogue();
            return;
        }

        if (!_currentDialogue.Nodes.ContainsKey(nodeId))
        {
            GD.PrintErr($"Dialogue node not found: {nodeId}");
            EndDialogue();
            return;
        }

        _currentNodeId = nodeId;
        ShowCurrentNode();
    }

    private void ShowCurrentNode()
    {
        var node = _currentDialogue.Nodes[_currentNodeId];

        EmitSignal(SignalName.DialogueStarted, node.Speaker, node.Text);

        if (node.Choices != null && node.Choices.Count > 0)
        {
            string[] choiceTexts = new string[node.Choices.Count];
            for (int i = 0; i < node.Choices.Count; i++)
            {
                choiceTexts[i] = node.Choices[i].Text;
            }
            EmitSignal(SignalName.DialogueChoices, choiceTexts);
        }
    }

    private void EndDialogue()
    {
        _isActive = false;
        _currentDialogue = null;
        _currentNodeId = null;
        EmitSignal(SignalName.DialogueEnded);
    }

    private void ExecuteAction(string action)
    {
        if (action.StartsWith("give_item:"))
        {
            string itemId = action.Substring("give_item:".Length);
            EmitSignal(SignalName.ItemReceived, itemId);
        }
    }

    // JSON loading method (same as shown above)
    private DialogueData LoadDialogue(string path)
    {
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr($"Failed to open: {path}");
            return null;
        }

        string jsonText = file.GetAsText();
        var json = new Json();
        if (json.Parse(jsonText) != Error.Ok)
        {
            GD.PrintErr($"JSON error: {json.GetErrorMessage()}");
            return null;
        }

        var data = new DialogueData();
        var root = json.Data.AsGodotDictionary();

        data.DialogueId = root["dialogue_id"].AsString();
        data.Nodes = new Dictionary<string, DialogueNode>();

        var nodes = root["nodes"].AsGodotDictionary();
        foreach (var key in nodes.Keys)
        {
            var nodeDict = nodes[key].AsGodotDictionary();
            var dialogueNode = new DialogueNode
            {
                Speaker = nodeDict.ContainsKey("speaker")
                    ? nodeDict["speaker"].AsString() : "",
                Text = nodeDict.ContainsKey("text")
                    ? nodeDict["text"].AsString() : "",
                Next = nodeDict.ContainsKey("next")
                    ? nodeDict["next"].AsString() : null,
                Action = nodeDict.ContainsKey("action")
                    ? nodeDict["action"].AsString() : null,
            };

            if (nodeDict.ContainsKey("choices"))
            {
                dialogueNode.Choices = new List<DialogueChoice>();
                var choices = nodeDict["choices"].AsGodotArray();
                foreach (var choice in choices)
                {
                    var choiceDict = choice.AsGodotDictionary();
                    dialogueNode.Choices.Add(new DialogueChoice
                    {
                        Text = choiceDict["text"].AsString(),
                        Next = choiceDict["next"].AsString(),
                        Action = choiceDict.ContainsKey("action")
                            ? choiceDict["action"].AsString() : null,
                    });
                }
            }

            data.Nodes[key.AsString()] = dialogueNode;
        }

        return data;
    }
}
```

---

### Typewriter Text Effect

The typewriter effect reveals text character by character, simulating someone typing. This is achieved using a Timer:

```csharp
public partial class TypewriterLabel : RichTextLabel
{
    [Export]
    public float CharacterDelay = 0.03f;

    private string _fullText = "";
    private int _visibleCharacters = 0;
    private float _timer = 0.0f;
    private bool _isTyping = false;

    public bool IsTyping => _isTyping;

    public void ShowTextWithTypewriter(string text)
    {
        _fullText = text;
        Text = text;
        _visibleCharacters = 0;
        VisibleCharacters = 0;
        _isTyping = true;
        _timer = 0.0f;
    }

    public void SkipToEnd()
    {
        VisibleCharacters = -1; // -1 means show all
        _isTyping = false;
    }

    public override void _Process(double delta)
    {
        if (!_isTyping)
            return;

        _timer += (float)delta;

        if (_timer >= CharacterDelay)
        {
            _timer = 0.0f;
            _visibleCharacters++;
            VisibleCharacters = _visibleCharacters;

            if (_visibleCharacters >= _fullText.Length)
            {
                _isTyping = false;
            }
        }
    }
}
```

The key property is `VisibleCharacters` on `RichTextLabel`. Setting it to a number reveals only that many characters. Setting it to -1 shows all characters.

---

### Dialogue UI

The dialogue UI panel shows the speaker name, the dialogue text (with typewriter effect), and any available choices:

```csharp
public partial class DialogueUI : CanvasLayer
{
    private PanelContainer _panel;
    private Label _speakerLabel;
    private RichTextLabel _textLabel;
    private VBoxContainer _choicesContainer;
    private float _typewriterTimer = 0.0f;
    private float _charDelay = 0.03f;
    private string _fullText = "";
    private int _visibleChars = 0;
    private bool _isTyping = false;
    private bool _hasChoices = false;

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
        _fullText = text;
        _textLabel.Text = text;
        _textLabel.VisibleCharacters = 0;
        _visibleChars = 0;
        _isTyping = true;
        _hasChoices = false;

        // Clear old choices
        foreach (Node child in _choicesContainer.GetChildren())
        {
            child.QueueFree();
        }
    }

    private void OnDialogueChoices(string[] choices)
    {
        _hasChoices = true;

        // Only show choices after typing finishes
        if (!_isTyping)
        {
            DisplayChoices(choices);
        }
        else
        {
            // Store choices to display later
            _pendingChoices = choices;
        }
    }

    private string[] _pendingChoices = null;

    private void DisplayChoices(string[] choices)
    {
        foreach (Node child in _choicesContainer.GetChildren())
        {
            child.QueueFree();
        }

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

    private void OnChoiceSelected(int index)
    {
        var dm = GetNode<DialogueManager>("/root/DialogueManager");
        dm.SelectChoice(index);
    }

    private void OnDialogueEnded()
    {
        _panel.Visible = false;
        _isTyping = false;
        _pendingChoices = null;
    }

    public override void _Process(double delta)
    {
        // Typewriter effect
        if (_isTyping)
        {
            _typewriterTimer += (float)delta;
            if (_typewriterTimer >= _charDelay)
            {
                _typewriterTimer = 0.0f;
                _visibleChars++;
                _textLabel.VisibleCharacters = _visibleChars;

                if (_visibleChars >= _fullText.Length)
                {
                    _isTyping = false;

                    // Show pending choices if any
                    if (_pendingChoices != null)
                    {
                        DisplayChoices(_pendingChoices);
                        _pendingChoices = null;
                    }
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
                // Advance to next line
                var dm = GetNode<DialogueManager>("/root/DialogueManager");
                dm.AdvanceLine();
            }

            GetViewport().SetInputAsHandled();
        }
    }
}
```

---

### NPC Interaction

NPCs are Area2D nodes that detect when the player is nearby and respond to the interact key:

```csharp
public partial class NPC : Area2D
{
    [Export]
    public string DialogueId = "default";

    [Export]
    public string NpcName = "NPC";

    [Export]
    public string DialogueFilePath = "res://dialogue/default.json";

    private bool _playerInRange = false;
    private Label _promptLabel;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;

        _promptLabel = GetNode<Label>("PromptLabel");
        if (_promptLabel != null)
        {
            _promptLabel.Visible = false;
        }

        // Load the dialogue file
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
```

## Summary
- The **singleton pattern** (autoload) makes the DialogueManager accessible from any script in the project.
- **JSON dialogue files** separate content from code, making conversations easy to author and modify.
- The **DialogueManager** tracks the current node, emits signals for UI updates, and handles branching through choices.
- The **typewriter effect** uses `VisibleCharacters` on `RichTextLabel` with a per-frame timer.
- **Branching dialogue** is achieved by giving each choice a `next` field pointing to another node ID.
- **NPC interaction** uses `Area2D` body detection to trigger dialogue when the player presses the interact key.

## Next Steps
In the next lesson, you will build the inventory system with item data, an item database, inventory slots, and equipment management.
