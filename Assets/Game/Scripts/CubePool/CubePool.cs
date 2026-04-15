using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CubePool
{
    public bool HasAvailable => _pool.Count > 0;

    private  Queue<CubePresenter> _pool = new();
    private GameObject _startPositionObject;
    
    [Inject] private GameSettingConfig _config;

    public void Init(GameObject startPositionObject)
    {
        this._startPositionObject = startPositionObject;
    }

    public void Add(CubePresenter cube)
    {
        cube.Disable();
        _pool.Enqueue(cube);
    }

    public CubePresenter Get()
    {
        if (HasAvailable)
        {
            var cube = _pool.Dequeue();
            var cubeModel = CreateCubeModel();

            cube.ResetState(_startPositionObject.transform.position, cubeModel);

            return cube;
        }

        return null;
    }

    private CubeModel CreateCubeModel()
    {
        if (Random.value < _config.chanceForSecondUpgrade)
        {
            return new CubeModel(CubeValue.Eight);
        }
        else if (Random.value < _config.chanceForFirstUpgrade)
        {
            return new CubeModel(CubeValue.Four);
        }
        else
        {
            return new CubeModel(CubeValue.Two);
        }
    }
}
