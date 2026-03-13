using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Landscape : HeightmapRenderer
{
    public static Landscape Instance { get; private set; }
    public NoiseProfile npTerrain, npBiome;
    public float GlobalScale = 1f;
    public bool Regenerate = false;
    public static Vector2Int RandomLowestPoint { get; private set; } = Vector2Int.left;  // unset value is out of bounds to prevent creating a fountain at 0,0

    public static Landscape Create(int width, int height, string name)
    {
        Landscape l = new GameObject(name).AddComponent<Landscape>();
        l.Init(width, height);
        return l;
    }

    public void Import(string textureName)
    {
        Heightmap.Import(textureName);
        RandomLowestPoint = GetRandomLowestPoint();
    }

    protected override void Init(int width, int height)
    {
        base.Init(width, height);

        Instance = this;

        npTerrain = new NoiseProfile(0.003f, 4, 0.6f, 4, 1f, false);
        npBiome = new NoiseProfile(0.0015f, 4, 0.6f, 4, 2f, true);
    }

    private List<Vector2Int> GetLowestPoints()
    {
        List<Vector2Int> lowestPoints = new List<Vector2Int>();
        float lowestHeight = Heightmap.Get(0, 0);
        float value;

        for (int x = 0; x < Heightmap.width; ++x)
        {
            for (int y = 0; y < Heightmap.height; ++y)
            {
                value = Heightmap.Get(x, y);

                if (value < lowestHeight)
                {
                    lowestHeight = Heightmap.Get(x, y);
                    lowestPoints.Clear();
                    lowestPoints.Add(new Vector2Int(x, y));
                }
                else if (value == lowestHeight)
                {
                    lowestPoints.Add(new Vector2Int(x, y));
                }
            }
        }

        return lowestPoints;
    }

    private Vector2Int GetRandomLowestPoint()
    {
        var lowestPoints = Instance.GetLowestPoints();
        return lowestPoints.ElementAt(Random.Range(0, lowestPoints.Count()));
    }
}