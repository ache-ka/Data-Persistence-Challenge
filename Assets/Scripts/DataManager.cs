using System.IO;
using UnityEditor;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string actualLastPlayerName;
    public string bestPlayerName;
    public int bestScore;

    private void Awake() {

        if (Instance != null) {
            
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        FromJsonBestScore();
    }

    [System.Serializable]
    class SaveData {

        public string actualLastPlayerName;
        public string bestPlayerName;
        public int bestScore;
    }

    public void ToJsonBestScore() {

        SaveData data = new SaveData();
        data.actualLastPlayerName = actualLastPlayerName;
        data.bestPlayerName = bestPlayerName;
        data.bestScore = bestScore;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void FromJsonBestScore() {

        string path = Application.persistentDataPath + "/savefile.json";
        if(File.Exists(path)) {

            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            actualLastPlayerName = data.actualLastPlayerName;
            bestPlayerName = data.bestPlayerName;
            bestScore = data.bestScore;
        }
    }
}
