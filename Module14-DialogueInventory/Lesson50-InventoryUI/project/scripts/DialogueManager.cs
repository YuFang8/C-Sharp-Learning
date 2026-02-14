using Godot;
using System.Collections.Generic;

/// <summary>
/// Autoloaded singleton that manages dialogue state.
/// Loads dialogue from JSON, tracks current conversation, and emits signals for the UI.
/// </summary>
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

    public override void _Ready()
    {
        GD.Print("DialogueManager ready.");
    }

    /// <summary>
    /// Loads a dialogue JSON file and registers it with the given ID.
    /// </summary>
    public void LoadDialogueFile(string dialogueId, string filePath)
    {
        var data = ParseDialogueFile(filePath);
        if (data != null)
        {
            _loadedDialogues[dialogueId] = data;
            GD.Print($"Loaded dialogue: {dialogueId}");
        }
    }

    /// <summary>
    /// Starts a dialogue conversation by its registered ID.
    /// </summary>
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

    /// <summary>
    /// Called when the player selects a dialogue choice.
    /// </summary>
    public void SelectChoice(int choiceIndex)
    {
        if (_currentDialogue == null || _currentNodeId == null)
            return;

        if (!_currentDialogue.Nodes.ContainsKey(_currentNodeId))
            return;

        var node = _currentDialogue.Nodes[_currentNodeId];
        if (node.Choices == null || choiceIndex >= node.Choices.Count)
            return;

        var choice = node.Choices[choiceIndex];

        if (!string.IsNullOrEmpty(choice.Action))
        {
            ExecuteAction(choice.Action);
        }

        AdvanceToNode(choice.Next);
    }

    /// <summary>
    /// Advances to the next line of dialogue (for nodes without choices).
    /// </summary>
    public void AdvanceLine()
    {
        if (_currentDialogue == null || _currentNodeId == null)
            return;

        if (!_currentDialogue.Nodes.ContainsKey(_currentNodeId))
            return;

        var node = _currentDialogue.Nodes[_currentNodeId];

        // If the node has choices, do not advance (wait for choice selection)
        if (node.Choices != null && node.Choices.Count > 0)
            return;

        if (!string.IsNullOrEmpty(node.Action))
        {
            ExecuteAction(node.Action);
        }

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
            GD.Print($"Action: giving item '{itemId}'");
        }
    }

    private DialogueData ParseDialogueFile(string path)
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
            GD.PrintErr($"JSON parse error in {path}: {json.GetErrorMessage()}");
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
