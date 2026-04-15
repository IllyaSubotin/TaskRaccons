using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class BoosterService 
{
    private List<CubePresenter> _cubes = new List<CubePresenter>();
    private CubePresenter _currentCube;
    private CubePresenter _firstCube;
    private CubePresenter _secondCube;

    public void AddCube(CubePresenter cube)
    {
        _cubes.Add(cube);
        _currentCube = cube;
    }

    public void RemoveCube(CubePresenter cube)
    {
        _cubes.Remove(cube);
    }

    public bool IsSameValueCubes()
    {
        if (_cubes.Count < 3) return false;

        for (int i = 0; i < _cubes.Count - 1; i++)
        {
            int value = (int)_cubes[i].getValue;

            for (int j = i + 1; j < _cubes.Count; j++)
            {
                if ((int)_cubes[j].getValue == value)
                {
                    _firstCube = _cubes[i];
                    _secondCube = _cubes[j];

                    if(_firstCube == _currentCube || _secondCube == _currentCube) break;

                    return true;
                }
            }
        }

        return false;
    }

    public async UniTask BoosterActivate()
    {
        var t1 = _firstCube.getTransform;
        var t2 = _secondCube.getTransform;

        var rb1 = _firstCube.getRigidbody;
        var rb2 = _secondCube.getRigidbody;

        rb1.useGravity = false;
        rb2.useGravity = false;

        rb1.linearVelocity = Vector3.zero;
        rb2.linearVelocity = Vector3.zero;

        float liftHeight = Random.Range(3f, 5f);

        Vector3 p1 = t1.position;
        Vector3 p2 = t2.position;

        await UniTask.WhenAll
        (
            MoveTo(_firstCube, p1 + Vector3.up * liftHeight, 0.4f),
            MoveTo(_secondCube, p2 + Vector3.up * liftHeight, 0.4f)
        );

        await UniTask.WhenAll
        (
            Spin(_firstCube, 360f, 0.4f),
            Spin(_secondCube, -360f, 0.4f)
        );

        Vector3 center = (t1.position + t2.position) * 0.5f;

        Vector3 offset = Vector3.right * 1.2f;

        t1.position = center - offset;
        t2.position = center + offset;

        await UniTask.Delay(100);

        rb1.useGravity = true;
        rb2.useGravity = true;

        Vector3 dir = (t2.position - t1.position).normalized;

        rb1.AddForce(dir * 8f, ForceMode.Impulse);
        rb2.AddForce(-dir * 6f, ForceMode.Impulse);
    }

    private async UniTask MoveTo(CubePresenter cube, Vector3 target, float duration)
    {
        Vector3 start = cube.getTransform.position;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            // ease out
            t = 1 - Mathf.Pow(1 - t, 3);

            cube.SetPosition(Vector3.Lerp(start, target, t));

            await UniTask.Yield();
        }

        cube.SetPosition(target);
    }

    private async UniTask Spin(CubePresenter cube, float angle, float duration)
    {   
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            float currentAngle = Mathf.Lerp(0, angle, t);

            cube.getTransform.rotation = Quaternion.Euler(0, currentAngle, 0);

            await UniTask.Yield();
        }
    }



}
