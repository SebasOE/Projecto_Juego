
using UnityEngine;
using UnityEngine.SceneManagement;

public class MuerteUI : MonoBehaviour
{
    public GameObject panelMuerte;

    void Start()
    {
        if (panelMuerte != null)
            panelMuerte.SetActive(false);
    }

    public void MostrarPantallaMuerte()
    {
        if (panelMuerte != null)
            panelMuerte.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
