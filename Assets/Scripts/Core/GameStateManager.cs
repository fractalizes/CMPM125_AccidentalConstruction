using UnityEngine;

public class GameStateManager
{
    public enum GameState
    {
        MainMenu,
        Play,
        Pause,
        RoundOver,
        GameOver,
    }

    public GameState state;
    private static GameStateManager theInstance;
    public static GameStateManager Instance { get
        {
            if (theInstance == null)
                theInstance = new GameStateManager();
            return theInstance;
        }
    }

    private GameStateManager()
    {

    }
}
