using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BonusInteractif : MonoBehaviour
{
    [Header("Données du bonus")]
    public DonneesBonus donneesBonus;

    [Header("Durée avant disparition si non pris")]
    public float dureeVieEnScene = 12f;

    public event Action<BonusInteractif> OnBonusTermine;

    private Collider col;
    private bool dejaConsomme;
    private Coroutine routineVie;

    private void Awake()
    {
        col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnEnable()
    {
        dejaConsomme = false;
        if (col != null) col.enabled = true;
        routineVie = StartCoroutine(RoutineExpiration());
    }

    private void OnDisable()
    {
        if (routineVie != null)
        {
            StopCoroutine(routineVie);
            routineVie = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (dejaConsomme || donneesBonus == null) return;
        if (GameManager.Instance != null && GameManager.Instance.etatActuel != GameManager.EtatPartie.EnCours)
            return;

        CollecteColis collecte = other.GetComponentInParent<CollecteColis>();
        if (collecte == null) return;

        dejaConsomme = true;
        if (col != null) col.enabled = false;

        AppliquerBonus(collecte);
        OnBonusTermine?.Invoke(this);
        Destroy(gameObject);
    }

    private void AppliquerBonus(CollecteColis collecte)
    {
        switch (donneesBonus.typeBonus)
        {
            case TypeBonus.Bouclier:
                collecte.ActiverBouclier();
                break;

            case TypeBonus.TempsBonus:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AjouterLivraison(0, donneesBonus.valeurTempsAjoutee);
                }
                Debug.Log($"Bonus temps : +{donneesBonus.valeurTempsAjoutee}s");
                break;
        }
    }

    private IEnumerator RoutineExpiration()
    {
        float tempsPasse = 0f;
        while (tempsPasse < dureeVieEnScene)
        {
            if (GameManager.Instance == null || GameManager.Instance.etatActuel == GameManager.EtatPartie.EnCours)
            {
                tempsPasse += Time.deltaTime;
            }
            yield return null;
        }

        if (!dejaConsomme)
        {
            dejaConsomme = true;
            OnBonusTermine?.Invoke(this);
            Destroy(gameObject);
        }
    }
}