

using UnityEngine;

public class Medkit : MonoBehaviour
{
    [SerializeField] private int healAmount = 2;
    [SerializeField] private float rotationSpeed = 50f;

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerInputController1 player =
            other.GetComponentInParent<PlayerInputController1>();

        if (player != null)
        {
            if (player.Heal(healAmount))
            {
                Destroy(gameObject);
            }
        }
    }
}


