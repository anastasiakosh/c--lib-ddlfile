
namespace RingLibrary
{
    public interface IRing<T>
    {
        void Add(T item);
        T Read();         // зчитати поточний елемент
        T Remove();       // зчитати і вилучити елемент
        void Next();      // ++
        void Prev();      // --
        int Count { get; }
    }
}