using UnityEngine;

public class SimManager : MonoBehaviour
{
    public static SimManager Instance;

    private void Start()
    {
        Instance = this;
        string landscapeTexture = "bc1822";

        Texture2D tex = Resources.Load<Texture2D>("textures/" + landscapeTexture);
        int size = tex.width;

        Landscape landscape = Landscape.Create(size, size, "Landscape");
        landscape.Import(landscapeTexture);
        landscape.SetColours(new Color[] { new Color(0, 0.1f, 0), new Color(0, 0.2f, 0), Color.lightGreen, Color.slateGray }, Color.sandyBrown, Color.white);

        Water water = Water.Create(size, size, "Water");
        water.SetColours(new Color[] { Color.softBlue, Color.navyBlue }, Color.clear);  // shallow water is lighter colour
        water.GetComponent<SpriteRenderer>().sortingOrder = 1;  // render water on top of landscape
    }
}