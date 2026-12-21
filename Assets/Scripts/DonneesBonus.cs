using UnityEngine;

public enum TypeBonus
{
    Bouclier,
    TempsBonus
}

[CreateAssetMenu(fileName = "NouveauBonus", menuName = "Livraison/Donnees Bonus")]
public class DonneesBonus : ScriptableObject
{
    [Header("Identification")]
    public string nomBonus = "Bouclier";
    public TypeBonus typeBonus = TypeBonus.Bouclier;

    [Header("Effets")]
    public float valeurTempsAjoutee = 10f;
    public float dureeEffet = 6f;
}