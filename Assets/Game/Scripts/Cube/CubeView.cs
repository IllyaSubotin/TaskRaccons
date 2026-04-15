using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CubeView : MonoBehaviour
{
    [SerializeField] private Renderer cubeRenderer;
    [SerializeField] public Rigidbody cubeRigidbody;
    [SerializeField] private List<TMP_Text> valueTexts;

    [HideInInspector] public event Action<CubeView, Collision> OnCollisionEntered;

    private static readonly int ColorId = Shader.PropertyToID("_BaseColor");    
    private MaterialPropertyBlock _materialPropertyBlock;

    private void Awake()
    {
        _materialPropertyBlock = new MaterialPropertyBlock();
    }

    public void SetColor(Color color, int value = 2)
    {
        foreach (var text in valueTexts)
        {
            text.text = value.ToString();
        }
    
        cubeRenderer.GetPropertyBlock(_materialPropertyBlock);

        _materialPropertyBlock.SetColor(ColorId, color);

        cubeRenderer.SetPropertyBlock(_materialPropertyBlock);
    }

    public void AddForce(Vector3 force)
    {
        cubeRigidbody.AddForce(force, ForceMode.Impulse);
    }

    public void ResetState(Vector3 position)
    {
        cubeRigidbody.linearVelocity = Vector3.zero;
        cubeRigidbody.angularVelocity = Vector3.zero;

        transform.position = position;
        transform.rotation = Quaternion.identity;

        gameObject.SetActive(true);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var other = collision.gameObject.GetComponent<CubeView>();

        if (other == null) return;

        OnCollisionEntered?.Invoke(other, collision);
    }


}
