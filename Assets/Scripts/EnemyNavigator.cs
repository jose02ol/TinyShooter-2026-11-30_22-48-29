using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyNavigator : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;
    private PlayerInputController1 _player;

    [SerializeField]
    private GameObject _rocketPrefab;

    [SerializeField]
    private Transform _rocketSpawnPoint;

    [SerializeField]
    private float _fireRate = 2f;

    [SerializeField]
    private int _health = 3;

    [SerializeField]
    private Slider _healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        _player = FindAnyObjectByType<PlayerInputController1>();
        if (_player)
            _navMeshAgent.SetDestination(_player.transform.position);
        StartCoroutine(FireRoutine());
        _healthBar.maxValue = _health;
        _healthBar.value = _health;
    }

    // Update is called once per frame
    void Update()
    {
        if (_player)
            _navMeshAgent.SetDestination(_player.transform.position);
        transform.LookAt(
            new Vector3(
                _player.transform.position.x,
                transform.position.y,
                _player.transform.position.z
            )
        );
    }

    IEnumerator FireRoutine()
    {
        while (_player)
        {
            yield return new WaitForSeconds(_fireRate);

            RocketMover newProjectile = Instantiate(
                    _rocketPrefab,
                    _rocketSpawnPoint.position,
                    this.transform.rotation
                )
                .GetComponent<RocketMover>();

            newProjectile.transform.LookAt(
                _player.GetComponentInChildren<Collider>().bounds.center
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;
        _healthBar.value = _health;

        if (_health <= 0)
        {
            EnergyDropper drop = GetComponent<EnergyDropper>();

            if (drop != null)
            {
                drop.DropEnergy();
            }

            Destroy(gameObject);
        }
    }
}
