using Godot;

public partial class MinimapController : Control
{
    private DungeonData _dungeonData;
    private Image _mapImage;
    private ImageTexture _mapTexture;
    private TextureRect _textureRect;

    private static readonly Color WallColor = new Color(0.15f, 0.15f, 0.2f);
    private static readonly Color FloorColor = new Color(0.4f, 0.4f, 0.5f);
    private static readonly Color StairsColor = new Color(0, 1, 1);
    private static readonly Color PlayerColor = new Color(0.2f, 0.7f, 1.0f);
    private static readonly Color DoorColor = new Color(0.6f, 0.4f, 0.2f);

    public override void _Ready()
    {
        _textureRect = GetNode<TextureRect>("TextureRect");
    }

    public void Initialize(DungeonData data)
    {
        _dungeonData = data;
        CreateMinimapImage();
    }

    private void CreateMinimapImage()
    {
        if (_dungeonData == null) return;

        _mapImage = Image.CreateEmpty(
            _dungeonData.Width, _dungeonData.Height,
            false, Image.Format.Rgba8
        );

        for (int x = 0; x < _dungeonData.Width; x++)
        {
            for (int y = 0; y < _dungeonData.Height; y++)
            {
                Color color = _dungeonData.Tiles[x, y] switch
                {
                    DungeonData.TileType.Wall => WallColor,
                    DungeonData.TileType.Floor => FloorColor,
                    DungeonData.TileType.Door => DoorColor,
                    DungeonData.TileType.LockedDoor => new Color(0.8f, 0.2f, 0.2f),
                    DungeonData.TileType.Stairs => StairsColor,
                    _ => WallColor,
                };

                _mapImage.SetPixel(x, y, color);
            }
        }

        _mapTexture = ImageTexture.CreateFromImage(_mapImage);
        _textureRect.Texture = _mapTexture;
    }

    public void UpdatePlayerPosition(Vector2 worldPos)
    {
        if (_dungeonData == null || _mapImage == null) return;

        CreateMinimapImage();

        int px = (int)(worldPos.X / DungeonGenerator.TileSize);
        int py = (int)(worldPos.Y / DungeonGenerator.TileSize);

        if (px >= 0 && px < _dungeonData.Width && py >= 0 && py < _dungeonData.Height)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = px + dx;
                    int ny = py + dy;
                    if (nx >= 0 && nx < _dungeonData.Width
                        && ny >= 0 && ny < _dungeonData.Height)
                    {
                        _mapImage.SetPixel(nx, ny, PlayerColor);
                    }
                }
            }

            _mapTexture.Update(_mapImage);
        }
    }
}
