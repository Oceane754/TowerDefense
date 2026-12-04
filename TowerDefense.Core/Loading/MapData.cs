namespace TowerDefense.Core.Loading;

public class MapData
{
    public int StartingGold { get; set; }
    public int BaseHealth { get; set; }
    public List<string> Tiles { get; set; } = new();
    public List<PointData> Path { get; set; } = new();
}

public class PointData
{
    public int X { get; set; }
    public int Y { get; set; }
}