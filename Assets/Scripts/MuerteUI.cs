using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MuerteUI : MonoBehaviour
{
    public GameObject panelMuerte;
    public TMP_Text textoMigas;
    public TMP_Text textoDinero;

    private ShopUI tienda;

    void Start()
    {
        tienda = FindFirstObjectByType<ShopUI>();

        if (panelMuerte != null)
            panelMuerte.SetActive(false);
    }

    public void MostrarPantallaMuerte()
    {
        if (panelMuerte != null)
            panelMuerte.SetActive(true);

        if (tienda != null)
        {
            if (textoMigas != null)
                textoMigas.text = tienda.migajasTotales.ToString();

            if (textoDinero != null)
                textoDinero.text = tienda.dineroTotal.ToString("F0") + " monedas";
        }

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

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}