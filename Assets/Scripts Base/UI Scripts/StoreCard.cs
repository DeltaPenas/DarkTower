
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreCard : MonoBehaviour
{

    [Header("Informações")]
    public Image iconeItem;
    public TextMeshProUGUI tituloItem;
    public TextMeshProUGUI descriçãoItem;
    public TextMeshProUGUI valorItem;
    public TextMeshProUGUI tipo;
    public StorageManagerUI storageManagerUI;


    [Header("Item")]
    public StoreItemData itemArmazenado;

    public void Awake()
    {
        storageManagerUI = GetComponentInParent<StorageManagerUI>();
    }

    public void ChamarItem()
    {
        if(itemArmazenado != null)
        {
            storageManagerUI.ChamarStoreManager(itemArmazenado);
        }
        else
        {
            Debug.Log("Item armazenado não inicializado ou encontrado");
        }
    }

    public void ConfigurarItem(StoreItemData storeItemData)
    {
        itemArmazenado = storeItemData;
        storeItemData.cartaAlocada = this;
        iconeItem.sprite = storeItemData.itemData.icone;
        tituloItem.text = storeItemData.itemData.nome;
        descriçãoItem.text = storeItemData.itemData.descrição;
        valorItem.text = $"{storeItemData.preço}";

        if (storeItemData.tipoDoItem == StoreItemEnum.Amuleto)
        {
            tipo.text = "charm";
        }
        else
        {
            tipo.text = "consumable";
        }



    }


}
