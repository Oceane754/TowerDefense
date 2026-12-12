using TowerDefense.Core.Loading;
using TowerDefense.Core.models;
using Xunit;

namespace TowerDefense.Tests.Loading;

public class MapLoaderTests
{
    [Fact]
    public void Load_ValidMap_ReturnsCorrectMap()
    {
        // Arrange
        string json = """
            {
              "startingGold": 100,
              "baseHealth": 10,
              "tiles": [
                "S#.",
                ".#.",
                ".#B"
              ],
              "path": [
                { "x": 0, "y": 0 },
                { "x": 1, "y": 0 },
                { "x": 1, "y": 2 },
                { "x": 2, "y": 2 }
              ]
            }
            """;

        // Act
        Map map = MapLoader.Load(json);

        // Assert
        Assert.Equal(3, map.Width);
        Assert.Equal(3, map.Height);
        Assert.Equal(new Position(0, 0), map.Spawn);
        Assert.Equal(new Position(2, 2), map.Base);
        Assert.Equal(100, map.StartingGold);
        Assert.Equal(TileType.Path, map.GetTile(1, 1));
    }

    [Fact]
    public void Load_RowTooShort_ThrowsInvalidDataException()
    {
        // Arrange
        string json = """
            {
              "startingGold": 100,
              "baseHealth": 10,
              "tiles": [
                "S#.",
                ".#do",
                ".#B"
              ],
              "path": [
                { "x": 0, "y": 0 },
                { "x": 2, "y": 2 }
              ]
            }
            """;

        // Act + Assert
        Assert.Throws<InvalidDataException>(() => MapLoader.Load(json));
    }
}