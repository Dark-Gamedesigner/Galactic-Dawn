using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileValues", menuName = "Scriptable Objects/ProjectileValues")]
public class ProjectileValues : ScriptableObject
{
    [SerializeField] private float demage = 5.5f;
    [SerializeField] private float lifetime = 2.5f;
}
