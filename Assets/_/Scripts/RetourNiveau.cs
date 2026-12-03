using UnityEngine;
using UnityEngine.SceneManagement;

// Un seul script pour les deux côtés :
// - dans le niveau : "Perdre()" retient le niveau actuel puis charge la scène de défaite
// - dans GameOver : "Recommencer()" recharge le niveau qu'on vient de perdre
public class RetourNiveau : MonoBehaviour
{
    // static = la valeur reste en mémoire quand on change de scène
    public static string dernierNiveau = "map01";

    public string sceneDefaite = "GameOver";

    // À brancher dans "On Finished" du timer (dans chaque niveau)
    public void Perdre()
    {
        dernierNiveau = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneDefaite);
    }

    // À brancher dans "On Click" du bouton RÉESSAYER (dans GameOver)
    public void Recommencer()
    {
        SceneManager.LoadScene(dernierNiveau);
    }
}
