using UnityEngine;

public class Energy : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (player != null)
        {
            player.AddEnergy();
            Destroy(gameObject);
        }
    }
}
