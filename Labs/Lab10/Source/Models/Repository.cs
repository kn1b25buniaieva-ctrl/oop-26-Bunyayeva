using System;
using System.Collections.Generic;

namespace AutoServiceApp
{
    public class Repository<T> where T : class
    {
        private readonly List<T> _items = new();

        public int Count => _items.Count;

        public void Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _items.Add(item);
        }

        public bool Remove(T item) => _items.Remove(item);

        public IReadOnlyList<T> GetAll() => _items;

        public IEnumerable<T> Find(Func<T, bool> predicate)
        {
            foreach (var item in _items)
            {
                if (predicate(item))
                    yield return item;
            }
        }
    }
}