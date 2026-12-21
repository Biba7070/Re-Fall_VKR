using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerInventory : MonoBehaviour
{

    public int capNumber { get; private set; } //Только этот скрипт может устанавливать и менять значение
    public int livesNumber { get; private set; }
    public static int howManyLives;
    public static bool showTopUI;

    public UnityEvent<PlayerInventory> OnCapCollected;
    public UnityEvent<PlayerInventory> OnLiveCollected;

    public void Start()
    {
        livesNumber = 3;
        capNumber = 0;
        howManyLives = livesNumber;
    }
    void Update()
    {
       // Debug.Log(howManyLives);
    }

    public void capCollected()
    {
        capNumber++;
        OnCapCollected.Invoke(this);
        showTopUI = true;
    }

    public void liveCollected()
    {
        livesNumber++;
        OnLiveCollected.Invoke(this);
        showTopUI = true;
    }

    public void NewGame()
    {
        capNumber = 10;
        livesNumber = 3;
    }
}
