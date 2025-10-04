using UnityEngine;

public class Objetos : MonoBehaviour
{
    public enum TipoObjeto
    {
        SaludPeque,
        SaludMed,
        Velocidad
    };

    [SerializeField] private TipoObjeto objetosEquipo; // Corregido

    public void UsarObjeto()
    {


        Personaje personaje = GameObject.FindObjectOfType<Personaje>();

        switch (objetosEquipo)
        {
            case TipoObjeto.SaludPeque:
                personaje.SumaVida();
                Debug.Log("Cura un punto de salud");
                break;
            case TipoObjeto.Velocidad:
                Debug.Log("Concede velocidad");
                break;
        }

        Destroy(this.gameObject);
    }
}
