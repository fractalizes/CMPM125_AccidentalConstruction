using System;
using System.Runtime.CompilerServices;
using TMPro.EditorUtilities;
using UnityEngine;

public class MovementManager
{
    public GameObject player;

    public PlayerController PlayerController;
    public CameraController CameraController;
    private static MovementManager theInstance;

    public static MovementManager Instance { get
        {
            if (theInstance == null)
                theInstance = new MovementManager();
            return theInstance;
        }
    }

    private MovementManager()
    {
        
    }
}

