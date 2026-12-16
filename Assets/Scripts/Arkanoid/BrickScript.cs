using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickScript : MonoBehaviour
{

    public int points, hitsToBreak;               //Выдаваемое кол-во очков при контакте с объектом и Количество ударов для ломания объекта
    public bool isBrickBroken;

    Animator brickAnim;

    void Start()
    {
        brickAnim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isBrickBroken == true) //Если в объект попали, и переменная hitsToBreak стала равна 0, то проигрывается анимация исчезновения объекта
        {
            brickAnim.SetBool("Break", true);
        }
    }
    public void BreakBrick()
    {
        hitsToBreak--; //Когда мяч попадает по объекту, у hitsToBreak значение уменьшается на 1
    }

    public void HideBrick()
    {
        this.gameObject.SetActive(false);
    }
}
