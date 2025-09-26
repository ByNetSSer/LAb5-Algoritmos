using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Name = null;
    [SerializeField] private TextMeshProUGUI HP;
    [SerializeField] private TextMeshProUGUI Damage;
    [SerializeField] private Image Icon;
    [SerializeField] private Players_SO[] PlayersData ; //propenso a fallar x,d
    public  CustomDoubleCircularLinkedList Personajes;
    void Start()
    {
        Personajes = new CustomDoubleCircularLinkedList(Name,HP,Damage,Icon);
        // Estudiantes.Add("Villena");
        Personajes.Add(new Players(PlayersData[0]));
        Personajes.Add(new Players(PlayersData[1]));
        Personajes.Add(new Players(PlayersData[2]));
        Personajes.Add(new Players(PlayersData[3]));
        Personajes.Add(new Players(PlayersData[4]));
        Personajes.AsignData(Personajes.Actual.Value);
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Next();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Previous();
        }
    }
    public void Next()
    {
        Personajes.ReadNext();
    }
    public void Previous()
    {
        Personajes.ReadPrev();
    }
   
}

