using System;
using UnityEngine;

public class CollecteColis : MonoBehaviour
{
    [Header("Affichage sur la tête")]
    public Transform pointTete;
    public float echelleVisuelTete = 0.5f;
    private GameObject colisVisuelInstancie;

    [Header("État du colis transporté")]
    public DonneesColis colisActuel;
    public float tempsEcouleTransport;
    public int chocsSubis;

    [Header("Detection obstacles")]
    public float delaiEntreChocs = 0.6f;
    private float dernierChocTemps = -999f;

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

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.etatActuel != GameManager.EtatPartie.EnCours)
            return;

        if (colisActuel != null)
        {
            tempsEcouleTransport += Time.deltaTime;
        }
    }

    public void PrendreColis(DonneesColis nouveauColis)
    {
        if (nouveauColis == null) return;

        colisActuel = nouveauColis;
        tempsEcouleTransport = 0f;
        chocsSubis = 0;

        AfficherColisSurTete(nouveauColis);
        if (audioSource != null && sonPrise != null) audioSource.PlayOneShot(sonPrise);

        if (GestionnaireCommandes.Instance != null)
        {
            GestionnaireCommandes.Instance.SignalerColisRecupere();
        }

        OnColisPris?.Invoke(colisActuel);
        Debug.Log($"Colis pris : {colisActuel.nomColis} ({colisActuel.type})");
    }

    private void AfficherColisSurTete(DonneesColis donnees)
    {
        SupprimerColisSurTete();

        if (pointTete == null)
        {
            Debug.LogWarning("PointTete n'est pas assigné sur CollecteColis !");
            return;
        }

        if (donnees != null && donnees.prefabColis != null)
        {
            colisVisuelInstancie = Instantiate(donnees.prefabColis, pointTete, false);
            colisVisuelInstancie.transform.localPosition = Vector3.zero;
            colisVisuelInstancie.transform.localRotation = Quaternion.identity;
            colisVisuelInstancie.transform.localScale = Vector3.one * echelleVisuelTete;

            if (colisVisuelInstancie.TryGetComponent(out ColisInteractif interactif))
            {
                Destroy(interactif);
            }

            foreach (Collider col in colisVisuelInstancie.GetComponentsInChildren<Collider>())
            {
                Destroy(col);
            }
        }
        else
        {
            colisVisuelInstancie = GameObject.CreatePrimitive(PrimitiveType.Cube);
            colisVisuelInstancie.transform.SetParent(pointTete, false);
            colisVisuelInstancie.transform.localScale = Vector3.one * 0.45f;

            Collider col = colisVisuelInstancie.GetComponent<Collider>();
            if (col != null) Destroy(col);
        }
    }

    private void SupprimerColisSurTete()
    {
        if (colisVisuelInstancie != null)
        {
            Destroy(colisVisuelInstancie);
            colisVisuelInstancie = null;
        }
    }

    public void ActiverBouclier()
    {
        bouclierActif = true;
        Debug.Log("Bouclier activé !");
    }

    public void SubirChocObstacle()
    {
        if (bouclierActif)
        {
            bouclierActif = false;
            Debug.Log("Bouclier brisé ! Aucun dégât sur le colis.");
            return;
        }

        if (colisActuel == null) return;

        chocsSubis++;
        Debug.Log($"Choc obstacle ! ({chocsSubis}/{colisActuel.maxChocsObstacles})");

        if (colisActuel.maxChocsObstacles >= 0 && chocsSubis > colisActuel.maxChocsObstacles)
        {
            DonneesColis colisPerdu = colisActuel;
            int chocsFinaux = chocsSubis;
            Debug.Log($"Colis détruit ({colisPerdu.nomColis}) ! Trop de chocs.");
            colisActuel = null;
            SupprimerColisSurTete();
            OnColisDetruit?.Invoke(colisPerdu, chocsFinaux);
        }
    }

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

        if (other.TryGetComponent(out Obstacle obstacle))
        {
            if (Time.time - dernierChocTemps >= delaiEntreChocs)
            {
                dernierChocTemps = Time.time;
                Debug.Log($"Collision (Trigger) avec : {obstacle.nomObstacle}");
                SubirChocObstacle();
            }
        }
    }
}