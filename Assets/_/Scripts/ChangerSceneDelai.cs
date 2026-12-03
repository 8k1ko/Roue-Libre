using UnityEngine;
using UnityEngine.SceneManagement;

// Comme ChangerScene, mais attend quelques secondes avant de charger la scène.
// À mettre sur un objet vide qui reste toujours actif (ex. "Chargeur").
public class ChangerSceneDelai : MonoBehaviour
{
    public string nomDeLaScene = "WinNiveau1";
    public float delai = 2f;

    // À brancher dans "Quand Termine ()" de l'Interaction de la voiture
    public void ChangeApresDelai()
    {
        Invoke(nameof(Charger), delai);
    }

    void Charger()
    {
        SceneManager.LoadScene(nomDeLaScene);
    }
}
