using System.Collections.Generic;
using UnityEngine;

public class StoreManager : MonoBehaviour
{
    [SerializeField] private BattleEventManager eventManager;


    private void Awake()
    {
        eventManager = GetComponent<BattleEventManager>();
    }



    public void ExecutarCompra(StoreItemData storeItem)
    {
        if (RunManager.Instance.Dados.coins < storeItem.preço)
        {
            Debug.Log("Dinheiro insuficiente");
            return;
        }

        switch (storeItem.tipoDoItem)
        {
            case StoreItemEnum.Consumivel:

                GetItem(storeItem);
                return;

            case StoreItemEnum.Amuleto:

                GetAmuleto();

                return;
        }

        RunManager.Instance.Dados.coins -= storeItem.preço;
   

    }


    public List<StoreItemData> GerarItensDaLoja()
    {
        List<StoreItemData> itens = new();


        return itens;


    }


    private void GetItem(StoreItemData newItem)
    {
        RunManager.Instance.Dados.inventarioSalvo.Add(newItem.itemData);

    }
    private void GetAmuleto()
    {
        //Futuro metodo pra pegar amuletos equipaveis nas unidades
    }
}
