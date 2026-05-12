using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButtonHandler : MonoBehaviour
{


    public void LoadGameScene()
    {
        Debug.Log("Кнопка нажата! Метод сработал.");
        SceneManager.LoadScene("GameScene");
    }
}