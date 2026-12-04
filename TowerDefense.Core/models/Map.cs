namespace TowerDefense.Core.models;

public class Map
{
    private readonly TileType[,] _tiles;

    public Map(TileType[,] tiles, IReadOnlyList<Position> path, int startingGold, int baseHealth)
    {
        _tiles = tiles;
        Path = path;
        StartingGold = startingGold;
        BaseHealth = baseHealth;
        Width = tiles.GetLength(0);
        Height = tiles.GetLength(1);
    }

    public int Width { get; }
    public int Height { get; }
    public IReadOnlyList<Position> Path { get; }
    public int StartingGold { get; }
    public int BaseHealth { get; }

    public Position Spawn => Path[0];
    public Position Base => Path[^1];

    public bool IsInside(int x, int y) =>
        x >= 0 && x < Width && y >= 0 && y < Height;

    public TileType GetTile(int x, int y) => _tiles[x, y];

    public bool IsBuildable(int x, int y) =>
        IsInside(x, y) && _tiles[x, y] == TileType.Buildable;
}