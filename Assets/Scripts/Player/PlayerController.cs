using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // movement
    public float _tileSize = 1f;
    public float _moveCooldown = 0.15f;

    private Vector2Int _facing = Vector2Int.down;
    private float _lastMoveTime;
    private Vector2Int _gridPos;
    
    // attack visuals
    public Tilemap _attackTilemap;
    public TileBase _attackTile;
    public float _attackTileDuration = 0.2f;

    private Animator _anim;

    // Audio stuff
    public AudioSource _stepSource;
    public AudioSource _attackSource;

    public AudioClip _stepSound;
    public AudioClip _attackSound;

    void Start()
    {
        if (GridManager.Instance == null)
        {
            Debug.LogError("GridManager missing!");
        }
        //default facing position
        _facing = Vector2Int.down;

        _gridPos = new Vector2Int(
            Mathf.RoundToInt(transform.position.x / _tileSize),
            Mathf.RoundToInt(transform.position.y / _tileSize)
        );

        transform.position = new Vector3(
            _gridPos.x * _tileSize,
            _gridPos.y * _tileSize,
            transform.position.z
        );

        GridManager.Instance.Register(_gridPos, gameObject);
    }

    void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    public void OnMove(InputValue value)
    {
        if (GridManager.Instance == null)
        {
            return;
        }

        // movement cooldown
        if (Time.time - _lastMoveTime < _moveCooldown) return;

        Vector2 inputRaw = value.Get<Vector2>();
        if (inputRaw == Vector2.zero)
        {
            return;
        }

        Vector2Int input;

        if (Mathf.Abs(inputRaw.x) > Mathf.Abs(inputRaw.y))
        {
            input = new Vector2Int((int)Mathf.Sign(inputRaw.x), 0);
        }
        else
        {
            input = new Vector2Int(0, (int)Mathf.Sign(inputRaw.y));
        }
        
        _stepSource.PlayOneShot(_stepSound);

        if (input != _facing)
        {
            _facing = input;
            _anim.SetFloat("_MoveX", _facing.x);
            _anim.SetFloat("_MoveY", _facing.y);
            return;
        }

        _anim.SetTrigger("_Move");
        
        Vector2Int targetGrid = _gridPos + input;

        Vector2Int from = _gridPos;

        if (GridManager.Instance.Move(from, targetGrid, gameObject))
        {
            _gridPos = targetGrid;

            transform.position = new Vector3(
                _gridPos.x * _tileSize,
                _gridPos.y * _tileSize,
                transform.position.z
            );

            _lastMoveTime = Time.time;
        }
    }

    // pause input
    public void OnPause(InputValue value)
    {
        if(value.isPressed)
        {
            GameManager01.Instance?.PauseGame();
        }
    }

    //attack inputs
    public void OnAttack1(InputValue value)
    {
        if (value.isPressed)
        {
            AttackForward();
        }
    }

    public void OnAttack2(InputValue value)
    {
        if (value.isPressed)
        {
            AttackKnight();
        }
    }


    // attack moves
    public void AttackForward()
    {
        _anim.SetTrigger("_Attack");
        _attackSource.PlayOneShot(_attackSound);
        Vector2Int targetGrid = _gridPos + _facing;

        ShowAttackTile(targetGrid);

        HitTile(targetGrid, 5);
    }

    public void AttackKnight()
    {
        Vector2Int forward = _facing;
        Vector2Int right = new Vector2Int(forward.y, -forward.x);

        Vector2Int[] moves = new Vector2Int[]
        {
            forward * 2 + right,
            forward * 2 - right
        };

        _anim.SetTrigger("_Attack");
        _attackSource.PlayOneShot(_attackSound);

        foreach (var move in moves)
        {
            Vector2Int targetGrid = _gridPos + move;

            ShowAttackTile(targetGrid);

            HitTile(targetGrid, 10);
        }
    }

    void HitTile(Vector2Int grid, int damage)
    {
        GameObject obj = GridManager.Instance.GetObject(grid);

        if (obj != null && obj.CompareTag("Enemy"))
        {
            EnemyBase enemy = obj.GetComponent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("Hit enemy");
            }
        }
    }

    void ShowAttackTile(Vector2Int gridPos)
    {
        Vector3Int cell = new Vector3Int(
            Mathf.RoundToInt(gridPos.x),
            Mathf.RoundToInt(gridPos.y),
            0
        );

        _attackTilemap.SetTile(cell, _attackTile);

        StartCoroutine(ClearAttackTile(cell));
    }

    IEnumerator ClearAttackTile(Vector3Int cell)
    {
        yield return new WaitForSeconds(_attackTileDuration);
        _attackTilemap.SetTile(cell, null);
    }

}