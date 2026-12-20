using UnityEngine;


[CreateAssetMenu(menuName = "Combat/ StoreItem")]

public class StoreItemData : ScriptableObject
{
    [Header("Informações")]

    public int preço;
    public StoreItemEnum tipoDoItem;

    [Header("Referencia")]
    public ItemData itemData;

    [Header("Carta Alocada")]
    public StoreCard cartaAlocada;

}
