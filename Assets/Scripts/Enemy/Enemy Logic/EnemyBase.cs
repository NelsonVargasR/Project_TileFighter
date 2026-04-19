using UnityEngine;
using UnityEngine.UI;

public class EnemyBase : MonoBehaviour
{
    public int _maxHealth = 25;
    protected int _currentHealth;

    public float _tileSize = 1f;

    protected Vector2Int _gridPos;

    [Header("Health Bar")]
    public GameObject _healthBarPrefab;
    protected Image _healthFill;
    protected Transform _healthBarInstance;
    
    protected Animator _anim;

    protected virtual void Awake()
    {
        SnapToGrid();
        CreateHealthBar();
        _anim = GetComponent<Animator>();
    }

    protected virtual void Start()
    {
        _currentHealth = _maxHealth;
        UpdateHealthBar();
    }

    protected void SnapToGrid()
    {
        _gridPos = new Vector2Int(
            Mathf.RoundToInt(transform.position.x / _tileSize),
            Mathf.RoundToInt(transform.position.y / _tileSize)
        );

        transform.position = new Vector3(
            _gridPos.x * _tileSize,
            _gridPos.y * _tileSize,
            transform.position.z
        );
    }

    protected bool TryMove(Vector2Int direction)
    {
        Vector2Int targetGrid = _gridPos + direction;

        if (!GridManager.Instance.CanMoveTo(targetGrid))
        {
            return false;
        }

        Vector2Int from = _gridPos;

        if (GridManager.Instance.Move(from, targetGrid, gameObject))
        {
            _gridPos = targetGrid;

            transform.position = new Vector3(
                _gridPos.x * _tileSize,
                _gridPos.y * _tileSize,
                transform.position.z
            );

            return true;
        }

        return false;
    }

    public virtual void TakeDamage(int amount)
    {
        if (_anim != null)
        _anim.SetTrigger("_Hit");

        _currentHealth -= amount;

        UpdateHealthBar();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        GridManager.Instance?.Unregister(_gridPos);

        EnemyManager.Instance?.OnEnemyDied(gameObject, _gridPos);
    }

    void CreateHealthBar()
    {
        if (_healthBarPrefab == null) return;

        GameObject bar = Instantiate(_healthBarPrefab, transform);
        bar.transform.localPosition = new Vector3(0, 0.37f, 0);

        _healthBarInstance = bar.transform;

        _healthFill = bar.transform.Find("BG/Fill").GetComponent<Image>();
    }

    void UpdateHealthBar()
    {
        if (_healthFill == null) return;

        float percent = (float)_currentHealth / _maxHealth;
        _healthFill.fillAmount = percent;

        // optional: hide when full
        if (_healthBarInstance != null)
        {
            _healthBarInstance.gameObject.SetActive(percent < 1f);
        }
    }

    public virtual void ResetState(Vector2Int newGridPos)
    {
        _currentHealth = _maxHealth;

        _gridPos = newGridPos;

        transform.position = new Vector3(
            _gridPos.x * _tileSize,
            _gridPos.y * _tileSize,
            transform.position.z
        );

        if (_healthFill != null)
        {
            UpdateHealthBar();
        }
    }
}