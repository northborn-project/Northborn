using UnityEngine;

namespace TheNorth.GameEntities
{
    public class NPC : Character
    {
        [Header("NPC Settings")]
        [SerializeField] private AttitudeToFactionData _relationship;
    }
}
