using UnityEngine;
using UnityEngine.SceneManagement;

public class Historia : MonoBehaviour
{
    public GameObject[] parrafos;
    public GameObject botonSiguiente;
    public GameObject botonJugar;

    private int parrafoActual = 0;

    void Start()
    {
        for (int i = 0; i < parrafos.Length; i++)
        {
            parrafos[i].SetActive(i == 0);
        }

        botonJugar.SetActive(false);
    }

    public void Siguiente()
    {
        parrafoActual++;

        if (parrafoActual < parrafos.Length)
        {
            parrafos[parrafoActual].SetActive(true);
        }

        if (parrafoActual >= parrafos.Length - 1)
        {
            botonSiguiente.SetActive(false);
            botonJugar.SetActive(true);
        }
    }

    public void Jugar()
    {
        SceneManager.LoadScene("SampleScene");
    }
}