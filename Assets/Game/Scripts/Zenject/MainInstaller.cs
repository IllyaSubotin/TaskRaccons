using UnityEngine;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField] private GameSettingConfig _gameSettingConfig;
    
    public override void InstallBindings()
    {
        _gameSettingConfig.cubeColorConfig.Init();

        Container.Bind<GameSettingConfig>().FromInstance(_gameSettingConfig).AsSingle();
        
        Container.Bind<BoosterService>().AsSingle();
        Container.Bind<CubePool>().AsSingle();
        Container.Bind<MargeService>().AsSingle();
        
        Container.Bind<BoosterButton>().FromComponentInHierarchy().AsSingle();
        Container.Bind<PlayerController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<CubeFactory>().FromComponentInHierarchy().AsSingle();

        Container.Bind<GameController>().AsSingle();
        
        Container.Bind<Bootstrap>().FromComponentInHierarchy().AsSingle();
    }
}
