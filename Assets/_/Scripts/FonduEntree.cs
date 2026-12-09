using UnityEngine;
using System.Collections;

// À mettre sur le Canvas "FonduEntree" (un grand rectangle noir qui couvre l'écran).
// Au début de la scène, l'écran est noir puis il disparaît doucement.
[RequireComponent(typeof(CanvasGroup))]
public class FonduEntree : MonoBehaviour
{
    public float duree = 1.5f;   // durée du fondu en secondes

    IEnumerator Start()
    {
        CanvasGroup groupe = GetComponent<CanvasGroup>();
        groupe.alpha = 1f;
        groupe.blocksRaycasts = false;   // le noir ne bloque pas les clics sur les boutons
        groupe.interactable = false;

        yield return null;               // on attend une image : le chargement de la scène peut saccader

        float t = 0f;
        while (t < duree)
        {
            // Time.unscaledDeltaTime : marche même si le temps du jeu est arrêté
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            groupe.alpha = 1f - Mathf.Clamp01(t / duree);
            yield return null;
        }

        groupe.alpha = 0f;
        gameObject.SetActive(false);
    }
}
