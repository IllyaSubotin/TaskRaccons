using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class MargeService 
{
    [Inject] private CubePool _cubePool;
    [Inject] private BoosterService _boosterService;
    [Inject] private GameSettingConfig _config;

    public void TryMerge(CubePresenter a, CubeView otherView, Collision collision)
    {
        var b = otherView.GetComponent<CubePresenterHolder>()?.Presenter;

        if (b == null) return;

        if (a == b) return;

        if (a.getValue != b.getValue) return;

        float impulse = collision.impulse.magnitude;
        if (impulse < _config.minImpulse) return;

        var aSpeed = a.getRigidbody.linearVelocity.magnitude;
        var bSpeed = b.getRigidbody.linearVelocity.magnitude;

        if (aSpeed < bSpeed)
            return;

        Merge(a, b);
    }

    public void Merge(CubePresenter main, CubePresenter secondary)
    {
        var mainRb = main.getRigidbody;
        var secRb = secondary.getRigidbody;

        Vector3 midpoint = (main.getTransform.position + secondary.getTransform.position) * 0.5f;
        Vector3 combinedVelocity = (mainRb.linearVelocity + secRb.linearVelocity) * 0.75f;

        _cubePool.Add(secondary);
        _boosterService.RemoveCube(secondary);
        
        secondary.Disable();

        main.getTransform.position = midpoint;
        mainRb.linearVelocity = combinedVelocity;

        main.SetNextValue();
    }




}
