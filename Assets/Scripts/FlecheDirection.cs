using UnityEngine;

public class FlecheDirection : MonoBehaviour
{
    [Header("Cible actuelle")]
    public Transform cible;

    private void Update()
    {
        if (cible == null)
        {
            DefinirVisibilite(false);
            return;
        }

        DefinirVisibilite(true);

        Vector3 direction = cible.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void DefinirCible(Transform nouvelleCible)
    {
        cible = nouvelleCible;
    }

    private void DefinirVisibilite(bool visible)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(visible);
        }
    }
}