using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float _jumpForce = 10f;
    [SerializeField]
    private GameObject _menu;
    private Rigidbody2D _rigidbody;
    private int _score = 0;

    public int Score => _score;

    public bool IsAlive => gameObject.activeSelf;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        gameObject.SetActive(false); // Start with the player inactive
    }

    void Update()
    {
        // Use Input System if enabled, otherwise Input.GetMouseButtonDown(0)
        if (Input.GetMouseButtonDown(0))
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce); // Correct way to set jump
        }
        transform.rotation = Quaternion.Euler(0f, 0f, _rigidbody.linearVelocity.y); // Correct property
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameObject.SetActive(false);
        _menu.SetActive(true);
        _score = 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        _score += 1;
    }
}

