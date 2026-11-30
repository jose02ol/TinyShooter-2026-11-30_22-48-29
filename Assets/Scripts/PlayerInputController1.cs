using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerInputController1 : MonoBehaviour
{
    [SerializeField]
    [Range(0f, 5f)]
    float speed;

    [SerializeField]
    float directionZ;

    [SerializeField]
    float directionX;

    [SerializeField]
    Vector2 move;

    private bool _isAttack;
    private Vector2 mousePos;

    Rigidbody rb;
    public bool jump;
    public float ThrustForce = 10000;

    private RaycastHit _hitMouse;
    private Vector3 _lookAtPos;

    [SerializeField]
    private LayerMask _clickableLayers;

    [SerializeField]
    private GameObject _rocketPrefab;

    [SerializeField]
    private Transform _fireStartPos;

    [SerializeField]
    private float _fireRate = 0.25f;
    private float _nextFireTime = 0f;

    [SerializeField]
    private int _health = 5;

    [SerializeField]
    private int _energy = 0;

    [SerializeField]
    private UIManager _uiManager;

    [SerializeField]
    private Slider _healthBar;

    private bool _isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();

        _healthBar.maxValue = _health;
        _healthBar.value = _health;
        _uiManager.UpdateEnergy(_energy);
    }

    // Update is called once per frame
    void Update()
    {
        Move();

        if (jump)
        {
            Jump();
        }

        MousePosInWorld();

        if (_isAttack && Time.time >= _nextFireTime)
        {
            Fire();
            _nextFireTime = Time.time + _fireRate;
        }
    }

    public int GetEnergyCount()
    {
        return _energy;
    }

    private void Fire()
    {
        RocketMover newProjectile = Instantiate(
                _rocketPrefab,
                _fireStartPos.position,
                transform.rotation
            )
            .GetComponent<RocketMover>();

        newProjectile.transform.LookAt(_lookAtPos);
        newProjectile.isPlayerBullet = true;
    }

    public void OnMove(InputValue value) //este metodo esta aqui solo para guardar el valor pulsado pero el movimiento lo programo aparte
    {
        move = value.Get<Vector2>(); //guardo el valor de entrada cuando se detecta el input
    }

    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed;
    }

    public void OnMouseMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        mousePos = input;
        MousePosInWorld();
    }

    private void MousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers))
        {
            _lookAtPos = _hitMouse.point;
        }
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

    private void Move()
    {
        directionX = move.x;
        directionZ = move.y; // si quisiese moverme en vertical si seria en el eje Y porque en unity es asi

        transform.Translate(
            directionX * speed * Time.deltaTime,
            0,
            directionZ * speed * Time.deltaTime
        );
    }

    private void Jump()
    {
        // Debug.log("Jumping");
        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        jump = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        if (_fireStartPos != null)
        {
            Gizmos.DrawLine(_fireStartPos.position, _lookAtPos);
        }

        Gizmos.DrawWireSphere(_lookAtPos, 0.2f);
    }

    
public void TakeDamage(int damage)
{
    if (_isDead) return;

    _health -= damage;
    _health = Mathf.Max(_health, 0);

    _healthBar.value = _health;
    _uiManager.UpdateHealth(_health);

    if (_health <= 0)
    {
        _isDead = true;

        Debug.Log("Jugador muerto. Reiniciando: "
            + SceneManager.GetActiveScene().name);

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}


    public void AddEnergy()
    {
        _energy++;
        _uiManager.UpdateEnergy(_energy);

        Debug.Log("Monedas recogidas: " + _energy);
    }

    public bool Heal(int amount)
    {
        if (_health >= 5)
        {
            return false;
        }

        _health = Mathf.Min(_health + amount, 5);

        _healthBar.value = _health;
        _uiManager.UpdateHealth(_health);

        return true;
    }
}
