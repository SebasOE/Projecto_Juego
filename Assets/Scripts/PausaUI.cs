using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PausaUI : MonoBehaviour
{
    public GameObject panelPausa;

    private ShopUI tienda;
    private bool pausado = false;

    void Start()
    {
        tienda = FindFirstObjectByType<ShopUI>();

        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (pausado)
        {
            Continuar();
            return;
        }

        if (Time.timeScale == 0f)
            return;

        if (tienda != null && tienda.TiendaAbierta)
            return;

        Pausar();
    }

    public void Pausar()
    {
        pausado = true;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void Continuar()
    {
        pausado = false;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }

    public void Reiniciar()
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

    public void Salir()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
