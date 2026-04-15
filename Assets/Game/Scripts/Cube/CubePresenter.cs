using UnityEngine;


public class CubePresenter
{
    private CubeModel Model;
    private CubeView View;

    private CubeColorConfig _config;
    private MargeService _margeService;

    public CubeView ViewRef => View;
    public Transform getTransform => View.transform;
    public Rigidbody getRigidbody => View.GetComponent<Rigidbody>();
    public CubeValue getValue => Model.Value;

    public CubePresenter(CubeModel model, CubeView view, CubeColorConfig config, MargeService margeService)
    {
        Model = model;
        View = view;
        _config = config;
        _margeService = margeService;
    }

    public void Initialize()
    {
        View.OnCollisionEntered += HandheldeCollision;
        UpdateColor();
    }


    public void AddForce(Vector3 force)
    {
        View.AddForce(force);
    }

    public void SetPosition(Vector3 position)
    {
        View.transform.position = position;
    }

    public void SetNextValue()
    {
        Model.Value = (CubeValue)((int)Model.Value * 2);

        UpdateColor();
    }

    public void Disable()
    {
        View.gameObject.SetActive(false);
    }

    public void ResetState(Vector3 position, CubeModel cubeModel = null)
    {
        Model.Value = cubeModel != null ? cubeModel.Value : CubeValue.Two;
        View.ResetState(position);

        UpdateColor();
    }

    private void UpdateColor()
    {
        var color = _config.GetColor(Model.Value);
        View.SetColor(color, Model.GetNumericValue());
    }

    private void HandheldeCollision(CubeView otherView, Collision collision)
    {
        _margeService.TryMerge(this, otherView, collision);
    }
}
