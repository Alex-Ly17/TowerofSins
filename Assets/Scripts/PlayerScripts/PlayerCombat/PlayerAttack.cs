using UnityEngine;

[CreateAssetMenu(fileName = "PlayerAttack", menuName = "Scriptable Objects/PlayerAttack")]
public class PlayerAttack : ScriptableObject
{
    [Header("Attack Info")]
    public AnimatorOverrideController animatorOV;
    public float damage;
}
