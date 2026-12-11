using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TiendaVisual : MonoBehaviour
{
    public ShopUI tienda;

    public Image etiquetaAlmacenamiento;
    public Image etiquetaCaminar;
    public Sprite etiquetaNormal;
    public Sprite etiquetaGris;

    public TMP_Text nivelAlmacenamiento;
    public TMP_Text nivelCaminar;
    public TMP_Text faltaAlmacenamiento;
    public TMP_Text faltaCaminar;
    public TMP_Text textoLlevas;

    private int precioBaseAlmacenamiento;
    private int precioBaseCaminar;

    void Start()
    {
        precioBaseAlmacenamiento = tienda.precioAlmacenamiento;
        precioBaseCaminar = tienda.precioCaminar;
    }

    void Update()
    {
        if (!tienda.TiendaAbierta)
            return;

        Pintar(etiquetaAlmacenamiento, nivelAlmacenamiento, faltaAlmacenamiento,
            tienda.precioAlmacenamiento, precioBaseAlmacenamiento, tienda.aumentoPrecioAlmacenamiento);

        Pintar(etiquetaCaminar, nivelCaminar, faltaCaminar,
            tienda.precioCaminar, precioBaseCaminar, tienda.aumentoPrecioCaminar);

        if (tienda.migajas == 1)
            textoLlevas.text = "1 migaja";
        else
            textoLlevas.text = tienda.migajas + " migajas";
    }

    void Pintar(Image etiqueta, TMP_Text nivel, TMP_Text falta, int precio, int precioBase, int aumento)
    {
        int numeroNivel = 1;
        if (aumento > 0)
            numeroNivel = (precio - precioBase) / aumento + 1;
        nivel.text = "Nivel " + numeroNivel;

        int faltan = Mathf.CeilToInt(precio - tienda.dinero);

        if (faltan > 0)
        {
            etiqueta.sprite = etiquetaGris;
            falta.gameObject.SetActive(true);
            falta.text = "Te faltan " + faltan;
        }
        else
        {
            etiqueta.sprite = etiquetaNormal;
            falta.gameObject.SetActive(false);
        }
    }
}
