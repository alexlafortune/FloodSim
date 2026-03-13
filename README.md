# Flood simulator

Loads grayscale heightmaps and allows the user to simulate flooding the map.

## Usage

Attach SimManager to a monobehaviour. Change landscapeTexture in SimManager.Start() to the desired heightmap texture. Heightmaps are imported using each pixel's grayscale value. 

Heightmaps for importing must be RW-Enabled in Unity Editor. Water and Landscape objects will be created by the SimManager.

When ready, start the simulation by checking the "Start Simulation" checkbox in the Water object properties in the editor.