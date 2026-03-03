using UnityEditor.EditorTools;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerupData", menuName = "ScriptableObjects/PowerupData", order = 1)]
public abstract class PowerupData : ScriptableObject
{
    public string powerupName;
    public PowerupCategory powerupCategory;
    public Sprite sprite;
    public Color tint = Color.white;
    public float duration;

    public abstract void Apply(int playerIndex, GameContext ctx);
    public abstract void Remove(int playerIndex, GameContext ctx);
}
