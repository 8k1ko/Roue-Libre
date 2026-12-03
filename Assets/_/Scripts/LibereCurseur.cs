using UnityEngine;

// À mettre sur un objet vide dans les scènes de menu / victoire / transition :
// le niveau avait verrouillé la souris, ici on la libère pour pouvoir cliquer.
public class LibereCurseur : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
