using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameLoop : MonoBehaviour
{
    public GameObject ObjectToSpawn;
    public bool SpawnObject = false;

    //INITIALIZATION START

    // Awake is first called on the lifecycle but will not repeat if object is reenabled. Called ONCE
    void Awake()
    {
        // Used for initializing values before the application starts.
        Debug.Log("Awake method is running");

    }

    //Enable is called when an object becomes enabled and active and before any Start.  CALLED EVERY TIME GAME OBJECT IS ENABLED
    void OnEnable()
    {
        Debug.Log("OnEnable method is running");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created. Called ONCE
    void Start()
    {
        Debug.Log("Start method is running");
    }

    //INITIALIZATION END

    //UPDATE START

    //Called once per frame and is the main function for frame updates.
    //if you put all the game logic here, it will loop as long as the object is enabled and active. CALLED EVERY FRAME
    void Update()
    {
        Debug.Log("Update method is running");
    }      

    //UPDATE END

    //CLEAN UP START

    //This will be called on the frame that the object is disabled. CALLED EVERY TIME GAME OBJECT IS DISABLED
    void OnDisable()
    {
        Debug.Log("OnDisable method is running");
    }

    //Last function to be called once the object is destroyed from the game world. CALLED ONCE
    void OnDestroy()
    {
        Debug.Log("OnDestroy method is running");
    }

    //CLEAN UP END
}
