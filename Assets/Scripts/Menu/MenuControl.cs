using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuControl : MonoBehaviour
{
    Canvas PauseC;

    Canvas[] Carr;
    GameObject mainMenu, Pause, resume;
    GameObject BG;

    GameObject pauseText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
         int cc = FindObjectsByType<MenuControl>(FindObjectsSortMode.None).Length;
         if(cc > 1)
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

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(Pluh());
    }

     // Update is called once per frame
     void Update()
    {
        
    }

    public void restartGame()
    {
        Debug.Log("Starting Game");
        Time.timeScale = 1f;
        ScoreKeeper sk = FindAnyObjectByType<ScoreKeeper>();
        sk.Reset();
        SceneManager.LoadScene("tuduk");
    }

    public void ToMenu()
    {
        Debug.Log("Menu");
        SceneManager.LoadScene("MainMenu");
    }

    public void ToCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    public void  PauseGame()
    {
        Debug.Log("Pause call");

        if(BG == null || resume == null || mainMenu == null || pauseText == null || Pause == null)
        {
            Debug.Log("Some component is null" + BG + resume + mainMenu + pauseText + Pause);
            return;
        }

        Debug.Log("Game Paused");
        BG.SetActive(true);
        resume.SetActive(true);
        mainMenu.SetActive(true);
        pauseText.SetActive(true);
        Pause.SetActive(false);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Debug.Log("Resume called");

        if(PauseC == null) return;

        Debug.Log("Game Resumed");
        BG.SetActive(false);
        resume.SetActive(false);
        mainMenu.SetActive(false);
        pauseText.SetActive(false);
         Pause.SetActive(true);

        Time.timeScale = 1f;
    }

    IEnumerator Pluh()
    {
        yield return new WaitForSecondsRealtime(1f);
           Carr = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach(var x in Carr)
        {
            if(x.name.Contains("Pause"))
                PauseC = x;
        }

        if(PauseC != null)
        {
            Debug.Log(PauseC.name + " found");

            Pause = PauseC.transform.GetChild(0).gameObject;
            BG = PauseC.transform.GetChild(1).gameObject;
            resume = PauseC.transform.GetChild(2).gameObject;
            mainMenu = PauseC.transform.GetChild(3).gameObject;
            pauseText = PauseC.transform.GetChild(4).gameObject;

            resume.GetComponent<Button>().onClick.RemoveAllListeners();
            Pause.GetComponent<Button>().onClick.RemoveAllListeners();
            mainMenu.GetComponent<Button>().onClick.RemoveAllListeners();

            resume.GetComponent<Button>().onClick.AddListener(ResumeGame);
            Pause.GetComponent<Button>().onClick.AddListener(PauseGame);
            mainMenu.GetComponent<Button>().onClick.AddListener(ToMenu);

            Pause.SetActive(true);
            BG.SetActive(false);
            resume.SetActive(false);
            mainMenu.SetActive(false);
            pauseText.SetActive(false);
        }
    }
}
