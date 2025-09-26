using UnityEngine;
using UnityEngine.UI;

public class Players 
{
    public string Name;
    public int HP;
    public int Damage;
    public Sprite icon;
    public Players(Players_SO data)
    {
        Name = data.name;    
        HP =data.HP;
        Damage = data.Damage;
        icon = data.SpriteIcon;
    }
}
