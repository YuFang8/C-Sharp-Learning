using System.Collections.Generic;

/// <summary>
/// Data classes for the dialogue system.
/// These represent the structure of dialogue loaded from JSON files.
/// </summary>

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
