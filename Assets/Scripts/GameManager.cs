using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager01 : MonoBehaviour
{
  public static GameManager01 Instance { get; private set; }
  [SerializeField]
  Canvas _gameOverCanvas, _pauseCanvas, _levelWinCanvas;
  
  bool _isPaused = false;
  
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {

  }

  void Awake()
  {
    if (Instance == null)
    {
      Instance = this;
    }
    else
    {
      Destroy(gameObject);
    }
    _gameOverCanvas.gameObject.SetActive(false);
  }

  public void GameOver()
  {
    Time.timeScale = 0;
    Debug.Log("Game Over");
    _gameOverCanvas.gameObject.SetActive(true);
  }

  public void LevelWin()
  {
    Time.timeScale = 0;
    Debug.Log("Level Complete!");
    _levelWinCanvas.gameObject.SetActive(true);
  }

  public void StartGame()
  {
    Time.timeScale = 1;
    Debug.Log("Game Restarted");
    _gameOverCanvas.gameObject.SetActive(false);
  }

  public void QuitGame()
  {
    //Note: This will not work in the editor, but will work in a built game
    Application.Quit();
    Debug.Log("Quit Game");
  }

  public void PauseGame()
  {
    if (_isPaused)
    {
      Time.timeScale = 1;
      _pauseCanvas.gameObject.SetActive(false);
      _isPaused = false;
    }
    else
    {
      Time.timeScale = 0;
      _pauseCanvas.gameObject.SetActive(true);
      _isPaused = true;
    }
  }

  public void SceneSelect(string level)
  {
    Time.timeScale = 1;
    SceneManager.LoadScene(level);
  }
}

