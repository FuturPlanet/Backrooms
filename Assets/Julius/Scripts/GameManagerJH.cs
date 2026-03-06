using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerJH : MonoBehaviour
{
    //Components
    private GridController GC;

    //SceneManager
    private void Awake()
    {
        GC = GameObject.FindGameObjectWithTag("GridController").GetComponent<GridController>();
    }
    private void Start()
    {
        //GC.CreateGridES(0, 0, 0);
        //GC.CreateGridES(0, 10, 0);
        //GC.CreateGridES(0, -10, 0);
    }
}
