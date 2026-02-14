using Godot;
using System.Collections.Generic;

/// <summary>
/// Global debug drawing utility. Toggle with F1.
/// Other scripts call AddPath() and AddCircle() to register shapes,
/// which are drawn this frame and then cleared.
/// </summary>
public partial class DebugDraw : Node2D
{
    private List<(Vector2[] points, Color color)> _lines = new();
    private List<(Vector2 position, float radius, Color color)> _circles = new();
    private bool _enabled = false;
    private Label _debugLabel;

    public override void _Ready()
    {
        // Move to top of draw order
        ZIndex = 100;
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("toggle_debug"))
        {
            _enabled = !_enabled;

            if (_debugLabel != null)
            {
                _debugLabel.Text = _enabled ? "Debug: ON (F1 to toggle)" : "";
            }
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (!_enabled)
        {
            _lines.Clear();
            _circles.Clear();
            return;
        }

        // Draw all registered lines
        foreach (var line in _lines)
        {
            if (line.points.Length < 2)
                continue;

            for (int i = 0; i < line.points.Length - 1; i++)
            {
                DrawLine(line.points[i], line.points[i + 1], line.color, 2.0f);
            }
        }

        // Draw all registered circles
        foreach (var circle in _circles)
        {
            DrawArc(circle.position, circle.radius, 0, Mathf.Tau, 32,
                     circle.color, 1.0f);
        }

        // Clear for next frame
        _lines.Clear();
        _circles.Clear();
    }

    /// <summary>
    /// Register a polyline to draw this frame.
    /// </summary>
    public void AddPath(Vector2[] points, Color color)
    {
        if (_enabled && points != null && points.Length >= 2)
        {
            _lines.Add((points, color));
        }
    }

    /// <summary>
    /// Register a circle outline to draw this frame.
    /// </summary>
    public void AddCircle(Vector2 position, float radius, Color color)
    {
        if (_enabled)
        {
            _circles.Add((position, radius, color));
        }
    }

    public void SetDebugLabel(Label label)
    {
        _debugLabel = label;
    }

    public bool IsEnabled()
    {
        return _enabled;
    }
}
