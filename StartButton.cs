using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    [SerializeField] private string targetScene = "GameScene";

    public void OnStartClicked()
    {
        SceneManager.LoadScene(targetScene);
    }
}