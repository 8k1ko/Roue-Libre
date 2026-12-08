using UnityEngine;

// À mettre sur chaque pièce (l'objet "Piston", PAS sur zone_interaction).
// La pièce monte et descend doucement et tourne sur elle-même.
// La zone "maintenir E" est un enfant de la pièce : elle la suit, donc le E marche toujours.
public class FlotteEtTourne : MonoBehaviour
{
    public float amplitude = 0.2f;      // hauteur du mouvement (en mètres)
    public float vitesse = 2f;          // vitesse du monte-descend
    public float rotation = 60f;        // degrés par seconde (0 = pas de rotation)

    float departY;
    float decalage;

    void Start()
    {
        departY = transform.position.y;
        // Décalage au hasard : les copies ne bougent pas toutes en même temps
        decalage = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        Vector3 p = transform.position;
        p.y = departY + Mathf.Sin(Time.time * vitesse + decalage) * amplitude;
        transform.position = p;

        transform.Rotate(0f, rotation * Time.deltaTime, 0f, Space.World);
    }
}
