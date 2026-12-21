using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestionnaireBonus : MonoBehaviour
{
    [Header("Prefabs et catalogue")]
    public List<GameObject> prefabsBonus = new List<GameObject>();
    public List<DonneesBonus> catalogueBonus = new List<DonneesBonus>();

    [Header("Points d'apparition")]
    public Transform parentPointsBonus;
    public List<Transform> pointsSpawn = new List<Transform>();

    [Header("Rythme d'apparition")]
    public float intervalleApparition = 12f;
    public int maxBonusSimultanés = 2;

    private readonly List<Transform> pointsOccupes = new List<Transform>();
    private readonly List<GameObject> bonusActifs = new List<GameObject>();

    private void Awake()
    {
        ChargerPoints();
    }

    private void Start()
    {
        StartCoroutine(RoutineApparitionBonus());
    }

    private void ChargerPoints()
    {
        if (parentPointsBonus == null) return;

        pointsSpawn.Clear();
        foreach (Transform enfant in parentPointsBonus)
        {
            if (enfant != null)
                pointsSpawn.Add(enfant);
        }
    }

    private IEnumerator RoutineApparitionBonus()
    {
        while (true)
        {
            float chrono = 0f;
            while (chrono < intervalleApparition)
            {
                if (GameManager.Instance == null || GameManager.Instance.etatActuel == GameManager.EtatPartie.EnCours)
                {
                    chrono += Time.deltaTime;
                }
                yield return null;
            }

            NettoyerBonusDetruits();

            if (GameManager.Instance != null && GameManager.Instance.etatActuel == GameManager.EtatPartie.EnCours)
            {
                TenterFaireApparaitreBonus();
            }
        }
    }

    private void TenterFaireApparaitreBonus()
    {
        if (prefabsBonus.Count == 0 || pointsSpawn.Count == 0)
            return;

        if (bonusActifs.Count >= maxBonusSimultanés)
            return;

        List<Transform> pointsLibres = new List<Transform>();
        foreach (Transform pt in pointsSpawn)
        {
            if (pt != null && !pointsOccupes.Contains(pt))
                pointsLibres.Add(pt);
        }

        if (pointsLibres.Count == 0) return;

        Transform pointChoisi = pointsLibres[Random.Range(0, pointsLibres.Count)];
        GameObject prefabChoisi = prefabsBonus[Random.Range(0, prefabsBonus.Count)];

        if (prefabChoisi == null) return;

        GameObject instance = Instantiate(prefabChoisi, pointChoisi.position, pointChoisi.rotation);
        bonusActifs.Add(instance);
        pointsOccupes.Add(pointChoisi);

        if (instance.TryGetComponent(out BonusInteractif interactif))
        {
            if (interactif.donneesBonus == null && catalogueBonus.Count > 0)
            {
                interactif.donneesBonus = catalogueBonus[Random.Range(0, catalogueBonus.Count)];
            }

            interactif.OnBonusTermine += _ =>
            {
                pointsOccupes.Remove(pointChoisi);
                bonusActifs.Remove(instance);
            };
        }
    }

    private void NettoyerBonusDetruits()
    {
        bonusActifs.RemoveAll(b => b == null);
    }
}