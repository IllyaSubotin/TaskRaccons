using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(menuName = "Configs/CubeColorConfig")]
public class CubeColorConfig : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public CubeValue Value;
        public Color Color;
    }

    [SerializeField] private List<Entry> _colors;

    private Dictionary<CubeValue, Color> _map;

    public void Init()
    {
        _map = _colors.ToDictionary(e => e.Value, e => e.Color);
    }

    public Color GetColor(CubeValue value)
    {
        return _map != null && _map.TryGetValue(value, out var color)
            ? color
            : Color.white;
    }
}
