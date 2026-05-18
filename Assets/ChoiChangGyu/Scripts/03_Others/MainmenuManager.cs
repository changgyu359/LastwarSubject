using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameData
{
    public static int difficultyMultiplyer;
}


public class MainmenuManager : MonoBehaviour
{
    

    public void StartEasy()
    {
        GameData.difficultyMultiplyer = 1;
        SceneManager.LoadScene("GameScene");
    }

    public void StartHard()
    {
        GameData.difficultyMultiplyer = 2;
        SceneManager.LoadScene("GameScene");
    }
}
