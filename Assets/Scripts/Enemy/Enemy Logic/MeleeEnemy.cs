using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;

public class MeleeEnemy : EnemyBase
{
    [Header("Combat")]
    public int _damage = 1;
    public float _attackCooldown = 0.5f;
    public float _attackDelay = 0.5f;

    [Header("Movement")]
    public float _moveInterval = 0.5f;

    private float _lastMoveTime;
    private float _lastAttackTime;
    private bool _isAttacking = false;
    private Vector2Int _attackDir;

    private Transform _player;
    private PlayerHealth _playerHealth;

    // attack visuals
    public Tilemap _attackTilemap;
    public TileBase _attackTile;

    public AudioSource _hitSource;
    public AudioClip _hitSound;
    public AudioClip _dieSound;

    private static Tilemap _sharedAttackTilemap;
    private static AudioSource _sharedAttackSource;
    
    protected override void Start()
    {
        base.Start();

        CacheSharedReferences();

        _attackTilemap = _sharedAttackTilemap;
        _hitSource = _sharedAttackSource;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _player = playerObj.transform;
            _playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (_player == null) return;

        Vector2Int playerGrid = new Vector2Int(
            Mathf.RoundToInt(_player.position.x / _tileSize),
            Mathf.RoundToInt(_player.position.y / _tileSize)
        );

        Vector2Int diff = playerGrid - _gridPos;

        // --- ATTACK if adjacent (cardinal only) ---
        if (IsCardinalAdjacent(diff))
        {
            TryAttack();
            return; // don't move if attacking
        }

        // --- MOVE toward player ---
        if (Time.time - _lastMoveTime >= _moveInterval && !_isAttacking)
        {
            Vector2Int moveDir = GetStepToward(diff);

            if (moveDir != Vector2Int.zero)
            {
                if (TryMove(moveDir))
                {
                    _lastMoveTime = Time.time;
                }
            }
        }
    }

    bool IsCardinalAdjacent(Vector2Int diff)
    {
        return (Mathf.Abs(diff.x) == 1 && diff.y == 0) ||
               (Mathf.Abs(diff.y) == 1 && diff.x == 0);
    }



    void TryAttack()
    {
        if (_isAttacking) return;
        if (Time.time - _lastAttackTime < _attackCooldown) return;

        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        _lastAttackTime = Time.time;

        if (_anim != null)
        {
            _anim.SetTrigger("_Attack");
        }
        // LOCK target grid BEFORE delay
        Vector2Int attackTarget = _gridPos + GetAttackDirection();
        

        ShowAttackTile(attackTarget);

        yield return new WaitForSeconds(_attackDelay);

        if (_player != null && _playerHealth != null)
        {
            Vector2Int playerGrid = new Vector2Int(
                Mathf.RoundToInt(_player.position.x / _tileSize),
                Mathf.RoundToInt(_player.position.y / _tileSize)
            );

            // Only hit if player is STILL on that tile
            if (playerGrid == attackTarget)
            {
                _playerHealth.TakeDamage(_damage);
            }
        }

        _isAttacking = false;
    }

    Vector2Int GetAttackDirection()
    {
        Vector2Int playerGrid = new Vector2Int(
            Mathf.RoundToInt(_player.position.x / _tileSize),
            Mathf.RoundToInt(_player.position.y / _tileSize)
        );

        Vector2Int diff = playerGrid - _gridPos;

        // normalize to cardinal direction
        if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
        {
            return new Vector2Int((int)Mathf.Sign(diff.x), 0);
        }
        else
        {
            return new Vector2Int(0, (int)Mathf.Sign(diff.y));
        }
    }

    Vector2Int GetStepToward(Vector2Int diff)
    {
        // prioritize the larger distance axis (simple chase logic)
        if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
        {
            return new Vector2Int((int)Mathf.Sign(diff.x), 0);
        }
        else if (diff.y != 0)
        {
            return new Vector2Int(0, (int)Mathf.Sign(diff.y));
        }

        return Vector2Int.zero;
    }

    void ShowAttackTile(Vector2Int gridPos)
    {
        Vector3Int cell = new Vector3Int(
            Mathf.RoundToInt(gridPos.x),
            Mathf.RoundToInt(gridPos.y),
            0
        );

        if (_attackTilemap != null)
        {
            _attackTilemap.SetTile(cell, _attackTile);
        }

        StartCoroutine(ClearAttackTile(cell));
    }

    IEnumerator ClearAttackTile(Vector3Int cell)
    {
        yield return new WaitForSeconds(_attackDelay);
        _attackTilemap.SetTile(cell, null);
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        if (_hitSource != null && _hitSound != null)
        {
            _hitSource.PlayOneShot(_hitSound);
        }
        // extra behavior for dummy (optional)
        Debug.Log("MeleeEnemy specific reaction");
    }

    protected override void Die()
    {
        if (_hitSource && _dieSound)
        {
            _hitSource.PlayOneShot(_dieSound);
        }

        base.Die();
    }

    void CacheSharedReferences()
    {
        if (_sharedAttackTilemap == null)
        {
            GameObject grid = GameObject.Find("Grid");
            if (grid != null)
            {
                Transform t = grid.transform.Find("AttackEffectTilemap");
                if (t != null)
                    _sharedAttackTilemap = t.GetComponent<Tilemap>();
            }
        }

        if (_sharedAttackSource == null)
        {
            GameObject soundRoot = GameObject.Find("SoundSources");
            if (soundRoot != null)
            {
                Transform t = soundRoot.transform.Find("SlimeAudio");
                if (t != null)
                {
                    _sharedAttackSource = t.GetComponent<AudioSource>();
                }
            }
        }
    }
}