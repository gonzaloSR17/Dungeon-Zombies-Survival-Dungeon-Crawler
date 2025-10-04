using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private int totalMonedas;
    private int TotalObjetos;
    private int precioObjeto;

    [SerializeField] private TMP_Text textoMonedas;
    [SerializeField] private List<GameObject> listaCorazones;
    [SerializeField] private Sprite corazonDesactivado, corazonActivado;
    [SerializeField] private GameObject cajaTexto;
    [SerializeField] private TMP_Text textoDialogo;

    [SerializeField] private GameObject panelEquipo;

    // NUEVO: Panel de Victoria
    [SerializeField] private GameObject panelVictoria; 

    void Start()
    {
        Moneda.sumaMoneda += SumarMoneda;

        // Asegurar que el panel de victoria esté oculto al inicio
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);
        }
        else
        {
            Debug.LogError("Panel de Victoria no está asignado en el Inspector.");
        }
    }

    private void OnDestroy()
    {
        Moneda.sumaMoneda -= SumarMoneda;
    }

    private void Update()
    {
        VerificarEnemigos();
    }

    private void SumarMoneda(int moneda)
    {
        totalMonedas += moneda;
        if (textoMonedas != null)
        {
            textoMonedas.text = totalMonedas.ToString();
        }
        else
        {
            Debug.LogError("textoMonedas no está asignado en el Inspector.");
        }
    }

    public void RestaCorazones(int indice)
    {
        Image imageCorazon = listaCorazones[indice].GetComponent<Image>();
        imageCorazon.sprite = corazonDesactivado;
    }

    public void ActivaDesactivaCajaTextos(bool activado)
    {
        cajaTexto.SetActive(activado);
    }

    public void MostrarTextos(string texto)
    {
        textoDialogo.text = texto.ToString();
    }

    #region TIENDA

    public void PrecioObjeto(string objeto)
    {
        switch (objeto)
        {
            case "BotonPocionPeque":
                precioObjeto = 3;
                break;
            case "BotonPocionVelocidad":
                precioObjeto = 3;
                break;
        }
    }

    // Añade un corazon al curarte 

    public void SumaCorazones(int indice)
    {
        Image imagenCorazon = listaCorazones[indice].GetComponent<Image>();
        imagenCorazon.sprite = corazonActivado;
    }

    // le pasamos desde la carpeta resouce el recurso para caqrgar en el inventario

    public void AdquirirObjeto(string objeto)
    {
        PrecioObjeto(objeto);

        if (precioObjeto <= totalMonedas && TotalObjetos < 3)
        {
            TotalObjetos++;
            totalMonedas -= precioObjeto;
            textoMonedas.text = totalMonedas.ToString();

            GameObject equipo = (GameObject)Resources.Load(objeto);
            Instantiate(equipo, Vector3.zero, Quaternion.identity, panelEquipo.transform);
        }
    }


    // Si no queda ningun enemigo imprimimos la funcion verificar

    #endregion

  
    private void VerificarEnemigos()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Orco");

        if (enemigos.Length == 0 && panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }
    }
}
