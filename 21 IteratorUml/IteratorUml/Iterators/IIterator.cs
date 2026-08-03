namespace IteratorUml.Iterators
{
    public interface IIterator
    {
        object First();
        object Next();
        bool IsDone();
        object CurrentItem();
    }
    public abstract class Aggregate
    {
        public abstract IIterator CreateIterator();
    }
    public class ConcreteAggregate : Aggregate
    {
        List<object> items = [];
        public override IIterator CreateIterator() => new ConcreteIterator(this);
        public int Count => items.Count; 
        public object this[int index]
        {
            get => items[index];
            set => items.Insert(index, value);
        }
    }
    public class ConcreteIterator : IIterator
    {
        ConcreteAggregate aggregate;
        int current = 0;
        public ConcreteIterator(ConcreteAggregate aggregate) => this.aggregate=aggregate;

        public object CurrentItem() => aggregate[current];

        public object First() => aggregate[0];

        public bool IsDone() => current >= aggregate.Count;

        public object Next() => current >= aggregate.Count-1 ? null : aggregate[current++];
    }
}
