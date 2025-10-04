using UnityEngine;

public class ControlTextos : MonoBehaviour
{

    // dsfuoajodnm
    [SerializeField, TextArea(3,10)] private string[] arrayTextos;
    [SerializeField] private UIManager uIManager;
    [SerializeField] private Personaje personaje;

    private int indice;


    private void Awake(){

        personaje = GameObject.FindGameObjectWithTag("Player").GetComponent<Personaje>();

    }

    private void OnMouseDown(){
        float distancia = Vector2.Distance(this.gameObject.transform.position, personaje.transform.position);
        if (distancia <= 2) {
            uIManager.ActivaDesactivaCajaTextos(true);
            ActivaCartel();
        }

    }

    private void ActivaCartel(){

        if (indice < arrayTextos.Length){
            uIManager.MostrarTextos(arrayTextos[indice]);
            indice++;
        } else {
            uIManager.ActivaDesactivaCajaTextos(false);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
