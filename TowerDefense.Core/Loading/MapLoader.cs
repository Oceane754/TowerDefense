using System.Text.Json;
using TowerDefense.Core.models;

namespace TowerDefense.Core.Loading;

public static class MapLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static Map Load(string json)
    {
        MapData? data = JsonSerializer.Deserialize<MapData>(json, Options);
        if (data is null)
            throw new InvalidDataException("Le fichier de carte est vide.");

        TileType[,] tiles = ParseTiles(data.Tiles);
        List<Position> path = ParsePath(data.Path, tiles);

        return new Map(tiles, path, data.StartingGold, data.BaseHealth);
    }

    private static TileType[,] ParseTiles(List<string> rows)
    {
        if (rows.Count == 0)
            throw new InvalidDataException("La carte ne contient aucune ligne.");

        int width = rows[0].Length;
        int height = rows.Count;
        var tiles = new TileType[width, height];

        for (int y = 0; y < height; y++)
        {
            if (rows[y].Length != width)
                throw new InvalidDataException(
                    $"La ligne {y} fait {rows[y].Length} cases au lieu de {width}.");

            for (int x = 0; x < width; x++)
                tiles[x, y] = ToTileType(rows[y][x], x, y);
        }

        return tiles;
    }

    private static TileType ToTileType(char c, int x, int y) => c switch
    {
        '.' => TileType.Buildable,
        '#' => TileType.Path,
        'S' => TileType.Spawn,
        'B' => TileType.Base,
        _ => throw new InvalidDataException($"Caractère '{c}' inconnu en ({x}, {y}).")
    };

    private static List<Position> ParsePath(List<PointData> points, TileType[,] tiles)
    {
        if (points.Count < 2)
            throw new InvalidDataException("Le chemin doit contenir au moins 2 points.");

        int width = tiles.GetLength(0);
        int height = tiles.GetLength(1);

        foreach (PointData p in points)
        {
            if (p.X < 0 || p.X >= width || p.Y < 0 || p.Y >= height)
                throw new InvalidDataException($"Le point ({p.X}, {p.Y}) est hors de la carte.");
        }

        PointData first = points[0];
        PointData last = points[^1];

        if (tiles[first.X, first.Y] != TileType.Spawn)
            throw new InvalidDataException("Le chemin doit commencer sur la case S.");
        if (tiles[last.X, last.Y] != TileType.Base)
            throw new InvalidDataException("Le chemin doit se terminer sur la case B.");

        var result = new List<Position>();
        foreach (PointData p in points)
        {
            result.Add(new Position(p.X, p.Y));
        }
        return result;
    }
}