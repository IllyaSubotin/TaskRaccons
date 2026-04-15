using UnityEngine;

public class LaunchService
{
    public void Launch(CubePresenter cube, Vector3 direction, float force)
    {
        cube.AddForce(direction * force);
    }
}
