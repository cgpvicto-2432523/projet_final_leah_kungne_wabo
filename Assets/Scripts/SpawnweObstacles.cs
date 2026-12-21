using System.Collections.Generic;
using UnityEngine;

public class SpawnerObstacles : MonoBehaviour
{
    public GameObject[] prefabsObstacles;
    public Transform[] morceauxDeRoute;
    public int nombreObstaclesActifs = 8;

    private List<GameObject> obstaclesInstancies = new List<GameObject>();

    private void Start()
    {
        GenererObstaclesAleatoires();
    }

    public void GenererObstaclesAleatoires()
    {
        foreach (GameObject obs in obstaclesInstancies)
        {
            if (obs != null) Destroy(obs);
        }
        obstaclesInstancies.Clear();

        if (prefabsObstacles.Length == 0 || morceauxDeRoute.Length == 0) return;

        for (int i = 0; i < nombreObstaclesActifs; i++)
        {
            Transform routeChoisie = morceauxDeRoute[Random.Range(0, morceauxDeRoute.Length)];
            GameObject prefabChoisi = prefabsObstacles[Random.Range(0, prefabsObstacles.Length)];

            // Petit décalage aléatoire autour du centre de la route
            Vector3 decalage = new Vector3(Random.Range(-1.5f, 1.5f), 0f, Random.Range(-1.5f, 1.5f));
            Vector3 position = routeChoisie.position + decalage;

            GameObject nouveau = Instantiate(prefabChoisi, position, routeChoisie.rotation);
            obstaclesInstancies.Add(nouveau);
        }
    }
}