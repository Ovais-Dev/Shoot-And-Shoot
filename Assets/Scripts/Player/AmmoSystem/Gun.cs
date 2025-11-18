using Unity.Hierarchy;
using UnityEngine;

[CreateAssetMenu(fileName = "Gun", menuName = "Ammos/Gun")]
public class Gun : ScriptableObject
{
    public string gunName;
    public float damage = 2f;
    public float fireRate = 3f;
    public float range = 100f;
    public float reloadTime = 1.5f;
    public int magazineSize = 30;
}

