using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ZoneLivraison : MonoBehaviour
{
    private float dernierDeclenchement = -999f;
    private const float DELAI_MIN = 0.35f;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time - dernierDeclenchement < DELAI_MIN) return;
        if (GameManager.Instance != null && GameManager.Instance.etatActuel != GameManager.EtatPartie.EnCours)
            return;
        if (GestionnaireCommandes.Instance == null) return;

        if (!GestionnaireCommandes.Instance.EstLivraisonActive(transform))
            return;

        CollecteColis collecte = other.GetComponentInParent<CollecteColis>();
        if (collecte != null && collecte.colisActuel != null)
        {
            dernierDeclenchement = Time.time;
            collecte.LivrerColis();
        }
    }
}