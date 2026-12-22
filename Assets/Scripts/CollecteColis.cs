using System;
using System.Collections;
using UnityEngine;

public class CollecteColis : MonoBehaviour
{
    [Header("Affichage sur la tête")]
    public Transform pointTete;
    public float echelleVisuelTete = 0.5f;
    private GameObject colisVisuelTete;

    [Header("Animation feedback (UI GOOD!)")]
    public Animator animatorGood;
    public string triggerGood = "Afficher";

    [Header("État du colis transporté")]
    public DonneesColis colisActuel;
    public float tempsEcouleTransport;
    public int chocsSubis;

    [Header("Détection obstacles")]
    public float delaiEntreChocs = 0.6f;
    private float dernierChocTemps = -999f;

    [Header("Invulnérabilité après choc")]
    public float dureeInvulnerabilite = 1.2f;
    public float intervalleClignotement = 0.12f;
    public Renderer[] renderersJoueur;
    public bool clignoterColisTete = true;
    private bool estInvulnerable;
    private Coroutine coroutineInvulnerabilite;

    [Header("Bonus actif")]
    public bool bouclierActif = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sonPrise;
    public AudioClip sonLivraison;
    public AudioClip sonChoc;
    public AudioClip sonDestruction;

    public bool EstEnLivraison { get; private set; }

    public event Action<DonneesColis> OnColisPris;
    public event Action<DonneesColis, int, float> OnColisLivre;
    public event Action<DonneesColis, int> OnColisDetruit;

    private void Awake()
    {
        if (renderersJoueur == null || renderersJoueur.Length == 0)
        {
            renderersJoueur = GetComponentsInChildren<Renderer>();
        }
    }

    private void OnDisable()
    {
        ArreterInvulnerabilite();
    }

