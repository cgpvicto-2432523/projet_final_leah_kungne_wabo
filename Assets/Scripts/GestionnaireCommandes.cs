using System.Collections.Generic;
using UnityEngine;

public class GestionnaireCommandes : MonoBehaviour
{
    public static GestionnaireCommandes Instance { get; private set; }

    [Header("Références")]
    public FlecheDirection flecheDirection;
    public CollecteColis joueurCollecte;

    [Header("Catalogue des types de colis")]
    public List<DonneesColis> catalogueColis = new List<DonneesColis>();

    [Header("Parents des points (auto-chargement)")]
    public Transform parentRamassage;
    public Transform parentLivraison;

    [Header("Points de la ville")]
    public List<Transform> pointsRamassage = new List<Transform>();
    public List<Transform> pointsLivraison = new List<Transform>();

    [Header("Décalage vertical d'apparition")]
    public float decalageHauteurColis = 0.5f;

    private GameObject colisActuel;
    private Transform livraisonActuelle;
    private bool enAttenteLivraison;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        ChargerPointsAutomatiquement();
    }

    private void Start()
    {
        DemarrerNouvelleCommande();
    }

    private void ChargerPointsAutomatiquement()
    {
        if (parentRamassage != null)
        {
            pointsRamassage.Clear();
            foreach (Transform enfant in parentRamassage)
                if (enfant != null) pointsRamassage.Add(enfant);
        }
        else if (pointsRamassage.Count == 1 && pointsRamassage[0] != null && pointsRamassage[0].childCount > 0)
        {
            Transform parent = pointsRamassage[0];
            pointsRamassage.Clear();
            foreach (Transform enfant in parent)
                if (enfant != null) pointsRamassage.Add(enfant);
        }

        if (parentLivraison != null)
        {
            pointsLivraison.Clear();
            foreach (Transform enfant in parentLivraison)
                if (enfant != null) pointsLivraison.Add(enfant);
        }
        else if (pointsLivraison.Count == 1 && pointsLivraison[0] != null && pointsLivraison[0].childCount > 0)
        {
            Transform parent = pointsLivraison[0];
            pointsLivraison.Clear();
            foreach (Transform enfant in parent)
                if (enfant != null) pointsLivraison.Add(enfant);
        }
    }

    public void DemarrerNouvelleCommande()
    {
        enAttenteLivraison = false;

        if (colisActuel != null)
        {
            Destroy(colisActuel);
        }

        if (pointsRamassage.Count == 0 || pointsLivraison.Count == 0 || catalogueColis.Count == 0)
        {
            Debug.LogWarning("GestionnaireCommandes : points ou catalogueColis manquant.");
            return;
        }

        // Choisit un type de colis au hasard
        DonneesColis donneesChoisies = catalogueColis[Random.Range(0, catalogueColis.Count)];
        if (donneesChoisies == null || donneesChoisies.prefabColis == null)
        {
            Debug.LogWarning("GestionnaireCommandes : DonneesColis ou son prefabColis est null.");
            return;
        }

        // Choisit un point de ramassage et une zone de livraison
        Transform pointColis = pointsRamassage[Random.Range(0, pointsRamassage.Count)];
        livraisonActuelle = pointsLivraison[Random.Range(0, pointsLivraison.Count)];

        if (pointsLivraison.Count > 1 && livraisonActuelle == pointColis)
        {
            int indexSuivant = (pointsLivraison.IndexOf(livraisonActuelle) + 1) % pointsLivraison.Count;
            livraisonActuelle = pointsLivraison[indexSuivant];
        }

        Vector3 positionSpawn = pointColis.position + Vector3.up * decalageHauteurColis;
        colisActuel = Instantiate(donneesChoisies.prefabColis, positionSpawn, pointColis.rotation);

        if (colisActuel.TryGetComponent(out ColisInteractif interactif))
        {
            interactif.Initialiser(donneesChoisies);
        }

        if (flecheDirection != null)
        {
            flecheDirection.DefinirCible(colisActuel.transform);
        }
    }

    public void SignalerColisRecupere()
    {
        if (enAttenteLivraison) return;

        enAttenteLivraison = true;

        if (flecheDirection != null && livraisonActuelle != null)
        {
            flecheDirection.DefinirCible(livraisonActuelle);
        }
    }

    public bool EstLivraisonActive(Transform pointTest)
    {
        if (!enAttenteLivraison || livraisonActuelle == null || pointTest == null)
            return false;

        return pointTest == livraisonActuelle || pointTest.IsChildOf(livraisonActuelle);
    }

    public void SignalerColisLivre()
    {
        if (!enAttenteLivraison) return;

        DemarrerNouvelleCommande();
    }
}