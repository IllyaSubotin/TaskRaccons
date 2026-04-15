using System.Collections.Generic;
using UnityEngine;

public class AimService
{
    private const int MaxBounces = 3;
    private const float MaxDistance = 20f;

    private LayerMask _mask;

    public AimService(LayerMask mask)
    {
        _mask = mask;
    }

    public List<Vector3> CalculatePath(Vector3 start, Vector3 direction)
    {
        List<Vector3> points = new();

        points.Add(start);

        Vector3 currentPos = start;
        Vector3 currentDir = direction;

        for (int i = 0; i < MaxBounces; i++)
        {
            if (Physics.Raycast(currentPos, currentDir, out RaycastHit hit, MaxDistance, _mask))
            {
                points.Add(hit.point);

                // 🔥 відбиття
                currentDir = Vector3.Reflect(currentDir, hit.normal);
                currentPos = hit.point + currentDir * 0.01f;
            }
            else
            {
                points.Add(currentPos + currentDir * MaxDistance);
                break;
            }
        }

        return points;
    }
}
