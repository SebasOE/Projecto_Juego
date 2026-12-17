using UnityEngine;
using UnityEngine.UI;

public class InstruccionesUI : MonoBehaviour
{
    public GameObject paginaUnJugador;
    public GameObject paginaMultijugador;
    public Image pestanaUnJugador;
    public Image pestanaMultijugador;
    public Sprite pestanaActiva;
    public Sprite pestanaInactiva;

    void Start()
    {
        MostrarUnJugador();
    }

    public void MostrarUnJugador()
    {
        Cambiar(true);
    }

    public void MostrarMultijugador()
    {
        Cambiar(false);
    }

    void Cambiar(bool unJugador)
    {
        if (paginaUnJugador != null)
            paginaUnJugador.SetActive(unJugador);

        if (paginaMultijugador != null)
            paginaMultijugador.SetActive(!unJugador);

        if (pestanaUnJugador != null)
            pestanaUnJugador.sprite = unJugador ? pestanaActiva : pestanaInactiva;

        if (pestanaMultijugador != null)
            pestanaMultijugador.sprite = unJugador ? pestanaInactiva : pestanaActiva;
    }
}
