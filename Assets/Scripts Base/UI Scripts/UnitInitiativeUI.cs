
using System.Collections.Generic;

using UnityEngine;



public class UnitInitiativeUI : MonoBehaviour
{
    public GameObject icone;
    public List<UnitInitiativeIcon> icones = new List<UnitInitiativeIcon>();
    public InitiativeManager initiativeManager;


    private void Start()
    {
        initiativeManager = FindAnyObjectByType<InitiativeManager>();

        initiativeManager.OnTurnoIniciado += DestacarUnidade;
    }

    private void OnDestroy()
    {
        if (initiativeManager != null)
            initiativeManager.OnTurnoIniciado -= DestacarUnidade;
    }

    public void InicializarListaDaIniciativa(List<Unidade> listaDeUnidades)
    {
        
        foreach (Unidade unidade in listaDeUnidades)
        {
            GameObject iconeObj = Instantiate(icone, transform);
            UnitInitiativeIcon icon = iconeObj.GetComponent<UnitInitiativeIcon>();
            icon.SetUnitData(unidade);

            icones.Add(icon);

         

        }

       //DestacarUnidade(listaDeUnidades[0]);
    }
    public void DestacarUnidade(Unidade unidadeAtual)
    {
        foreach (UnitInitiativeIcon icon in icones)
        {
            if (icon.Unidade == unidadeAtual)
                icon.Destacar();
            else
                icon.RemoverDestaque();
        }
    }


    public void LimparListaDeIniciativa()
    {
        foreach (UnitInitiativeIcon icon in icones)
        {
            if (icon != null) Destroy(icon.gameObject);    
 
        }
        icones.Clear();
    }


}