    private void AfficherGood()
    {
        if (animatorGood != null && !string.IsNullOrEmpty(triggerGood))
        {
            animatorGood.SetTrigger(triggerGood);
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.etatActuel != GameManager.EtatPartie.EnCours)
            return;

        if (colisActuel != null)
        {
            tempsEcouleTransport += Time.deltaTime;
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (GameManager.Instance != null && GameManager.Instance.etatActuel != GameManager.EtatPartie.EnCours)
            return;

        if (hit.collider.TryGetComponent(out Obstacle _))
        {
            if (!estInvulnerable && Time.time - dernierChocTemps >= delaiEntreChocs)
            {
                dernierChocTemps = Time.time;
                SubirChocObstacle();
            }
        }
    }

    public void PrendreColis(DonneesColis nouveauColis)
    {
        if (nouveauColis == null) return;

        colisActuel = nouveauColis;
        tempsEcouleTransport = 0f;
        chocsSubis = 0;

        AfficherColisSurTete(nouveauColis);
        JouerSon(sonPrise);

        if (GestionnaireCommandes.Instance != null)
        {
            GestionnaireCommandes.Instance.SignalerColisRecupere();
        }

        OnColisPris?.Invoke(colisActuel);
        AfficherGood();
    }

    private void AfficherColisSurTete(DonneesColis donnees)
    {
        SupprimerColisSurTete();

        if (pointTete == null) return;

        if (donnees != null && donnees.prefabColis != null)
        {
            colisVisuelTete = Instantiate(donnees.prefabColis, pointTete, false);
            colisVisuelTete.transform.localPosition = Vector3.zero;
            colisVisuelTete.transform.localRotation = Quaternion.identity;
            colisVisuelTete.transform.localScale = Vector3.one * echelleVisuelTete;

            if (colisVisuelTete.TryGetComponent(out ColisInteractif interactif))
            {
                Destroy(interactif);
            }

            foreach (Collider col in colisVisuelTete.GetComponentsInChildren<Collider>())
            {
                Destroy(col);
            }
        }
        else
        {
            colisVisuelTete = GameObject.CreatePrimitive(PrimitiveType.Cube);
            colisVisuelTete.transform.SetParent(pointTete, false);
            colisVisuelTete.transform.localScale = Vector3.one * 0.45f;

            Collider col = colisVisuelTete.GetComponent<Collider>();
            if (col != null) Destroy(col);
        }
    }

    private void SupprimerColisSurTete()
    {
        if (colisVisuelTete != null)
        {
            Destroy(colisVisuelTete);
            colisVisuelTete = null;
        }
    }

    public void ActiverBouclier()
    {
        bouclierActif = true;
    }

    public void SubirChocObstacle()
    {
        if (estInvulnerable) return;

        if (bouclierActif)
        {
            bouclierActif = false;
            JouerSon(sonChoc);
            DemarrerInvulnerabilite();
            return;
        }

        if (colisActuel == null)
        {
            JouerSon(sonChoc);
            DemarrerInvulnerabilite();
            return;
        }

        chocsSubis += 1;

        if (colisActuel.maxChocsObstacles >= 0 && chocsSubis > colisActuel.maxChocsObstacles)
        {
            DonneesColis colisPerdu = colisActuel;
            int chocsFinaux = chocsSubis;
            colisActuel = null;
            SupprimerColisSurTete();
            JouerSon(sonDestruction);
            DemarrerInvulnerabilite();
            OnColisDetruit?.Invoke(colisPerdu, chocsFinaux);
            return;
        }

        JouerSon(sonChoc);
        DemarrerInvulnerabilite();
    }

    private void DemarrerInvulnerabilite()
    {
        if (coroutineInvulnerabilite != null)
        {
            StopCoroutine(coroutineInvulnerabilite);
        }
        coroutineInvulnerabilite = StartCoroutine(RoutineInvulnerabilite());
    }

    private void ArreterInvulnerabilite()
    {
        if (coroutineInvulnerabilite != null)
        {
            StopCoroutine(coroutineInvulnerabilite);
            coroutineInvulnerabilite = null;
        }
        estInvulnerable = false;
        DefinirVisibilite(true);
    }

    private IEnumerator RoutineInvulnerabilite()
    {
        estInvulnerable = true;
        float tempsEcoule = 0f;
        bool estVisible = true;

        while (tempsEcoule < dureeInvulnerabilite)
        {
            estVisible = !estVisible;
            DefinirVisibilite(estVisible);

            float pas = Mathf.Min(intervalleClignotement, dureeInvulnerabilite - tempsEcoule);
            yield return new WaitForSeconds(pas);
            tempsEcoule += pas;
        }

        DefinirVisibilite(true);
        estInvulnerable = false;
        coroutineInvulnerabilite = null;
    }

    private void DefinirVisibilite(bool estVisible)
    {
        if (renderersJoueur != null)
        {
            foreach (Renderer rendererJoueur in renderersJoueur)
            {
                if (rendererJoueur != null) rendererJoueur.enabled = estVisible;
            }
        }

        if (clignoterColisTete && colisVisuelTete != null)
        {
            foreach (Renderer rendererColis in colisVisuelTete.GetComponentsInChildren<Renderer>())
            {
                if (rendererColis != null) rendererColis.enabled = estVisible;
            }
        }
    }

    // Debut du code Inspiré de https://docs.unity3d.com/6000.1/Documentation/ScriptReference/AudioSource.PlayOneShot.html
    private void JouerSon(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    // Fin du code 

    public void LivrerColis()
    {
        if (colisActuel == null || EstEnLivraison) return;
        EstEnLivraison = true;

        try
        {
            DonneesColis colisLivre = colisActuel;
            int pointsGagnes = colisLivre.pointsLivraison;
            float tempsGagne = 0f;

            colisActuel = null;
            SupprimerColisSurTete();
            JouerSon(sonLivraison);
            AfficherGood();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AjouterLivraison(pointsGagnes, tempsGagne);
            }

            if (GestionnaireCommandes.Instance != null)
            {
                GestionnaireCommandes.Instance.SignalerColisLivre();
            }

            OnColisLivre?.Invoke(colisLivre, pointsGagnes, tempsGagne);
        }
        finally
        {
            EstEnLivraison = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && GameManager.Instance.etatActuel != GameManager.EtatPartie.EnCours)
            return;

        if (colisActuel == null && other.TryGetComponent(out ColisInteractif colis))
        {
            PrendreColis(colis.Ramasser());
            return;
        }

        if (other.TryGetComponent(out Obstacle _))
        {
            if (!estInvulnerable && Time.time - dernierChocTemps >= delaiEntreChocs)
            {
                dernierChocTemps = Time.time;
                SubirChocObstacle();
            }
        }
    }
}