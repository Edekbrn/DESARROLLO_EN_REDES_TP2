using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoUIHandler : MonoBehaviour
{
    public static AmmoUIHandler Instance { get; private set; }

    [SerializeField] private AmmoUI _AmmoUIPrefab;
    
    private List<AmmoUI> _AllUis;
    
    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _AllUis = new List<AmmoUI>();
    }


    public AmmoUI CreateNewAmmoItem(PlayerWeaponControl owner)
    {
        //1- Se le cree un Nickname Item
        var newNickname = Instantiate(_AmmoUIPrefab, transform)
                            .Initialize(owner.transform);

        //2- Se agregue a la lista
        _AllUis.Add(newNickname);

        //3- Suscribirse al evento de muerte del jugador para que cuando se ejecute, se destruya el nickname que le pertenece y se lo saque de la lista
        owner.OnDespawn += () =>
        {
            //Destroy(newNickname.gameObject);
            _AllUis.Remove(newNickname);
        };

        //4- Devolver el nickname creado
        return newNickname;
    }

    //En un tipo de Update ejecutar el metodo de cada nickname para que se posicionen en base a su jugador
    private void LateUpdate()
    {
        foreach (var nicknameItem in _AllUis)
        {
            nicknameItem.UpdatePosition();
        }
    }
}
