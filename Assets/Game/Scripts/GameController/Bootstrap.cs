using UnityEngine;
using Zenject;

public class Bootstrap : MonoBehaviour
{
   private GameController _gameController;

    [Inject]
    private void Context(GameController gameController)
    {
        _gameController = gameController;
    }

    private void Start() 
    {
        _gameController.StartGame();
    }
}
