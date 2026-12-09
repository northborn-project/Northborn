using TheNorth.Items;
using TMPro;
using UnityEngine;

namespace TheNorth.UI
{
    public class SlotHUD : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _slotText;
        private ItemData _itemData;

        public ItemData ItemData => _itemData;  

        public void SetItem(ItemData itemData)
        {
            _slotText.gameObject.SetActive(true);
            _itemData = itemData;
            _slotText.text = itemData.Name;
        }

        public void DropItem()
        {
            _itemData = null;
            _slotText.gameObject.SetActive(false);
        }
    }
}
