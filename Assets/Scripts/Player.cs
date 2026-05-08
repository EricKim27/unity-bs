using UnityEngine;

public class Player : MonoBehaviour
{
     // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector3 current = transform.position;
    public Rigidbody2D rb;
    public float v = 5;
    public bool colided = false;
    private GameObject omaera;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        omaera = GameObject.FindWithTag("omaera");
    }

    // Update is called once per frame
    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");    
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * v, moveInput.y * v);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        do_collision();
    }
    void do_collision()
    {
        rb.linearVelocity = omaera.dir * v * 10;
    }
}