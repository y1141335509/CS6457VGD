using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameStarterDemo : MonoBehaviour
{
    public int var = 1;


    public void StartGameDemo()
    {
        //SceneManager.LoadScene("demo");
        SceneManager.LoadScene("demo");
        Time.timeScale = 1f; // Set timescale back to 1 before loading new scene
        Debug.Log("Restarted!!" + SceneManager.GetActiveScene().name);
    }

}
