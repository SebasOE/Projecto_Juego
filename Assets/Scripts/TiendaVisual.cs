using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TiendaVisual : MonoBehaviour
{
    public ShopUI tienda;

    public Image etiquetaAlmacenamiento;
    public Image etiquetaCaminar;
    public Image etiquetaMigasSabrosas;
    public Image etiquetaRegateo;
    public Sprite etiquetaNormal;
    public Sprite etiquetaGris;

    public TMP_Text nivelAlmacenamiento;
    public TMP_Text nivelCaminar;
    public TMP_Text nivelMigasSabrosas;
    public TMP_Text nivelRegateo;
    public TMP_Text faltaAlmacenamiento;
    public TMP_Text faltaCaminar;
    public TMP_Text faltaMigasSabrosas;
    public TMP_Text faltaRegateo;
    public TMP_Text textoLlevas;

    private int precioBaseAlmacenamiento;
    private int precioBaseCaminar;
    private int precioBaseMigasSabrosas;
    private int precioBaseRegateo;

    void Start()
    {
        precioBaseAlmacenamiento = tienda.precioAlmacenamiento;
        precioBaseCaminar = tienda.precioCaminar;
        precioBaseMigasSabrosas = tienda.precioMigasSabrosas;
        precioBaseRegateo = tienda.precioRegateo;
    }

    void Update()
    {
        if (!tienda.TiendaAbierta)
            return;

        Pintar(etiquetaAlmacenamiento, nivelAlmacenamiento, faltaAlmacenamiento,
        tienda.precioAlmacenamiento, precioBaseAlmacenamiento, tienda.aumentoPrecioAlmacenamiento,
        tienda.PrecioConDescuento(tienda.precioAlmacenamiento));

        Pintar(etiquetaCaminar, nivelCaminar, faltaCaminar,
        tienda.precioCaminar, precioBaseCaminar, tienda.aumentoPrecioCaminar,
        tienda.PrecioConDescuento(tienda.precioCaminar));

        if (etiquetaMigasSabrosas != null)
        {
            Pintar(etiquetaMigasSabrosas, nivelMigasSabrosas, faltaMigasSabrosas,
            tienda.precioMigasSabrosas, precioBaseMigasSabrosas, tienda.aumentoPrecioMigasSabrosas,
            tienda.PrecioConDescuento(tienda.precioMigasSabrosas));
        }

        if (etiquetaRegateo != null)
        {
            if (tienda.nivelRegateo >= tienda.nivelMaximoRegateo)
            {
                etiquetaRegateo.sprite = etiquetaGris;
                nivelRegateo.text = "Nivel máximo";
                faltaRegateo.gameObject.SetActive(false);
            }
            else
            {
                Pintar(etiquetaRegateo, nivelRegateo, faltaRegateo,
                tienda.precioRegateo, precioBaseRegateo, tienda.aumentoPrecioRegateo,
                tienda.precioRegateo);
            }
        }

        if (tienda.migajas == 1)
            textoLlevas.text = "1 migaja";
        else
            textoLlevas.text = tienda.migajas + " migajas";
    }

    void Pintar(Image etiqueta, TMP_Text nivel, TMP_Text falta, int precio, int precioBase, int aumento, int precioPagar)
    {
        int numeroNivel = 1;
        if (aumento > 0)
            numeroNivel = (precio - precioBase) / aumento + 1;
        nivel.text = "Nivel " + numeroNivel;

        int faltan = Mathf.CeilToInt(precioPagar - tienda.dinero);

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