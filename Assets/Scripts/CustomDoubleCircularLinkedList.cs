using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class CustomDoubleCircularLinkedList : DoubleCircularLinkedList<Players>
{
    public TextMeshProUGUI TextName;
    public TextMeshProUGUI TextHP;
    public TextMeshProUGUI TextDamage;
    public Image Icon;
    private Node<Players> actual;
    public CustomDoubleCircularLinkedList(TextMeshProUGUI text, TextMeshProUGUI hp, TextMeshProUGUI damage, Image icon)
    {
        TextName = text;
        TextHP = hp;
        TextDamage = damage;
         Icon = icon;
    }
    public void ReadNext()
    {
        actual = actual.Next;
        AsignData(Actual.Value);
    }
    public void ReadPrev()
    {
       actual =actual.Prev;
        AsignData(Actual.Value);
    }

    public void AsignData(Players playertoshow)
    {
        TextName.text = playertoshow.Name;
        TextHP.text = "Vida : "+playertoshow.HP.ToString();
        TextDamage.text ="Daño : "+ playertoshow.Damage.ToString();
        Icon.sprite = playertoshow.icon;

    }
    public override void Add(Players value)
    {
        Node<Players> temp = new(value);
        count++;

        if (head == null)
        {
            head = temp;
            tail = temp;
            head.SetNext(tail);
            tail.SetPrev(head);
            setActual(head);
        }
        else
        {
            temp.SetNext(head);
            temp.SetPrev(tail);
            head.SetPrev(temp);
            tail.SetNext(temp);
            head = temp;
        }

    }
    public void setActual(Node<Players> value)
    {
        actual = value;
    }
    public Node<Players> Actual => actual;
}
