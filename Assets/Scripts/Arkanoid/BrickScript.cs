using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickScript : MonoBehaviour
{

    public int points, hitsToBreak;               //Выдаваемое кол-во очков при контакте с объектом и Количество ударов для ломания объекта
    public bool isBrickBroken;

    AudioManager am;

    void Awake()
    {
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isBrickBroken == true) //Если в объект попали, и переменная hitsToBreak стала равна 0, то проигрывается анимация исчезновения объекта
        {
            this.gameObject.SetActive(false);
            am.PlaySFX(am.arkanoidBrickBreaking);
        }
    }
    public void BreakBrick()
    {
        hitsToBreak--; //Когда мяч попадает по объекту, у hitsToBreak значение уменьшается на 1
        am.PlaySFX(am.arkanoidBrickBreaking);
    }
}
