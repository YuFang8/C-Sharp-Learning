using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// BSP node representing a partition of the dungeon space.
/// </summary>
public class BspNode
{
    public int X, Y, Width, Height;
    public BspNode Left, Right;
    public Rect2I Room;
    public bool HasRoom = false;

    public BspNode(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public bool IsLeaf => Left == null && Right == null;
}

/// <summary>
/// Generates dungeon rooms and corridors using Binary Space Partition.
/// Recursively divides a rectangular space, places rooms in each leaf,
/// and connects siblings with corridors.
/// </summary>
public class BspDungeonGenerator
{
    private int _minRoomSize;
    private int _maxRoomSize;
    private int _minLeafSize;
    private RandomNumberGenerator _rng;
    private List<Rect2I> _rooms = new();
    private List<(Vector2I, Vector2I)> _corridors = new();

    public BspDungeonGenerator(int minRoomSize = 6, int maxRoomSize = 14,
                                int minLeafSize = 10)
    {
        _minRoomSize = minRoomSize;
        _maxRoomSize = maxRoomSize;
        _minLeafSize = minLeafSize;
        _rng = new RandomNumberGenerator();
    }

    public void SetSeed(ulong seed)
    {
        _rng.Seed = seed;
    }

    /// <summary>
    /// Generates rooms and corridors for a dungeon of the given dimensions.
    /// </summary>
    public (List<Rect2I> rooms, List<(Vector2I, Vector2I)> corridors)
        Generate(int width, int height, int maxSplits)
    {
        _rooms.Clear();
        _corridors.Clear();

        // Leave a 1-tile border around the dungeon
        var root = new BspNode(1, 1, width - 2, height - 2);
        SplitNode(root, maxSplits);
        CreateRooms(root);
        CreateCorridors(root);

        return (_rooms, _corridors);
    }

    private void SplitNode(BspNode node, int remainingSplits)
    {
        if (remainingSplits <= 0)
            return;

        bool canSplitH = node.Height >= _minLeafSize * 2;
        bool canSplitV = node.Width >= _minLeafSize * 2;

        if (!canSplitH && !canSplitV)
            return;

        bool splitHorizontal;
        if (!canSplitV)
            splitHorizontal = true;
        else if (!canSplitH)
            splitHorizontal = false;
        else
            splitHorizontal = _rng.Randf() > 0.5f;

        if (splitHorizontal)
        {
            int splitY = _rng.RandiRange(
                node.Y + _minLeafSize,
                node.Y + node.Height - _minLeafSize
            );

            node.Left = new BspNode(node.X, node.Y,
                                     node.Width, splitY - node.Y);
            node.Right = new BspNode(node.X, splitY,
                                      node.Width,
                                      node.Y + node.Height - splitY);
        }
        else
        {
            int splitX = _rng.RandiRange(
                node.X + _minLeafSize,
                node.X + node.Width - _minLeafSize
            );

            node.Left = new BspNode(node.X, node.Y,
                                     splitX - node.X, node.Height);
            node.Right = new BspNode(splitX, node.Y,
                                      node.X + node.Width - splitX,
                                      node.Height);
        }

        SplitNode(node.Left, remainingSplits - 1);
        SplitNode(node.Right, remainingSplits - 1);
    }

    private void CreateRooms(BspNode node)
    {
        if (node.IsLeaf)
        {
            int maxW = Math.Min(_maxRoomSize, node.Width - 2);
            int maxH = Math.Min(_maxRoomSize, node.Height - 2);

            if (maxW < _minRoomSize || maxH < _minRoomSize)
            {
                // Leaf too small for a room, use the maximum available space
                maxW = Math.Max(maxW, 3);
                maxH = Math.Max(maxH, 3);
            }

            int roomWidth = _rng.RandiRange(
                Math.Min(_minRoomSize, maxW), maxW);
            int roomHeight = _rng.RandiRange(
                Math.Min(_minRoomSize, maxH), maxH);

            int roomX = _rng.RandiRange(
                node.X + 1,
                Math.Max(node.X + 1, node.X + node.Width - roomWidth - 1)
            );
            int roomY = _rng.RandiRange(
                node.Y + 1,
                Math.Max(node.Y + 1, node.Y + node.Height - roomHeight - 1)
            );

            node.Room = new Rect2I(roomX, roomY, roomWidth, roomHeight);
            node.HasRoom = true;
            _rooms.Add(node.Room);
            return;
        }

        if (node.Left != null)
            CreateRooms(node.Left);
        if (node.Right != null)
            CreateRooms(node.Right);
    }

    private void CreateCorridors(BspNode node)
    {
        if (node.IsLeaf)
            return;

        if (node.Left != null && node.Right != null)
        {
            var leftRoom = GetRoom(node.Left);
            var rightRoom = GetRoom(node.Right);

            if (leftRoom.HasValue && rightRoom.HasValue)
            {
                var leftCenter = new Vector2I(
                    leftRoom.Value.Position.X + leftRoom.Value.Size.X / 2,
                    leftRoom.Value.Position.Y + leftRoom.Value.Size.Y / 2
                );
                var rightCenter = new Vector2I(
                    rightRoom.Value.Position.X + rightRoom.Value.Size.X / 2,
                    rightRoom.Value.Position.Y + rightRoom.Value.Size.Y / 2
                );

                _corridors.Add((leftCenter, rightCenter));
            }
        }

        if (node.Left != null)
            CreateCorridors(node.Left);
        if (node.Right != null)
            CreateCorridors(node.Right);
    }

    private Rect2I? GetRoom(BspNode node)
    {
        if (node.HasRoom)
            return node.Room;

        Rect2I? leftRoom = node.Left != null ? GetRoom(node.Left) : null;
        Rect2I? rightRoom = node.Right != null ? GetRoom(node.Right) : null;

        if (leftRoom.HasValue && rightRoom.HasValue)
            return _rng.Randf() > 0.5f ? leftRoom : rightRoom;

        return leftRoom ?? rightRoom;
    }
}
