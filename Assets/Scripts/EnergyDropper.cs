
using UnityEngine;

public class EnergyDropper : MonoBehaviour
{
    [SerializeField] private GameObject energyPrefab;

    public void DropEnergy()
    {
        if (energyPrefab != null)
        {
            Instantiate(
                energyPrefab,
                transform.position + Vector3.up * 0.5f,
                Quaternion.identity
            );
        }
    }
}

