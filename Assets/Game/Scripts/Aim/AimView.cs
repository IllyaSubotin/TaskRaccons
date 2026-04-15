using UnityEngine;
using System.Collections.Generic;

public class AimView : MonoBehaviour
{
    [SerializeField] private LineRenderer _line;

    public void Draw(List<Vector3> points)
    {
        _line.positionCount = points.Count;

        for (int i = 0; i < points.Count; i++)
        {
            _line.SetPosition(i, points[i]);
        }
    }

    public void Hide()
    {
        _line.positionCount = 0;
    }
}
