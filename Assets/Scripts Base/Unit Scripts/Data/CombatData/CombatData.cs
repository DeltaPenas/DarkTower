using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/CombatData")]
public class CombatData : ScriptableObject
{
    [Header("Informações")]
    public string nome;
    public List<UnitData> inimigos;

    [Header("Quantidade de inimigos")]
    public int quantidadeMinima = 1;
    public int quantidadeMaxima = 1;

    [Header("Recompensas")]
    public int energia;
    public int moedas;
}