using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject panelModos;

    void Start()
    {
        if (panelModos != null)
            panelModos.SetActive(false);
    }

    public void Jugar()
    {
        if (panelModos != null)
            panelModos.SetActive(true);
        else
            UnJugador();
    }

    public void UnJugador()
    {
        ModoJuego.cooperativo = false;
        SceneManager.LoadScene("Historia");
    }

    public void Multijugador()
    {
        ModoJuego.cooperativo = true;
        SceneManager.LoadScene("Historia");
    }

    public void CerrarModos()
    {
        if (panelModos != null)
            panelModos.SetActive(false);
    }

    public void Instrucciones()
    {
        SceneManager.LoadScene("Instrucciones");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
