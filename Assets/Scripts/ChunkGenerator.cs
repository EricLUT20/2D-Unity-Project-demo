using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ChunkGenerator : MonoBehaviour
{
    public TileBase groundTile;
    public TileBase[] propTiles;
    public float propSpawnChance = 0.1f;
    public Camera mainCamera;

    public Tilemap groundTilemap;
    public Tilemap propTilemap;

    private int chunkSize = 16;
    private int renderDistance = 2;
    private int worldSeed;
    private Vector2Int lastChunk;
    private HashSet<Vector2Int> loadedChunks = new HashSet<Vector2Int>();

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("No main camera found!");
            return;
        }
        worldSeed = Random.Range(0, 999999);
        lastChunk = GetChunk(mainCamera.transform.position);
        UpdateChunks();
    }

    void Update()
    {
        if (mainCamera == null) return;
        Vector2Int currentChunk = GetChunk(mainCamera.transform.position);
        if (currentChunk != lastChunk)
        {
            lastChunk = currentChunk;
            UpdateChunks();
        }
    }

    Vector2Int GetChunk(Vector3 pos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(pos.x / chunkSize),
            Mathf.FloorToInt(pos.y / chunkSize)
        );
    }

    void UpdateChunks()
    {
        // Load new chunks
        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int y = -renderDistance; y <= renderDistance; y++)
            {
                Vector2Int chunk = lastChunk + new Vector2Int(x, y);
                if (!loadedChunks.Contains(chunk))
                {
                    GenerateChunk(chunk);
                    loadedChunks.Add(chunk);
                }
            }
        }

        // Unload distant chunks
        List<Vector2Int> chunksToUnload = new List<Vector2Int>();
        foreach (Vector2Int chunk in loadedChunks)
        {
            int distance = Mathf.Max(Mathf.Abs(chunk.x - lastChunk.x), Mathf.Abs(chunk.y - lastChunk.y));
            if (distance > renderDistance)
            {
                chunksToUnload.Add(chunk);
            }
        }

        foreach (Vector2Int chunk in chunksToUnload)
        {
            UnloadChunk(chunk);
            loadedChunks.Remove(chunk);
        }
    }

    void GenerateChunk(Vector2Int chunk)
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                int wx = chunk.x * chunkSize + x;
                int wy = chunk.y * chunkSize + y;
                Vector3Int posGround = new Vector3Int(wx, wy, 0);
                Vector3Int posProp = new Vector3Int(wx, wy, 1);

                groundTilemap.SetTile(posGround, groundTile);

                Random.InitState(worldSeed + wx * 1000 + wy);
                if (propTiles.Length > 0 && Random.value < propSpawnChance)
                    propTilemap.SetTile(posProp, propTiles[Random.Range(0, propTiles.Length)]);
            }
        }
        Random.InitState((int)System.DateTime.Now.Ticks);
    }

    void UnloadChunk(Vector2Int chunk)
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                int wx = chunk.x * chunkSize + x;
                int wy = chunk.y * chunkSize + y;
                Vector3Int posGround = new Vector3Int(wx, wy, 0);
                Vector3Int posProp = new Vector3Int(wx, wy, 1);

                groundTilemap.SetTile(posGround, null);
                propTilemap.SetTile(posProp, null);
            }
        }
    }
}