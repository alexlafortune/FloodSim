using UnityEngine;

[System.Serializable]
public class Heightmap
{
    public readonly int width, height;
    public float[] arr;

    public Heightmap(int width, int height)
    {
        this.width = width;
        this.height = height;
        arr = new float[width * height];

        for (int i = 0; i < arr.Length; ++i)
            arr[i] = 0;
    }

    public float[] Get()
    {
        return arr;
    }

    public float Get(int i)
    {
        return arr[i];
    }

    public float Get(int x, int y)
    {
        return arr[y * width + x];
    }

    public void Import(string textureName)
    {
        Texture2D tex = Resources.Load<Texture2D>("textures/" + textureName);

        if (tex.width != width || tex.height != height)
        {
            Debug.LogError("Heightmap texture " + textureName + " is not the correct size");
            return;
        }

        float value;

        for (int x = 0; x < width; ++x)
        {
            for (int y = 0; y < height; ++y)
            {
                value = tex.GetPixel(x, y).grayscale;
                Set(x, y, value);
            }
        }
    }

    private bool IsOutOfBounds(int x, int y)
    {
        return x < 0 || x >= width || y < 0 || y >= height;
    }

    public void Set(int x, int y, float value)
    {
        if (IsOutOfBounds(x, y))
            return;

        arr[y * width + x] = Mathf.Max(0, value);
    }
}