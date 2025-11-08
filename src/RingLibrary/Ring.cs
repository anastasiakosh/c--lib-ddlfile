using System;
using System.Text;

namespace RingLibrary
{
    public class Ring<T> : IRing<T>
    {
        private RingItem<T>? current;
        private int count = 0;

        public int Count => count;

        public void Add(T item)
        {
            var node = new RingItem<T>(item);

            if (current == null)
            {
                node.Next = node;
                node.Prev = node;
                current = node;
            }
            else
            {
                node.Next = current.Next;
                node.Prev = current;
                current.Next!.Prev = node;
                current.Next = node;
            }

            count++;
        }

        public T Read()
        {
            if (current == null)
                throw new InvalidOperationException("Кільце порожнє");

            return current.Value;
        }

        public T Remove()
        {
            if (current == null)
                throw new InvalidOperationException("Кільце порожнє");

            var value = current.Value;

            if (current.Next == current) // единственный элемент
            {
                current = null;
            }
            else
            {
                current.Prev!.Next = current.Next;
                current.Next!.Prev = current.Prev;
                current = current.Next; // текущий становится следующим элементом
            }

            count--;
            return value;
        }

        public void Next() => current = current?.Next;
        public void Prev() => current = current?.Prev;

        public override string ToString()
        {
            if (current == null) return "[порожнє кільце]";

            var sb = new StringBuilder();
            var start = current;
            do
            {
                sb.Append($"{current.Value} ");
                current = current.Next;
            } while (current != start);

            return sb.ToString().Trim();
        }

        // --- Перевантаження операторів ---

        // Добавление элемента
        public static Ring<T> operator +(Ring<T> ring, T item)
        {
            ring.Add(item);
            return ring;
        }

        // Удаление текущего элемента
        public static Ring<T> operator -(Ring<T> ring)
        {
            if (ring.Count == 0)
                throw new InvalidOperationException("Cannot remove from empty ring.");

            ring.Remove();
            return ring;
        }

        // Для синтаксиса вида ring -= 0;
        public static Ring<T> operator -(Ring<T> ring, int unused)
        {
            return ring - (Ring<T>)null!; // просто вызывает основной оператор -, int игнорируется
        }

        // Сдвиг вперед
        public static Ring<T> operator ++(Ring<T> ring)
        {
            ring.Next();
            return ring;
        }

        // Сдвиг назад
        public static Ring<T> operator --(Ring<T> ring)
        {
            ring.Prev();
            return ring;
        }

        // Порівняння за кількістю елементів
        public static bool operator ==(Ring<T> a, Ring<T> b) => a.Count == b.Count;
        public static bool operator !=(Ring<T> a, Ring<T> b) => a.Count != b.Count;

        public override bool Equals(object? obj) => obj is Ring<T> r && this == r;
        public override int GetHashCode() => Count.GetHashCode();

        // Неявне приведення типів
        public static implicit operator int(Ring<T> ring) => ring.Count;
    }

    // Вспомогательный класс для узла кольца
    internal class RingItem<T>
    {
        public T Value;
        public RingItem<T>? Next;
        public RingItem<T>? Prev;

        public RingItem(T value)
        {
            Value = value;
        }
    }
}
