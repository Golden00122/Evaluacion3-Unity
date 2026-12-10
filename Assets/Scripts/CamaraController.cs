using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CamaraController : MonoBehaviour
{
// Obtener el jugador
public GameObject jugador; // Lo declaramos como público
// Para guardar la diferencia entre la posición de la cámara y el jugador
private Vector3 offset;
void Start()
{
// Calculando diferencia: a la cámara le restamos la posición del jugador
offset = transform.position - jugador.transform.position;
}
void Update()
{
}
// Se ejecuta cada frame después de haber procesado todo, es mejor para la cámara
private void LateUpdate()
{
// Actualizando la posición de la cámara
transform.position = jugador.transform.position + offset;
}
}
