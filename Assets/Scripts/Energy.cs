using UnityEngine;

public class Energy : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        PlayerInputController1 player = other.GetComponentInParent<PlayerInputController1>();
        if (player != null)
        {
            player.AddEnergy();
            Destroy(gameObject);
        }
    }
}
