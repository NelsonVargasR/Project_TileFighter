using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int _maxHealth = 10;
    public int _currentHealth;

    [Header("UI")]
    public Image _fill;

    void Start()
    {
        _currentHealth = _maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        _currentHealth = Mathf.Max(_currentHealth, 0);

        UpdateUI();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateUI()
    {
        if (_fill == null) return;

        float percent = (float)_currentHealth / _maxHealth;
        _fill.fillAmount = percent;
    }

    void Die()
    {
        Debug.Log("Player died");
        GameManager01.Instance?.GameOver();
    }
}