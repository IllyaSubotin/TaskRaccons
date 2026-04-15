using UnityEngine;

[CreateAssetMenu(menuName = "Configs/GameSettingConfig")]
public class GameSettingConfig : ScriptableObject
{
    [Header("Cube Settings")]
    public CubeColorConfig cubeColorConfig;

    [Header("Cube Spawn Settings")]
    [Range(0f, 1f)] public float chanceForFirstUpgrade = 0.25f;
    [Range(0f, 1f)] public float chanceForSecondUpgrade = 0.125f;

    [Header("Merge Settings")]
    public float minImpulse = 2f;
}
