using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BoosterButton : MonoBehaviour
{
    [SerializeField] public Button boosterButton;

    [Inject] private BoosterService _boosterService;

    private void Start()
    {
        boosterButton.onClick.AddListener(() => 
        {
            if(_boosterService.IsSameValueCubes())
            {
                _boosterService.BoosterActivate().Forget();
            }
        });
    }
}
