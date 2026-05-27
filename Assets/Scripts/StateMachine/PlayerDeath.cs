using UnityEngine;

public class Player : MonoBehaviour
{

    private Animator anim;
    private Rigidbody2D rb;

    private bool morreu = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Morrer();
        }
    }

    public void Morrer()
    {
        if (morreu)
            return;

        morreu = true;

       

        anim.SetTrigger("Die");

        rb.linearVelocity = Vector2.zero;

        GetComponent<PlayerController>().enabled = false;
    }

}







































