using Godot;
using System.Collections.Generic;

/// <summary>
/// Generic object pool for Node2D-derived types.
/// Pre-creates instances and reuses them to avoid garbage collection spikes.
/// </summary>
public class ObjectPool<T> where T : Node2D
{
    private readonly PackedScene _scene;
    private readonly Node _parent;
    private readonly Queue<T> _available = new();
    private readonly List<T> _allInstances = new();

    public int AvailableCount => _available.Count;
    public int TotalCount => _allInstances.Count;
    public int ActiveCount => TotalCount - AvailableCount;

    public ObjectPool(PackedScene scene, Node parent, int initialSize)
    {
        _scene = scene;
        _parent = parent;

        // Pre-create instances
        for (int i = 0; i < initialSize; i++)
        {
            T instance = CreateInstance();
            Deactivate(instance);
            _available.Enqueue(instance);
        }

        GD.Print($"Pool created with {initialSize} instances of {typeof(T).Name}");
    }

    /// <summary>
    /// Retrieves an instance from the pool. Creates a new one if the pool is empty.
    /// </summary>
    public T Get()
    {
        T instance;

        if (_available.Count > 0)
        {
            instance = _available.Dequeue();
        }
        else
        {
            // Pool exhausted -- expand dynamically
            instance = CreateInstance();
            GD.Print($"Pool expanded: new {typeof(T).Name} created (total: {TotalCount})");
        }

        Activate(instance);
        return instance;
    }

    /// <summary>
    /// Returns an instance to the pool for reuse.
    /// </summary>
    public void Return(T instance)
    {
        Deactivate(instance);
        _available.Enqueue(instance);
    }

    private T CreateInstance()
    {
        T instance = _scene.Instantiate<T>();
        _parent.AddChild(instance);
        _allInstances.Add(instance);
        return instance;
    }

    private void Activate(Node2D instance)
    {
        instance.Visible = true;
        instance.ProcessMode = Node.ProcessModeEnum.Inherit;
    }

    private void Deactivate(Node2D instance)
    {
        instance.Visible = false;
        instance.ProcessMode = Node.ProcessModeEnum.Disabled;
        instance.Position = new Vector2(-9999, -9999);
    }
}
