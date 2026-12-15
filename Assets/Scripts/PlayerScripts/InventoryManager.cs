using UnityEngine;

class InventoryManager : MonoBehaviour
{
    [SerializeField] InputHandler _inputHandler;
    [SerializeField] GameObject BrevMeny;
    PlayerInput _input;
    bool _activeMenu = false;

    void Update()
    {
        _input = _inputHandler.GetPlayerInput();

        //starta meny för att den inte finns
        if (_input.InventoryButtonPressed && !_activeMenu)
        {
            _activeMenu = true;
            BrevMeny.SetActive(true);
            TimeManager.Paused = true;


        }
        else if (_input.InventoryButtonPressed && _activeMenu)
        {
            _activeMenu = false;
            BrevMeny.SetActive(false);
            TimeManager.Paused = false;
        }
    }
}