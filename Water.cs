using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Water : HeightmapRenderer
{
    public static Water Instance { get; private set; }
    public bool StartSimulation = false;
    public float GlobalWaterLevel, DecayRate;
    private ComputeShader shader;
    private ComputeBuffer shaderBufferArr, shaderBufferNewArr, shaderBufferLand, shaderBufferLerpColours;
    private RenderTexture renderTex;
    private int threads;
    private bool shaderInitialized = false;

    public static Water Create(int width, int height, string name)
    {
        Water w = new GameObject(name).AddComponent<Water>();
        w.Init(width, height);
        return w;
    }

    private void FixedUpdate()
    {
        ShaderUpdateFlow();
    }

    protected override void Init(int width, int height)
    {
        base.Init(width, height);

        Instance = this;
        GlobalWaterLevel = 0.5f;
        DecayRate = 0.001f;

        shader = Resources.Load<ComputeShader>("shaders/watersimulation");
        threads = Heightmap.width * Heightmap.height / 256;

        shaderBufferLand = new ComputeBuffer(width * height, sizeof(float));
        shaderBufferArr = new ComputeBuffer(width * height, sizeof(float));
        shaderBufferNewArr = new ComputeBuffer(width * height, sizeof(float));
        shaderBufferLerpColours = new ComputeBuffer(fastLerpNumColours, 4 * sizeof(float));

        renderTex = new RenderTexture(width, height, 24);
        renderTex.enableRandomWrite = true;
        renderTex.Create();
        shader.SetTexture(0, "renderTex", renderTex);
    }

    private void OnDestroy()
    {
        shaderBufferLand.Dispose();
        shaderBufferArr.Dispose();
        shaderBufferNewArr.Dispose();
        shaderBufferLerpColours.Dispose();
    }

    private void ShaderInit()
    {
        shader.SetInt("width", Heightmap.width);
        shader.SetInt("height", Heightmap.height); 

        shaderBufferLerpColours.SetData(fastLerpLookup);
        shader.SetBuffer(0, "lerpColours", shaderBufferLerpColours);
        shader.SetInt("numLerpColours", fastLerpNumColours);
        shader.SetVector("zeroColour", zeroColour);
        shader.SetVector("oneColour", oneColour);

        shaderBufferLand.SetData(Landscape.Instance.Heightmap.Get());
        shader.SetBuffer(0, "land", shaderBufferLand);

        shaderBufferArr.SetData(Heightmap.arr);
        shader.SetBuffer(0, "arr", shaderBufferArr);
        shader.SetBuffer(0, "newArr", shaderBufferNewArr);
        shader.SetBuffer(1, "arr", shaderBufferArr);
        shader.SetBuffer(1, "newArr", shaderBufferNewArr);

        shaderInitialized = true;
    }

    private void ShaderUpdateFlow()
    {
        if (SimManager.Instance == null || !shaderInitialized)
            return;
        
        shader.SetInt("randSeed", Time.frameCount * 747796405);  // from PCG hash function
        shader.SetFloat("globalWaterLevel", GlobalWaterLevel);
        shader.SetFloat("decayRate", DecayRate);
        shader.Dispatch(0, threads, 1, 1);
        shader.Dispatch(1, threads, 1, 1);
    }

    private void Update()
    {
        if (StartSimulation)
        {
            Heightmap.Set(Landscape.RandomLowestPoint.x, Landscape.RandomLowestPoint.y, GlobalWaterLevel);
            ShaderInit();
            StartSimulation = false;
        }

        RenderTexture.active = renderTex;
        tex.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
        tex.Apply();
    }
}