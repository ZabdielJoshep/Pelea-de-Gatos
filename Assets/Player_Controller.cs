using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Controller : MonoBehaviour
{
    public float velocidad = 5f;
    public Animator animator;

    private Vector2 movimiento;

    void Update()
    {
        float velocidadX = movimiento.x * velocidad * Time.deltaTime;

        transform.position += new Vector3(velocidadX, 0, 0);

        // Animator movement FLOAT
        animator.SetFloat("movement", Mathf.Abs(movimiento.x));

        // Girar personaje
        if (movimiento.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (movimiento.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    // MOVE
    public void OnMove(InputValue value)
    {
        movimiento = value.Get<Vector2>();
    }

    // ATTACK
    public void OnAttack(InputValue value)
    {
        animator.SetTrigger("atack1");
    }

    // PARRY
    public void OnParry(InputValue value)
    {
        animator.SetTrigger("parry");
    }

    // ATTACK DIST
    public void OnAttackDist(InputValue value)
    {
        animator.SetTrigger("atack2");
    }
}