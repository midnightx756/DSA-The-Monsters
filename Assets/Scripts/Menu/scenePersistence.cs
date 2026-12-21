using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class scenePersistence : MonoBehaviour
{
     // Start is called once before the first execution of Update after the MonoBehaviour is created
     void Awake()
    {
        int s = FindObjectsByType<scenePersistence>(FindObjectsSortMode.None).Length;
        if(s > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
     void OnEnable()
     {
          SceneManager.sceneLoaded += OnSceneLoaded;
     }

     void OnDisable()
     {
          SceneManager.sceneLoaded -= OnSceneLoaded;
     }

     void OnSceneLoaded(Scene scene, LoadSceneMode mode ){
        List<string> ss = new()
        {
             "Credits",
             "MainMenu",
             "EndGameMenu",
             "GameOverMenu"
        };
        if (ss.Contains(scene.name))
        {
            Destroy(gameObject);
        }
    }
}
