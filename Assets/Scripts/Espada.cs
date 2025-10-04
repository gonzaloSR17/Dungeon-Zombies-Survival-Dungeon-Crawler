using UnityEngine;

public class Espada : MonoBehaviour
{
    private BoxCollider2D colEspada;

    private void Awake() {
        colEspada = GetComponent<BoxCollider2D>();
    }

    // Si el collider de espada choca con el tag del enemigo
    private void OnTriggerEnter2D(Collider2D otro) {

        if (otro.CompareTag("Orco")) {
            Destroy(otro.gameObject);
        }
    }
}
