using UnityEngine;
using TMPro;

public class Temporizador : MonoBehaviour
{
    public TMP_Text textoTiempo;
    private float tiempo = 0f;
    private bool corriendo = true;

    void Update()
    {
        if (!corriendo) return;
        tiempo += Time.deltaTime;
        textoTiempo.text = string.Format("Tiempo: {0:00}:{1:00}", (int)(tiempo / 60), (int)(tiempo % 60));
    }

    public void Detener()
    {
        corriendo = false;
    }
}
