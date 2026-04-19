using UnityEngine;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance { get; private set; }

    public GameProgressData _data;

    const string TUTORIAL_KEY = "TUTORIAL_COMPLETE";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        Load();
    }

    public void CompleteTutorial()
    {
        _data.tutorialComplete = true;
        Save();
    }

    public bool IsTutorialComplete()
    {
        return _data.tutorialComplete;
    }

    void Save()
    {
        PlayerPrefs.SetInt(TUTORIAL_KEY, _data.tutorialComplete ? 1 : 0);
        PlayerPrefs.Save();
    }

    void Load()
    {
        _data.tutorialComplete = PlayerPrefs.GetInt(TUTORIAL_KEY, 0) == 1;
    }
}