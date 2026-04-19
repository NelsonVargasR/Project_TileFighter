using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    public Button _level2Button;
    public TMP_Text _lockedText;

    void Start()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        bool unlocked = ProgressManager.Instance != null &&
                        ProgressManager.Instance.IsTutorialComplete();

        if (unlocked)
        {
            _level2Button.interactable = true;

            // white button
            var colors = _level2Button.colors;
            colors.normalColor = Color.white;
            _level2Button.colors = colors;

            if (_lockedText != null)
                _lockedText.gameObject.SetActive(false);
        }
        else
        {
            _level2Button.interactable = false;

            // red button
            var colors = _level2Button.colors;
            colors.normalColor = Color.red;
            _level2Button.colors = colors;

            if (_lockedText != null)
            {
                _lockedText.gameObject.SetActive(true);
                _lockedText.text = "Complete the tutorial to unlock";
            }
        }
    }
}