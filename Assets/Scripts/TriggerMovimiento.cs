
using UnityEngine;

public class TriggerMovimiento : MonoBehaviour
{
    [SerializeField] MovingObstacle target;
    [SerializeField] private int requiredEnergy = 5;

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        PlayerInputController1 player =
            other.GetComponentInParent<PlayerInputController1>();

        if (player != null && !activated)
        {
            if (player.GetEnergyCount() >= requiredEnergy)
            {
                activated = true;

                if (target)
                {
                    target.Activate();
                }

                Debug.Log("Puerta desbloqueada");
            }
            else
            {
                Debug.Log("Necesitas 5 energías");
            }
        }
    }
}

