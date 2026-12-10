using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// À mettre sur le Canvas "MenuPause" (dans chaque niveau).
// Ouvre/ferme le menu avec ÉCHAP (ou P) ou avec le bouton icône en haut.
public class PauseMenu : MonoBehaviour
{
    [Header("À glisser depuis la Hierarchy")]
    public GameObject panneau;          // PanneauPause (le fond + les 3 boutons)
    public GameObject boutonQuitter;    // BtnQuitter (caché automatiquement sur le Web)

    [Header("Nom EXACT de la scène du menu principal")]
    public string nomSceneMenu = "main menu";

    bool enPause;
    PlayerInput joueurInput;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        joueurInput = FindFirstObjectByType<PlayerInput>();

        if (panneau != null) panneau.SetActive(false);

#if UNITY_WEBGL && !UNITY_EDITOR
        if (boutonQuitter != null) boutonQuitter.SetActive(false); // Quitter ne marche pas dans un navigateur
#endif
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame)
            OuvrirOuFermer();
    }

    public void OuvrirOuFermer()
    {
        if (enPause) Reprendre(); else Ouvrir();
    }

    public void Ouvrir()
    {
        enPause = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (panneau != null) panneau.SetActive(true);
        if (joueurInput != null) joueurInput.enabled = false; // la caméra ne tourne plus
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reprendre()
    {
        enPause = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (panneau != null) panneau.SetActive(false);
        if (joueurInput != null) joueurInput.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void AllerMenuPrincipal()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(nomSceneMenu);
    }

    public void Quitter()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
