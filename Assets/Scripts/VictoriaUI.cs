using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VictoriaUI : MonoBehaviour
{
    public GameObject panelVictoria;
    public TMP_Text textoMigas;
    public TMP_Text textoDinero;

    private ShopUI tienda;
    private bool mostrada = false;

    void Start()
    {
        tienda = FindFirstObjectByType<ShopUI>();

        if (panelVictoria != null)
            panelVictoria.SetActive(false);
    }

    public void MostrarVictoria()
    {
        if (mostrada)
            return;

        mostrada = true;

        if (panelVictoria != null)
            panelVictoria.SetActive(true);

        if (tienda != null)
        {
            if (textoMigas != null)
                textoMigas.text = tienda.migajasRecogidas + " / " + tienda.migajasObjetivo;

            if (textoDinero != null)
                textoDinero.text = tienda.dineroTotal.ToString("F0") + " monedas";
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void JugarDeNuevo()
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
