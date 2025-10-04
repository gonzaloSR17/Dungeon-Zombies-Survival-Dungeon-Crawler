using UnityEngine;

public class Moneda : MonoBehaviour
{
    public delegate void SumaMoneda(int moneda);
    public static event SumaMoneda sumaMoneda;

    [SerializeField] private int cantidadMonedas;
    [SerializeField] private AudioClip sonidoRecolectar;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); // Agrega AudioSource si no existe
        }
    }

    // Funcion para destruir la moneda
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SumarMoneda();
            ReproducirSonido();
            GetComponent<SpriteRenderer>().enabled = false; 
            GetComponent<Collider2D>().enabled = false; 
            Destroy(gameObject, sonidoRecolectar.length); 
        }
    }

    // funcion para sumar las monedas del jugador
    private void SumarMoneda()
    {
        sumaMoneda?.Invoke(cantidadMonedas);
    }

    // funcion para reproducir el sonido
    private void ReproducirSonido()
    {
        if (sonidoRecolectar != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoRecolectar);
        }
    }
}
