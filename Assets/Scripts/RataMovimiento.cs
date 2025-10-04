using UnityEngine;

public class RataMovimiento : MonoBehaviour
{
    public float velocidad = 2f;
    public Transform puntoA;
    public Transform puntoB;

    private Vector3 objetivo;
    private Animator animator;

    void Start()
    {
        objetivo = puntoB.position;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, objetivo) < 0.1f)
        {
            objetivo = (objetivo == puntoA.position) ? puntoB.position : puntoA.position;
            Voltear();
        }
    }

    void Voltear()
    {
        Vector3 nuevaEscala = transform.localScale;
        nuevaEscala.x *= -1;
        transform.localScale = nuevaEscala;
    }
}
