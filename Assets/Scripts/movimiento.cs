using UnityEngine;
using TMPro;

public class movimiento : MonoBehaviour
{
    public Transform monedasZona1;
    public Transform monedasZona2;
    public GameObject puerta;
    public TMP_Text textoContador;
    public TMP_Text textoVictoria;
    public Temporizador temporizador;

    private Rigidbody rb;
    private float velocidad = 10;
    private int contador = 0;
    private int contadorZona1 = 0;
    private int total;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        total = monedasZona1.childCount + monedasZona2.childCount;
        textoContador.text = "Monedas: 0 / " + total;
        textoVictoria.gameObject.SetActive(false);
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        rb.AddForce(new Vector3(h, 0f, v) * velocidad);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Coleccionable")) return;

        other.gameObject.SetActive(false);
        contador++;
        textoContador.text = "Monedas: " + contador + " / " + total;

        if (other.transform.parent == monedasZona1)
        {
            contadorZona1++;
            if (contadorZona1 == monedasZona1.childCount) puerta.SetActive(false);
        }

        if (contador == total)
        {
            textoVictoria.text = "¡Ganaste! Monedas recolectadas: " + contador;
            textoVictoria.gameObject.SetActive(true);
            temporizador.Detener();
            rb.isKinematic = true;
        }
    }
}