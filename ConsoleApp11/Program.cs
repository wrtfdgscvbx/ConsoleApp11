
using System;
using System.Collections.Generic;

namespace ConsoleApp11
{
    
    public class MyHashTable<TKey, TValue>
    {
        private const int DefaultCapacity = 16;
        private LinkedList<KeyValuePair<TKey, TValue>>[] buckets;
        private int count;

        public MyHashTable(int capacity = DefaultCapacity)
        {
            buckets = new LinkedList<KeyValuePair<TKey, TValue>>[capacity];
        }

        
        private int GetBucketIndex(TKey key)
        {
            int hash = key.GetHashCode();
            return Math.Abs(hash) % buckets.Length;
        }

        
        public void Add(TKey key, TValue value)
        {
            int index = GetBucketIndex(key);
            if (buckets[index] == null)
                buckets[index] = new LinkedList<KeyValuePair<TKey, TValue>>();

            foreach (var pair in buckets[index])
            {
                if (pair.Key.Equals(key))
                    throw new ArgumentException("Ключ уже существует!");
            }

            buckets[index].AddLast(new KeyValuePair<TKey, TValue>(key, value));
            count++;
        }

        
        public TValue Get(TKey key)
        {
            int index = GetBucketIndex(key);
            var bucket = buckets[index];

            if (bucket != null)
            {
                foreach (var pair in bucket)
                {
                    if (pair.Key.Equals(key))
                        return pair.Value;
                }
            }

            throw new KeyNotFoundException("Ключ не найден!");
        }

        
        public void Set(TKey key, TValue value)
        {
            int index = GetBucketIndex(key);
            var bucket = buckets[index];

            if (bucket == null)
                throw new KeyNotFoundException("Ключ не найден!");

            var current = bucket.First;
            while (current != null)
            {
                if (current.Value.Key.Equals(key))
                {
                    current.Value = new KeyValuePair<TKey, TValue>(key, value);
                    return;
                }
                current = current.Next;
            }

            throw new KeyNotFoundException("Ключ не найден!");
        }

       
        public bool Remove(TKey key)
        {
            int index = GetBucketIndex(key);
            var bucket = buckets[index];

            if (bucket == null)
                return false;

            var current = bucket.First;
            while (current != null)
            {
                if (current.Value.Key.Equals(key))
                {
                    bucket.Remove(current);
                    count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        
        public bool ContainsKey(TKey key)
        {
            int index = GetBucketIndex(key);
            var bucket = buckets[index];
            if (bucket == null)
                return false;

            foreach (var pair in bucket)
            {
                if (pair.Key.Equals(key))
                    return true;
            }
            return false;
        }

        public int Count => count;
    }

    
    class Program
    {
        static void Main()
        {
            var table = new MyHashTable<string, int>();

            table.Add("apple", 3);
            table.Add("banana", 5);
            table.Add("orange", 2);

            Console.WriteLine($"apple -> {table.Get("apple")}");
            Console.WriteLine($"banana -> {table.Get("banana")}");

            table.Set("banana", 10);
            Console.WriteLine($"banana (новое значение) -> {table.Get("banana")}");

            table.Remove("orange");
            Console.
WriteLine($"Содержит ключ 'orange'? {table.ContainsKey("orange")}");

            Console.WriteLine($"Количество элементов: {table.Count}");
        }
    }
}