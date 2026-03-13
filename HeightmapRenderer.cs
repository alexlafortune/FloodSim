using System.Collections.Generic;
using UnityEngine;

public class HeightmapRenderer : MonoBehaviour
{
    public Heightmap Heightmap;
    protected Texture2D tex;
    private SpriteRenderer sr;
    private Color[] lerpColours;
    protected Color zeroColour, oneColour;
    protected Color[] fastLerpLookup;
    protected readonly static int fastLerpNumColours = 32;

    private Color FastLerp(float x)
    {
        if (x <= 0)
            return zeroColour;
        else if (x >= 1)
            return oneColour;

        return fastLerpLookup[(int)(x * fastLerpNumColours)];
    }

    protected virtual void Init(int width, int height)
    {
        Heightmap = new Heightmap(width, height);

        tex = new Texture2D(Heightmap.width, Heightmap.height);
        tex.filterMode = FilterMode.Point;
        tex.alphaIsTransparency = true;
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * 0.5f);

        SetColours(new Color[] { Color.black, Color.white });
    }

    private Color MultiColourLerp(float x)
    {
        if (x <= 0)
            return zeroColour;
        else if (x >= 1)
            return oneColour;

        int n = lerpColours.Length - 1;
        int index = (int)(x * n);
        float x0 = n * (x - (float)index / n);

        return Color.Lerp(lerpColours[index], lerpColours[index + 1], x0);
    }

    public void SetColours(Color[] colours, Color? zeroColour = null, Color? oneColour = null)
    {   // allow different colours to be used for exactly 0 and 1 if desired
        lerpColours = colours;
        this.zeroColour = zeroColour != null ? zeroColour.Value : colours[0];
        this.oneColour = oneColour != null ? oneColour.Value : colours[colours.Length - 1];

        UpdateFastLerpColours();
        UpdateTexture();
    }

    private void UpdateFastLerpColours()
    {
        fastLerpLookup = new Color[fastLerpNumColours];

        for (int i = 0; i < fastLerpNumColours; ++i)
            fastLerpLookup[i] = MultiColourLerp((float)i / fastLerpNumColours);
    }

    protected void UpdateTexture()
    {
        Color[] pixels = tex.GetPixels();

        for (int i = 0; i < pixels.Length; ++i)
            pixels[i] = FastLerp(Heightmap.arr[i]);

        tex.SetPixels(pixels);
        tex.Apply();
    }
}