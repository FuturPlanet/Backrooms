using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct ChunkData
{
    public Vector3 pos;
    public GameObject chunk;
}

public class DelayGen : MonoBehaviour
{
    //Components
    private GridController GC;

    [SerializeField, Header("That amount of frames that pass between generations.")]
    private uint delay;
    [SerializeField, Header("How many chunks per frame.")]
    private uint amount;
    private uint frames;

    private Stack<ChunkData> toBeLoadedChunks = new Stack<ChunkData>();

    private void Awake()
    {
        GC = GameObject.FindGameObjectWithTag("GridController").GetComponent<GridController>();
    }
    private void Update()
    {
        if(frames > delay)
        {
            frames = 0;
            for (int i = 0; i < amount; i++)
            {
                if (toBeLoadedChunks.Count != 0)
                {
                    ChunkData cD = toBeLoadedChunks.Pop();
                    GameObject chunk = cD.chunk;
                    if (chunk)
                    {
                        float x = cD.pos.x;
                        float y = cD.pos.y;
                        float z = cD.pos.z;
                        GC.CreateGrid(x, y, z, chunk, false);
                    }
                }
            }
        }
        frames++;
    }
    public void ToGen(Vector3 pos, GameObject chunk)
    {
        ChunkData cD;
        cD.pos = pos;
        cD.chunk = chunk;
        toBeLoadedChunks.Push(cD);
    }
}
