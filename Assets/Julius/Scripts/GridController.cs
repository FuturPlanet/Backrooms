using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct SaveTileData
{
    int xpos;
    int ypos;
    int zpos;
}
public class GridController : MonoBehaviour
{
    public Dictionary<decimal, GameObject> TileMap = new Dictionary<decimal, GameObject>();
    public Dictionary<decimal, SaveTileData> SaveTileMap = new Dictionary<decimal, SaveTileData>();

    public GameObject[] tile;
    public GameObject[] wall;

    public int seed;

    [Header("Offset")]
    public int xOffSet;
    public int yOffSet;
    public int zOffSet;
    [Header("Size")]//CANT BE AN EVEN NUMBER!
    public int xSize;
    public int ySize;
    public int zSize;

    public void CreateGrid(float xExtraOffset, float yExtraOffset, float zExtraOffset, GameObject chunk, bool froceFlat)
    {
        int innerxOffSet = xSize / 2;
        int innerzOffSet = zSize / 2;
        int genRand = 0;
        GameObject instTile = null;
        //North(Z)//East(X)

        Vector3 tilePos;
        for (int x = 0; x < xSize; x += 10)
        {
            for (int z = 0; z < zSize; z += 10)
            {
                genRand = Random.Range(0, seed);
                tilePos = new Vector3(x + xOffSet - innerxOffSet + xExtraOffset, yOffSet + yExtraOffset, z + zOffSet - innerzOffSet + zExtraOffset);
                //Floor
                if (genRand >= 999)
                {
                    instTile = Instantiate(tile[1], tilePos, Quaternion.identity);
                    instTile.name = x + "/" + yOffSet + "/" + z;
                    instTile.transform.parent = chunk.transform;
                }
                else
                {
                    instTile = Instantiate(tile[0], tilePos, Quaternion.identity);
                    instTile.name = x + "/" + yOffSet + "/" + z;
                    instTile.transform.parent = chunk.transform;
                }

                if (!froceFlat)
                {
                    genRand = Random.Range(0, seed);
                    //Northwall
                    if (genRand >= 400)
                    {
                        GameObject instNorthWall = Instantiate(wallSelector(), new Vector3(tilePos.x - 0.5f, tilePos.y + 2, tilePos.z + 4.5f), Quaternion.Euler(0, random180Rotation() + 90, 0));
                        instNorthWall.name = "Northwall";
                        instNorthWall.transform.parent = instTile.transform;
                    }
                    //Eastwall
                    if (genRand >= 350)
                    {
                        GameObject instEastWall = Instantiate(wallSelector(), new Vector3(tilePos.x + 4.5f, tilePos.y + 2, tilePos.z - 0.5f), Quaternion.Euler(0, random180Rotation(), 0));
                        instEastWall.name = "Eastwall";
                        instEastWall.transform.parent = instTile.transform;
                    }
                }
            }
        }
    }
    private GameObject wallSelector()
    {
        int selection = Random.Range(0, seed);
        if (selection >= 998)
        {
            return wall[2];
        }
        if (selection >= 800)
        {
            return wall[1];
        }
        if(selection >= 550)
        {
            return wall[0];
        }
        else//Failsave
        {
            return wall[0];
        }
    }
    private int random180Rotation()
    {
        int r = Random.Range(0, 2);
        if(r == 1)
        {
            return 180;
        }
        else
        {
            return 0;
        }
    }
}
