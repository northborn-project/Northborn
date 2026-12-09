using UnityEngine;

namespace TheNorth.Items
{
    [CreateAssetMenu(fileName = "NewWeapon", menuName = "The North/Inventory/Weapon Data", order = 1)]
    public class WeaponData : ItemData
    {
        [Header("Weapon Data")]
        [SerializeField] protected int _damage;
        [SerializeField] protected float _delay;
        [SerializeField] protected float _distance;
        [SerializeField] protected float _speed;
        [SerializeField] protected LayerMask _layer;
        [SerializeField] protected GameObject _hitEffect;
        [SerializeField] protected AudioClip _hit;
        [SerializeField] protected AudioClip _swing;
        [SerializeField] protected bool _isRanged;
        [Header("Cone Attack Settings")]
        [SerializeField, Range(0f, 90f)] protected float _coneAngle = 60f;           // градусов
        [SerializeField, Min(0)] protected int _additionalRays = 16;                 // 0 = только центральный луч


        public int Damage => _damage;
        public float Delay => _delay;
        public float Distance => _distance;
        public float Speed => _speed;
        public LayerMask Layer => _layer;
        public GameObject HitEffect => _hitEffect;
        public AudioClip Hit => _hit;
        public AudioClip Swing => _swing;
        public float ConeAngle => _coneAngle;
        public int AdditionalRays => _additionalRays;
        public bool IsRanged => _isRanged;

        protected override void Reset()
        {
            _idName = "item_weapon_";
        }
    }
}
