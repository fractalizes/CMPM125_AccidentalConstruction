using System;
using System.Runtime.CompilerServices;
using TMPro.EditorUtilities;
using UnityEngine;

public class MovementManager
{
    public GameObject player;

    public Player_Movement PlayerController; //grr Elijah i have to change the name now >:C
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

    public Vector2 getPosition()
    {
        if(!player)
        {
            throw new NullReferenceException("player gameObject not assigned (assigned from PlayerController). Please attach PlayerController script to a GameObject.");
        }
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }
}

