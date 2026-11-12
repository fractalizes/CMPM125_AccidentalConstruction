using UnityEngine;

public class LevelManager
{
    public enum GameState
    {
        Active,
        Pause,
        End
    }

    public GameState state;
    private static LevelManager theInstance;
    public static LevelManager Instance { get
        {
            if (theInstance == null)
                theInstance = new LevelManager();
            return theInstance;
        }
    }

    private LevelManager()
    {

    }
}
