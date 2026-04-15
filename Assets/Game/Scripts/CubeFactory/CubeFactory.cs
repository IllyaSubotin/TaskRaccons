using UnityEngine;
using Zenject;

public class CubeFactory : MonoBehaviour
{
    [Header("Cube Settings")]
    [SerializeField] public GameObject startPositionObject;
    [SerializeField] private GameObject cubePrefab;

    private MargeService _margeService;
    private GameSettingConfig _config;
    private CubePool _cubePool;

    [Inject] 
    private void Context(MargeService margeService, GameSettingConfig gameSettingConfig, CubePool cubePool)
    {
        _margeService = margeService;
        _config = gameSettingConfig;
        _cubePool = cubePool;
    }

    private void Start()
    {
        _cubePool.Init(startPositionObject);    
    }


    public CubePresenter CreateCubeAtStartPosition()
    {
        var cube = Instantiate(cubePrefab, startPositionObject.transform.position, Quaternion.identity);

        CubeView cubeView = cube.GetComponent<CubeView>();
        CubeModel cubeModel = CreateCubeModel();

        CubePresenter cubePresenter = new CubePresenter(cubeModel, cubeView, _config.cubeColorConfig, _margeService);
        cubePresenter.Initialize();

        cube.GetComponent<CubePresenterHolder>().Presenter = cubePresenter;

        return cubePresenter;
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
