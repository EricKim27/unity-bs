using UnityEngine;

public class Omaera : MonoBehaviour
{
     // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D rb;
    public float v = 3f;
    public bool colided = false;
    
    private GameObject player;
    private Vector3 playerpos;
    private Vector2 dir;
    private float time = 10f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        playerpos = player.GetComponent<Player>().current;
    }
    void FixedUpdate()
    {
        if(player == null) return;
        dir = (playerpos - transform.position).normalized;
        rb.linearVelocity = dir * v;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        do_collision();

        Debug.Log("Collided with " + collision.gameObject.name);
    }
    void do_collision()
    {
        rb.linearVelocity = -dir * v * 10;
    }
}
