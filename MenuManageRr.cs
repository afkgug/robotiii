using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManageRr : MonoBehaviour
{

    public int MenuScene;
    public int GameScene;
    public int looseScene;
    public int getcheat;

    public void ToMenu()
    {

        SceneManager.LoadScene(MenuScene);

    }

    public void ToGame()
    {

        SceneManager.LoadScene(GameScene);

    }

    public void ToLoose()
    {

        SceneManager.LoadScene(looseScene);

    }

    public void GetCheat()
    {

        SceneManager.LoadScene(getcheat);

    }

    public void ExitGame()

    {

        Application.Quit();

    }
}