using UnityEngine;
using UnityEngine.InputSystem;

// Version mise à jour : ne reverrouille PAS la souris pendant la pause,
// sinon on ne pourrait plus cliquer sur les boutons du menu.
public class BloqueCurseur : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // en pause : on laisse la souris libre

        if (Cursor.lockState != CursorLockMode.Locked
            && Mouse.current != null
            && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
