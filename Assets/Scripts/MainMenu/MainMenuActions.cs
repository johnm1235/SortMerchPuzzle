using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuActions : MonoBehaviour
{
    public void PlayGame() => SceneManager.LoadSceneAsync("Game");
}
