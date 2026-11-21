public class GameStateManager
{
    public enum GameState
    {
        MainMenu,
        Play,
        Pause,
        RoundOver,
        Intermission,
        GameOver,
    }

    public GameState state;

    public float intermissionTime; //set in LevelManager
    private static GameStateManager theInstance;
    public static GameStateManager Instance { get
        {
            if (theInstance == null)
                theInstance = new GameStateManager();
            return theInstance;
        }
    }

    public bool IsState(GameState state)
        => state == Instance.state;

    private GameStateManager()
    {

    }
}
