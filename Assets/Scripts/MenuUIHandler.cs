#if UNITY_EDITOR
using TMPro;
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{

    public TextMeshProUGUI menuBestScoreText;
    public TMP_InputField inputPlayerName;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(DataManager.Instance != null ) {

            menuBestScoreText.text = "Best Score    " + DataManager.Instance.bestPlayerName + ": " + DataManager.Instance.bestScore;
            inputPlayerName.text = DataManager.Instance.actualLastPlayerName;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    public void NewNameSelected(string inputPlayerName) {

        DataManager.Instance.actualLastPlayerName = inputPlayerName;
    }

    public void StartGame() {

        SceneManager.LoadScene(1);
    }

    public void ExitGame() {

        DataManager.Instance.ToJsonBestScore();

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

}
