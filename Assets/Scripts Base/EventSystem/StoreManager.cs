using System.Collections.Generic;
using UnityEngine;

public class StoreManager : MonoBehaviour
{
    [SerializeField] private BattleEventManager eventManager;
    [SerializeField] public List<StoreItemData> itensCompraveis; 
    [SerializeField] private int tamanhoDaLoja = 5;
    [SerializeField] private StorageManagerUI storegeManagerUI;


    private void Awake()
    {
        eventManager = GetComponent<BattleEventManager>();
        storegeManagerUI = FindAnyObjectByType<StorageManagerUI>();

        foreach (StoreItemData item in GerarItensDaLoja())
        {
            Debug.Log(item.itemData.nome);
        }
        
    }

    public void ChamarLoja()
    {
        if(storegeManagerUI == null)
        {
            storegeManagerUI = FindAnyObjectByType<StorageManagerUI>();
            storegeManagerUI.ChamarLoja();
        }
        storegeManagerUI.ChamarLoja();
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
                RunManager.Instance.Dados.coins -= storeItem.preço;
                storegeManagerUI.atualizarUI();
                Destroy(storeItem.cartaAlocada.gameObject);
                return;

            case StoreItemEnum.Amuleto:

                GetAmuleto();
                RunManager.Instance.Dados.coins -= storeItem.preço;
                Destroy(storeItem.cartaAlocada.gameObject);
                storegeManagerUI.atualizarUI();

                return;
        }

        



    }


    public List<StoreItemData> GerarItensDaLoja()
    {
        List<StoreItemData> itens = new();
        int i = 1;

        //usei o while pra garantir que todos os itens não venham repetidos, junto com o continue.
        //ou seja, esse while roda mais que o tamanho da lista de itens Compraveis.

        while(i <= tamanhoDaLoja)
        {
            int index = UnityEngine.Random.Range(0, itensCompraveis.Count);

            if (itens.Contains(itensCompraveis[index])) continue;

            itens.Add(itensCompraveis[index]);

            i++;
        }

        
        return itens;

    }


    private void GetItem(StoreItemData newItem)
    {
        //RunManager.Instance.Dados.inventarioSalvo.Add(newItem.itemData);
        RunManager.Instance.Dados.Inventario.Adicionar(newItem.itemData, 1);

    }
    private void GetAmuleto()
    {
        //Futuro metodo pra pegar amuletos equipaveis nas unidades
    }
}
