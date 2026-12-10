using UnityEngine;

public class Rotador : MonoBehaviour
{
    void Update()
    {
        // Gira como moneda sobre el eje vertical del mundo
        transform.Rotate(Vector3.up * 90f * Time.deltaTime, Space.World);
    }
}


