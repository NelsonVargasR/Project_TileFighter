using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    // boundaries
    public int _minX = -7;
    public int _maxX = 7;
    public int _minY = -4;
    public int _maxY = 4; 
    
    public static GridManager Instance;

    private Dictionary<Vector2Int, GameObject> _occupants = new();

    void Awake()
    {
        Instance = this;
    }

    public bool IsOccupied(Vector2Int gridPos)
    {
        return _occupants.ContainsKey(gridPos);
    }

    public void Register(Vector2Int gridPos, GameObject obj)
    {
        Debug.Log($"Register {obj.name} at {gridPos}");
        _occupants[gridPos] = obj;
    }

    public void Unregister(Vector2Int gridPos)
    {
        Debug.Log($"Unregister {gridPos}");
        if (_occupants.ContainsKey(gridPos))
        {
            _occupants.Remove(gridPos);
        }
    }

    public bool Move(Vector2Int from, Vector2Int to, GameObject obj)
    {
        if (!CanMoveTo(to))
        {
            return false;
        }

        Unregister(from);
        Register(to, obj);
        return true;
    }

    public bool CanMoveTo(Vector2Int gridPos)
    {
        return InBounds(gridPos) && !IsOccupied(gridPos);
    }

    public GameObject GetObject(Vector2Int gridPos)
    {
        if (_occupants.TryGetValue(gridPos, out GameObject obj))
        {
            return obj;
        }

        return null;
    }

    public bool InBounds(Vector2Int gridPos)
    {
        return !(gridPos.x < _minX || gridPos.x > _maxX ||
                gridPos.y < _minY || gridPos.y > _maxY);
    }
}