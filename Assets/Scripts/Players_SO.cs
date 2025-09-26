using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(
    fileName = "PlayerData",
    menuName = "Game Data/PlayerData")]
public class Players_SO : ScriptableObject
{
    public string name;
    public int HP;
    public int Damage;
    public Sprite SpriteIcon;
}
