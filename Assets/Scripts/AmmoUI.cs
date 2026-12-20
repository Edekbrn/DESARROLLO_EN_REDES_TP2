using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private Transform _owner;

    private const float Y_OFFSET = 2.5f;

    [SerializeField] private TextMeshProUGUI _MyText;

    [SerializeField] private GameObject[] _MyGrenades;
    [SerializeField] private string _UnlimitedAmmoText;

    private float _CurrentIndex = 2;
    
    public AmmoUI Initialize(Transform owner)
    {
        _owner = owner;

        //_MyText = GetComponent<TextMeshProUGUI>();

        return this;
    }

    public void UpdateText(string newString)
    {
        _MyText.text = newString;
    }
    public void SetGranades(int amount)
    {
        for (int i = 0; i < _MyGrenades.Length; i++)
            _MyGrenades[i].SetActive(i < amount);
    }

    public void SetAmmoText(int CurrentAmmount, int MaxAmmount, bool isInfinite = false)
    {
        if(isInfinite)
        {
            _MyText.text = _UnlimitedAmmoText;
            return;
        }

        _MyText.text = CurrentAmmount + "/" + MaxAmmount;
    }

/*
    public void ActivateUIGranade(int NumberToActivate)
    {
        if(NumberToActivate < 0) return;


        if(_CurrentIndex + NumberToActivate > 2) _CurrentIndex = 2;
        else _CurrentIndex += NumberToActivate;

        for(int i = 0; i > _MyGrenades.Length; i++)
        {
            if(_MyGrenades[i].activeSelf) continue;
            _MyGrenades[i].SetActive(true);
            
            NumberToActivate--;
            if(NumberToActivate <= 0) break;
        }

        
    }

    public void SubstractUIGranades(int NumberToSubstract)
    {
        if(NumberToSubstract < 0) return;

        if(_CurrentIndex - NumberToSubstract < 0) _CurrentIndex = 0;
        else _CurrentIndex -= NumberToSubstract;

        for(int i = 2; i >= 0; i--)
        {
            if(!_MyGrenades[i].activeSelf) continue;
            _MyGrenades[i].SetActive(false);
            Debug.Log(i + "Here");
            
            NumberToSubstract--;
            if(NumberToSubstract <= 0) break;
        }

    }
    */
    
    public void UpdatePosition()
    {
        Debug.Log("UPPD");
        transform.position = _owner.position + Vector3.up * Y_OFFSET;
    }
}
