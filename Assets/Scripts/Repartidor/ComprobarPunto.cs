
using UnityEngine;

public class ComprobarPunto : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("POSICION LOCAL: " + transform.localPosition);
        Debug.Log("POSICION MUNDO: " + transform.position);
    }
}
