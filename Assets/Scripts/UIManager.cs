using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TMP_Text texteTemps;
    public TMP_Text texteLivraisons;
    public TMP_Text texteColis;

    [Header("Panneaux")]
    public GameObject panneauPause;
    public GameObject panneauFin;
    public GameObject panneauAide;

    [Header("Fin de partie")]
    public TMP_Text texteTitreFin;
    public TMP_Text texteStatsFin;

    [Header("2 contrôles de saisie")]
    public TMP_InputField champPseudo;
    public Slider sliderVolume;

    [Header("Références")]
    public CollecteColis collecteColis;
    public AudioSource sourceMusique;
    public AudioSource sourceSFX;


    private void Start()
    {
        if (panneauPause != null) panneauPause.SetActive(false);
        if (panneauFin != null) panneauFin.SetActive(false);
        if (panneauAide != null) panneauAide.SetActive(false);

        if (sliderVolume != null)
        {
            sliderVolume.minValue = 0f;
            sliderVolume.maxValue = 1f;
            sliderVolume.value = 0.5f;

            AppliquerVolume(sliderVolume.value);
            sliderVolume.onValueChanged.AddListener(AppliquerVolume);
        }
    }
    private void AppliquerVolume(float v)
    {
        if (sourceMusique != null) sourceMusique.volume = v;
        if (sourceSFX != null) sourceSFX.volume = v;
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;

        if (texteTemps != null)
            texteTemps.text = $"Temps : {GameManager.Instance.tempsRestant:F0}s";

        if (texteLivraisons != null)
            texteLivraisons.text = $"Livraisons : {GameManager.Instance.livraisonsEffectuees}";

        if (texteColis != null && collecteColis != null)
        {
            string etatColis = collecteColis.colisActuel != null
                ? $"{collecteColis.colisActuel.nomColis} ({collecteColis.chocsSubis} chocs)"
                : "Aucun colis";

            texteColis.text = collecteColis.bouclierActif ? $"{etatColis} | Bouclier" : etatColis;
        }
    }

    public void BasculerAide()
    {
        if (panneauAide != null)
            panneauAide.SetActive(!panneauAide.activeSelf);
    }

    public void AfficherPause(bool visible)
    {
        Time.timeScale = visible ? 0f : 1f;
        if (panneauPause != null) panneauPause.SetActive(visible);

        if (GameManager.Instance != null)
            GameManager.Instance.etatActuel = visible ? GameManager.EtatPartie.EnPause : GameManager.EtatPartie.EnCours;
    }

    public void Reprendre()
    {
        Debug.Log("Reprendre appelé");
        AfficherPause(false);
    }

    public void AfficherFin(int livraisons, float tempsRestant, float dureeTotale)
    {
        Time.timeScale = 0f;
        if (panneauPause != null) panneauPause.SetActive(false);
        if (panneauFin != null) panneauFin.SetActive(true);

        string pseudo = (champPseudo != null && !string.IsNullOrWhiteSpace(champPseudo.text))
            ? champPseudo.text.Trim()
            : "Livreur";

        if (texteTitreFin != null)
            texteTitreFin.text = $"Temps écoulé — {pseudo}";

        if (texteStatsFin != null)
        {
            float ecoule = Mathf.Max(0f, dureeTotale - tempsRestant);
            texteStatsFin.text =
                $"Total livré : {livraisons} colis\n" +
                $"Temps écoulé : {ecoule:F0} s";
        }
    }

    public void Recommencer()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}