using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkGenerator : MonoBehaviour
{
    //Components
    private GridController GC;
    private DelayGen DG;

    [SerializeField]
    private GameObject chunkPrefab;
    [SerializeField, Header("One Axis (Its to the power of 3)")]
    private uint chunkAmount;

    [SerializeField]
    private GameObject[] chunk;
    private float[] chunkPosX;
    private float[] chunkPosY;
    private float[] chunkPosZ;

    [SerializeField, Header("Deactivate Y-Levels")]
    private bool noYLevels;

    [SerializeField, Header("If enabled, generates chunks back to back, instead of at once.")]
    private bool delayGen;

    private float maxXpos;
    private float maxYpos;
    private float maxZpos;
    private float minXpos;
    private float minYpos;
    private float minZpos;

    private float inner_maxXpos;
    private float inner_maxYpos;
    private float inner_maxZpos;
    private float inner_minXpos;
    private float inner_minYpos;
    private float inner_minZpos;

    int xSize;
    int ySize;
    int zSize;
    private void Awake()
    {
        GC = GameObject.FindGameObjectWithTag("GridController").GetComponent<GridController>();
        DG = GC.GetComponent<DelayGen>();
    }
    private void Start()
    {
        if (noYLevels)
        {
            chunk = new GameObject[(int)Mathf.Pow(chunkAmount, 2)];
        }
        else
        {
            chunk = new GameObject[(int)Mathf.Pow(chunkAmount, 3)];
        }
        chunkPosX = new float[chunk.Length];
        chunkPosY = new float[chunk.Length];
        chunkPosZ = new float[chunk.Length];

        xSize = GC.xSize;
        ySize = GC.ySize;
        zSize = GC.zSize;

        CreateStartingArea();

        maxXpos = xSize * 0.5f * chunkAmount - xSize;
        maxYpos = ySize * 0.5f * chunkAmount - ySize;
        maxZpos = zSize * 0.5f * chunkAmount - zSize;
        minXpos = -maxXpos;
        minYpos = -maxYpos;
        minZpos = -maxZpos;

        inner_maxXpos = xSize * 0.5f;
        inner_maxYpos = ySize * 0.5f;
        inner_maxZpos = zSize * 0.5f;
        inner_minXpos = -inner_maxXpos;
        inner_minYpos = -inner_maxYpos;
        inner_minZpos = -inner_maxZpos;

        //InvokeRepeating("UpdateChunks", 0, 1);
    }
    private void Update()
    {
        UpdateChunks();
    }
    private void UpdateChunks()
    {
        Vector3 newChunkPos;
        GameObject newChunk;
        if (this.transform.position.x > inner_maxXpos)//X+
        {
            maxXpos += xSize;
            minXpos += xSize;
            inner_maxXpos += xSize;
            inner_minXpos += xSize;

            for (int i = 0; i < chunk.Length; i++)
            {
                if(chunkPosX[i] < minXpos)
                {
                    newChunkPos = new Vector3(chunkPosX[i] + xSize * chunkAmount, chunkPosY[i], chunkPosZ[i]);
                    newChunk = Instantiate(chunkPrefab, newChunkPos, Quaternion.identity);
                    newChunk.name = chunk[i].name;
                    if (delayGen)
                    {
                        DG.ToGen(newChunkPos, newChunk);
                    }
                    else
                    {
                        GC.CreateGrid(newChunkPos.x, newChunkPos.y, newChunkPos.z, newChunk, false);
                    }
                    Destroy(chunk[i]);
                    chunk[i] = newChunk;
                    chunkPosX[i] = chunk[i].transform.position.x;
                    chunkPosY[i] = chunk[i].transform.position.y;
                    chunkPosZ[i] = chunk[i].transform.position.z;
                }
            }
        }
        if (this.transform.position.x < inner_minXpos)//X-
        {
            maxXpos -= xSize;
            minXpos -= xSize;
            inner_maxXpos -= xSize;
            inner_minXpos -= xSize;

            for (int i = 0; i < chunk.Length; i++)
            {
                if (chunkPosX[i] > maxXpos)
                {
                    newChunkPos = new Vector3(chunkPosX[i] - xSize * chunkAmount, chunkPosY[i], chunkPosZ[i]);
                    newChunk = Instantiate(chunkPrefab, newChunkPos, Quaternion.identity);
                    newChunk.name = chunk[i].name;
                    if (delayGen)
                    {
                        DG.ToGen(newChunkPos, newChunk);
                    }
                    else
                    {
                        GC.CreateGrid(newChunkPos.x, newChunkPos.y, newChunkPos.z, newChunk, false);
                    }
                    Destroy(chunk[i]);
                    chunk[i] = newChunk;
                    chunkPosX[i] = chunk[i].transform.position.x;
                    chunkPosY[i] = chunk[i].transform.position.y;
                    chunkPosZ[i] = chunk[i].transform.position.z;
                }
            }
        }
        if (this.transform.position.y > inner_maxYpos)//Y+
        {
            maxYpos += ySize;
            minYpos += ySize;
            inner_maxYpos += ySize;
            inner_minYpos += ySize;

            for (int i = 0; i < chunk.Length; i++)
            {
                if (chunkPosY[i] < minYpos)
                {
                    newChunkPos = new Vector3(chunkPosX[i], chunkPosY[i] + ySize * chunkAmount, chunkPosZ[i]);
                    newChunk = Instantiate(chunkPrefab, newChunkPos, Quaternion.identity);
                    newChunk.name = chunk[i].name;
                    if (delayGen)
                    {
                        DG.ToGen(newChunkPos, newChunk);
                    }
                    else
                    {
                        GC.CreateGrid(newChunkPos.x, newChunkPos.y, newChunkPos.z, newChunk, false);
                    }
                    Destroy(chunk[i]);
                    chunk[i] = newChunk;
                    chunkPosX[i] = chunk[i].transform.position.x;
                    chunkPosY[i] = chunk[i].transform.position.y;
                    chunkPosZ[i] = chunk[i].transform.position.z;
                }
            }
        }
        if (this.transform.position.y < inner_minYpos)//Y-
        {
            maxYpos -= ySize;
            minYpos -= ySize;
            inner_maxYpos -= ySize;
            inner_minYpos -= ySize;

            for (int i = 0; i < chunk.Length; i++)
            {
                if (chunkPosY[i] > maxYpos)
                {
                    newChunkPos = new Vector3(chunkPosX[i], chunkPosY[i] - ySize * chunkAmount, chunkPosZ[i]);
                    newChunk = Instantiate(chunkPrefab, newChunkPos, Quaternion.identity);
                    newChunk.name = chunk[i].name;
                    if (delayGen)
                    {
                        DG.ToGen(newChunkPos, newChunk);
                    }
                    else
                    {
                        GC.CreateGrid(newChunkPos.x, newChunkPos.y, newChunkPos.z, newChunk, false);
                    }
                    Destroy(chunk[i]);
                    chunk[i] = newChunk;
                    chunkPosX[i] = chunk[i].transform.position.x;
                    chunkPosY[i] = chunk[i].transform.position.y;
                    chunkPosZ[i] = chunk[i].transform.position.z;
                }
            }
        }
        if (this.transform.position.z > inner_maxZpos)//Z+
        {
            maxZpos += zSize;
            minZpos += zSize;
            inner_maxZpos += zSize;
            inner_minZpos += zSize;

            for (int i = 0; i < chunk.Length; i++)
            {
                if (chunkPosZ[i] < minZpos)
                {
                    newChunkPos = new Vector3(chunkPosX[i], chunkPosY[i], chunkPosZ[i] + zSize * chunkAmount);
                    newChunk = Instantiate(chunkPrefab, newChunkPos, Quaternion.identity);
                    newChunk.name = chunk[i].name;
                    if (delayGen)
                    {
                        DG.ToGen(newChunkPos, newChunk);
                    }
                    else
                    {
                        GC.CreateGrid(newChunkPos.x, newChunkPos.y, newChunkPos.z, newChunk, false);
                    }
                    Destroy(chunk[i]);
                    chunk[i] = newChunk;
                    chunkPosX[i] = chunk[i].transform.position.x;
                    chunkPosY[i] = chunk[i].transform.position.y;
                    chunkPosZ[i] = chunk[i].transform.position.z;
                }
            }
        }
        if (this.transform.position.z < inner_minZpos)//Z-
        {
            maxZpos -= zSize;
            minZpos -= zSize;
            inner_maxZpos -= zSize;
            inner_minZpos -= zSize;

            for (int i = 0; i < chunk.Length; i++)
            {
                if (chunkPosZ[i] > maxZpos)
                {
                    newChunkPos = new Vector3(chunkPosX[i], chunkPosY[i], chunkPosZ[i] - zSize * chunkAmount);
                    newChunk = Instantiate(chunkPrefab, newChunkPos, Quaternion.identity);
                    newChunk.name = chunk[i].name;
                    if (delayGen)
                    {
                        DG.ToGen(newChunkPos, newChunk);
                    }
                    else
                    {
                        GC.CreateGrid(newChunkPos.x, newChunkPos.y, newChunkPos.z, newChunk, false);
                    }
                    Destroy(chunk[i]);
                    chunk[i] = newChunk;
                    chunkPosX[i] = chunk[i].transform.position.x;
                    chunkPosY[i] = chunk[i].transform.position.y;
                    chunkPosZ[i] = chunk[i].transform.position.z;
                }
            }
        }
    }
    private void CreateStartingArea()
    {
        float offSet = chunkAmount * 0.5f;
        Vector3 chunkPos;
        GameObject instChunk = null;
        int counter = 0;
        for (int x = 0; x < chunkAmount; x++)
        {
            for (int z = 0; z < chunkAmount; z++)
            {
                if (noYLevels)
                {
                    counter++;
                    chunkPos = new Vector3((x - offSet) * xSize, 0, (z - offSet) * zSize);
                    instChunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);
                    instChunk.name = "Cunk " + counter;
                    GC.CreateGrid(chunkPos.x, chunkPos.y, chunkPos.z, instChunk, true);
                    chunkPosX[counter - 1] = instChunk.transform.position.x;
                    chunkPosY[counter - 1] = instChunk.transform.position.y;
                    chunkPosZ[counter - 1] = instChunk.transform.position.z;
                    chunk[counter - 1] = instChunk;
                }
                else
                {
                    for (int y = 0; y < chunkAmount; y++)
                    {
                        counter++;
                        chunkPos = new Vector3((x - offSet) * xSize, (y - offSet) * ySize, (z - offSet) * zSize);
                        instChunk = Instantiate(chunkPrefab, chunkPos, Quaternion.identity);
                        instChunk.name = "Cunk " + counter;
                        GC.CreateGrid(chunkPos.x, chunkPos.y, chunkPos.z, instChunk, true);
                        chunkPosX[counter - 1] = instChunk.transform.position.x;
                        chunkPosY[counter - 1] = instChunk.transform.position.y;
                        chunkPosZ[counter - 1] = instChunk.transform.position.z;
                        chunk[counter - 1] = instChunk;
                    }
                }
            }
        }
    }
}
