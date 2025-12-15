using System.Collections.Generic;

namespace ZeldaGame
{
    public class Inventory
    {
        public enum ItemType { Sword, Bow, Bomb, Key, Heart, Rupee }

        private Dictionary<ItemType, int> _items = new Dictionary<ItemType, int>();
        public int MaxRupees { get; set; } = 999;
        public int MaxKeys { get; set; } = 9;

        public Inventory()
        {
            _items[ItemType.Sword] = 1;
            _items[ItemType.Bow] = 0;
            _items[ItemType.Bomb] = 0;
            _items[ItemType.Key] = 0;
            _items[ItemType.Heart] = 0;
            _items[ItemType.Rupee] = 50;
        }

        public void AddItem(ItemType item, int count = 1)
        {
            if (!_items.ContainsKey(item))
                _items[item] = 0;

            switch (item)
            {
                case ItemType.Rupee:
                    _items[item] = System.Math.Min(_items[item] + count, MaxRupees);
                    break;
                case ItemType.Key:
                    _items[item] = System.Math.Min(_items[item] + count, MaxKeys);
                    break;
                default:
                    _items[item] += count;
                    break;
            }
        }

        public void RemoveItem(ItemType item, int count = 1)
        {
            if (_items.ContainsKey(item))
            {
                _items[item] = System.Math.Max(_items[item] - count, 0);
            }
        }

        public int GetItemCount(ItemType item)
        {
            return _items.ContainsKey(item) ? _items[item] : 0;
        }

        public bool HasItem(ItemType item)
        {
            return GetItemCount(item) > 0;
        }
    }
}
