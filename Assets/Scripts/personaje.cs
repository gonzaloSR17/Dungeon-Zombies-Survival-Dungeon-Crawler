using UnityEngine;

public class Personaje : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private BoxCollider2D colEspada;
    [SerializeField] private UIManager uIManager;
    [SerializeField] private AudioClip sonidoHerida;

    private Rigidbody2D rig;
    private Animator anim;
    private SpriteRenderer spritePersonaje;
    private AudioSource audioSource;
    private int vidaPersonaje = 3;
    private bool estaAtacando = false; 

    private float posColX = 1;
    private float posColY = 0;

    private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        spritePersonaje = GetComponentInChildren<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            anim.SetTrigger("Ataca");
            estaAtacando = true; 
            Invoke(nameof(DesactivarAtaque), 0.5f);
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            causarHerida();
        }
    }

    private void FixedUpdate()
    {
        Movimiento();
    }


    // Funcion con 2 boolenaos para invertir el sprite
    private void Movimiento()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        rig.linearVelocity = new Vector2(horizontal, vertical) * velocidad;
        anim.SetFloat("Camina", Mathf.Abs(rig.linearVelocity.magnitude));

        if (horizontal > 0)
        {
            colEspada.offset = new Vector2(posColX, posColY);
            spritePersonaje.flipX = false;
        }
        else if (horizontal < 0)
        {
            colEspada.offset = new Vector2(-posColX, posColY);
            spritePersonaje.flipX = true;
        }
    }


    // Funcion para causar herida al jugador
    private void causarHerida()
    {
        if (vidaPersonaje > 0)
        {
            vidaPersonaje--;
            uIManager.RestaCorazones(vidaPersonaje);
            audioSource.PlayOneShot(sonidoHerida);

            if (vidaPersonaje == 0)
            {
                Debug.Log("Has Muerto");
                anim.SetTrigger("Muere");
                Invoke(nameof(Morir), 1f);
            }
        }
    }


    // Funcion para suamr vida
    public void SumaVida()
    {
        if (vidaPersonaje < 3)
        {
            uIManager.SumaCorazones(vidaPersonaje);
            vidaPersonaje++;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.CompareTag("Orco") || collision.CompareTag("rata")) && !estaAtacando) 
        {
            Debug.Log("Colisión detectada con: " + collision.gameObject.name);
            causarHerida();
        }
    }

    private void DesactivarAtaque()
    {
        estaAtacando = false; 
    }

    private void Morir()
    {
        Destroy(this.gameObject);
    }
}
