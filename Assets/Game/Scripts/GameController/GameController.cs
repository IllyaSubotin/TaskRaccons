using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using Zenject;
using Unity.VisualScripting;

public class GameController
{

    private CubePresenter _currentCube;
    private CancellationTokenSource _cts = new CancellationTokenSource();

    private bool _canSpawn = true;
    public bool isBoosterActive = false;

    private CubeFactory _factory;
    private BoosterService _boosterService;
    private PlayerController _player;
    private BoosterButton _boosterButton;
    private CubePool _pool;

    [Inject]
    private void Context(CubeFactory factory, PlayerController player, CubePool pool, BoosterService boosterService, BoosterButton boosterButton)
    {
        _factory = factory;
        _player = player;
        _pool = pool;
        _boosterService = boosterService;
        _boosterButton = boosterButton;
    }

    public void StartGame()
    {
        _player.SetGameController(this);

        _boosterButton.boosterButton.onClick.AddListener(() => 
        {
            if (isBoosterActive) return;

            if(_boosterService.IsSameValueCubes())
            {
                BoosterCooldown().Forget();
            }
        });

        SpawnCube();
    }

    private void SpawnCube()
    {
        if (!_canSpawn) return;

        if(_pool.HasAvailable)
        {
            _currentCube = _pool.Get();
        }
        else
        {
            _currentCube = _factory.CreateCubeAtStartPosition();
        }

        _boosterService.AddCube(_currentCube);
        _player.SetCube(_currentCube);
    }

    public void OnCubeLaunched()
    {
        _currentCube = null;

        CooldownAndSpawn().Forget();
    }

    private async UniTaskVoid CooldownAndSpawn()
    {
        _canSpawn = false;

        await UniTask.Delay(1000, cancellationToken: _cts.Token);

        _canSpawn = true;

        SpawnCube();
    }

    private async UniTask BoosterCooldown()
    {
        isBoosterActive = true;

        await UniTask.Delay(1000, cancellationToken: _cts.Token);

        isBoosterActive = false;
    }
}
