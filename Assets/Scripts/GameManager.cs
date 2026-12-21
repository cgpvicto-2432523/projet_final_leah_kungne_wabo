using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum EtatPartie
    {
        EnCours,
        EnPause,
        Termine
    }

    [Header("Paramètres de la partie")]
    [Range(90f, 120f)]
    public float dureeTotale = 90f;

    [Header("État actuel")]
    public EtatPartie etatActuel = EtatPartie.EnCours;
    public float tempsRestant;
    public int livraisonsEffectuees = 0;

    [Header("UI")]
    public UIManager uiManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        DemarrerPartie();
    }

    public void DemarrerPartie()
    {
        Time.timeScale = 1f;
        tempsRestant = dureeTotale;
        livraisonsEffectuees = 0;
        etatActuel = EtatPartie.EnCours;
    }

    private void Update()
    {
        if (etatActuel != EtatPartie.EnCours)
            return;

        tempsRestant -= Time.deltaTime;

        if (tempsRestant <= 0f)
        {
            tempsRestant = 0f;
            TerminerPartie();
        }
    }

    public void BasculerPause()
    {
        if (etatActuel == EtatPartie.EnCours)
        {
            etatActuel = EtatPartie.EnPause;
            uiManager?.AfficherPause(true);
        }
        else if (etatActuel == EtatPartie.EnPause)
        {
            ReprendrePartie();
        }
    }

    public void ReprendrePartie()
    {
        if (etatActuel != EtatPartie.EnPause) return;

        etatActuel = EtatPartie.EnCours;
        uiManager?.AfficherPause(false);
    }

    public void AjouterLivraison(int points = 1, float bonusTemps = 0f)
    {
        if (etatActuel != EtatPartie.EnCours)
            return;

        livraisonsEffectuees += points;
        tempsRestant += bonusTemps;
    }

    private void TerminerPartie()
    {
        etatActuel = EtatPartie.Termine;
        uiManager?.AfficherFin(livraisonsEffectuees, tempsRestant, dureeTotale);
    }

    public void RecommencerPartie()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}