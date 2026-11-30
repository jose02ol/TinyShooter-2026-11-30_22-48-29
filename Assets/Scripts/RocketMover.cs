using UnityEngine;

public class RocketMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float _speed;
    public bool isPlayerBullet;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isPlayerBullet)
        {
            EnemyNavigator enemy = collision.gameObject.GetComponent<EnemyNavigator>();

            if (enemy != null)
            {
                enemy.TakeDamage(1);
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            PlayerInputController1 player =
                collision.gameObject.GetComponentInParent<PlayerInputController1>();

            if (player != null)
            {
                player.TakeDamage(1);
                Destroy(gameObject);
                return;
            }
        }

        _rigidbody.useGravity = true;
        _rigidbody.linearVelocity = Vector3.zero;

        Destroy(gameObject, 1f);
    }
}
