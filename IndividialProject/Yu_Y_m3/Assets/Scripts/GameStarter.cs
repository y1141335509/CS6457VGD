using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameStarter : MonoBehaviour
{
    public int var = 1;


    public void StartGame()
    {
        //Time.timeScale = 0f;
        //SceneManager.LoadScene("demo");

        SceneManager.LoadScene("GameMenuScene");
    }

}
