
using UnityEngine;

public class SpawnerSwitch : MonoBehaviour
{
    [SerializeField] private EnemySpawner _spawner;

    private bool _activated = false;

    void OnTriggerEnter(Collider other)
    {
        PlayerInputController1 player =
            other.GetComponentInParent<PlayerInputController1>();

        if (player != null && !_activated)
        {
            _activated = true;

            _spawner.DisableSpawner();

            Debug.Log("Placa activada");
        }
    }
}

