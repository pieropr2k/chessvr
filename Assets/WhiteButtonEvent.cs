using UnityEngine;
using UnityEngine.Events; // <-- Necesario para el "OnClick"

// Asegura que el objeto tenga un Collider
[RequireComponent(typeof(Collider))]
public class Clickable3DObject : MonoBehaviour
{
    // Esto crea un evento "On Click ()" en el Inspector,
    // ¡igual al de los botones de UI!
    public UnityEvent OnClick;

    // Esta función se llama automáticamente por Unity
    // cuando se hace clic sobre un objeto con un Collider.
    private void OnMouseDown()
    {
        // Cuando se hace clic, "invoca" todos los eventos
        // que hayamos asignado en el Inspector.
        OnClick.Invoke();
    }
}