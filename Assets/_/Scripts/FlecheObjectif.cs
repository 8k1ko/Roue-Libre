using UnityEngine;
using TMPro;

// À mettre sur un objet du HUD qui reste TOUJOURS ACTIF (ex. "Objectif", enfant du HUD).
// Une flèche à l'écran pointe vers la voiture et le texte affiche la distance.
// Par défaut, elle apparaît seulement quand toutes les pièces sont ramassées.
public class FlecheObjectif : MonoBehaviour
{
    public Transform cible;            // la voiture
    public Transform joueur;           // PlayerArmature
    public RectTransform fleche;       // l'image de la flèche (enfant)
    public TMP_Text texteDistance;     // optionnel : affiche "42 m"
    public Inventaire inventaire;      // l'inventaire du niveau
    public bool seulementQuandComplet = true;

    void Update()
    {
        bool visible = !seulementQuandComplet || (inventaire != null && inventaire.EstComplet);

        if (fleche != null) fleche.gameObject.SetActive(visible);
        if (texteDistance != null) texteDistance.gameObject.SetActive(visible);
        if (!visible || cible == null || joueur == null || Camera.main == null) return;

        // Direction vers la voiture, à plat (on ignore la hauteur)
        Vector3 vers = cible.position - joueur.position;
        vers.y = 0f;

        // Direction où regarde la caméra, à plat
        Vector3 avant = Camera.main.transform.forward;
        avant.y = 0f;

        // Angle entre les deux : la flèche tourne pour montrer le chemin
        float angle = Vector3.SignedAngle(avant, vers, Vector3.up);
        if (fleche != null) fleche.localRotation = Quaternion.Euler(0f, 0f, -angle);

        if (texteDistance != null)
            texteDistance.text = Mathf.RoundToInt(vers.magnitude) + " m";
    }
}
