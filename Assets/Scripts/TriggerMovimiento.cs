using UnityEngine;

public class TriggerMovimiento : MonoBehaviour
{
    [SerializeField]
    MovingObstacle target;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerInputController1 player = other.GetComponentInParent<PlayerInputController1>();
            if (target && _energy == 5)
            {
                target.Activate();
            }
        }
    }
}
