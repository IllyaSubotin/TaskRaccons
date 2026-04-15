using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BoosterButton : MonoBehaviour
{
    [SerializeField] public Button boosterButton;
    private CancellationTokenSource _cts = new CancellationTokenSource();
    public bool isBoosterActive = false;

    [Inject] private BoosterService _boosterService;

    private void Start()
    {
        boosterButton.onClick.AddListener(() => 
        {   
            if(isBoosterActive) return;
            
            if(_boosterService.IsSameValueCubes())
            {
                _boosterService.BoosterActivate().Forget();
                StartCooldown();
            }
        });
    }

    private void StartCooldown()
    {
        _cts.Cancel();
        _cts = new CancellationTokenSource();
        BoosterCooldown().Forget();
    }

    
    private async UniTask BoosterCooldown()
    {
        isBoosterActive = true;

        await UniTask.Delay(1000, cancellationToken: _cts.Token);

        isBoosterActive = false;
    }
}
