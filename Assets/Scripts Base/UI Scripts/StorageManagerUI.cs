using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class StorageManagerUI : MonoBehaviour
{

    [SerializeField] public GameObject storeCardPrefab;
    [SerializeField] public StoreManager storemanager;
    [SerializeField] public GameObject referenciaDeSpawn;
    [SerializeField] public GameObject referenciaBottons;
    [SerializeField] public EventUIManager eventUIManager;
    [SerializeField] public TextMeshProUGUI textMoedas;

    public bool lojaInicializada;


    public void Awake()
    {
        storemanager = FindAnyObjectByType<StoreManager>();
        eventUIManager = FindAnyObjectByType<EventUIManager>();


    }

    public void ChamarLoja()
    {
        eventUIManager.referenciaDeSpawn.SetActive(false);   



        if (!lojaInicializada)
        {
            referenciaDeSpawn.SetActive(true);
            referenciaBottons.SetActive(true);

            foreach (StoreItemData item in storemanager.itensCompraveis)
            {
                GameObject card = Instantiate(storeCardPrefab, referenciaDeSpawn.transform);
                StoreCard newCard = card.GetComponent<StoreCard>();
                newCard.ConfigurarItem(item);
            }

            lojaInicializada = true;
        }
        else
        {
            referenciaDeSpawn.SetActive(true);
            referenciaBottons.SetActive(true);
        }
        
    }
    public void FecharLoja()
    {

        referenciaDeSpawn.SetActive(false);
        referenciaBottons.SetActive(false);
        eventUIManager.referenciaDeSpawn.SetActive(true);
    }
    
    public void ChamarStoreManager(StoreItemData data)
    {
        storemanager.ExecutarCompra(data);
    }
    public void atualizarUI()
    {
        textMoedas.text = $"Coins: {RunManager.Instance.Dados.coins}";
    }





}