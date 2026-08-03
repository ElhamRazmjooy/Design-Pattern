using IteratorUml.Iterators;

ConcreteAggregate myList = new();
myList[0] = "item 1";
myList[1] = "item 2";
myList[2] = "item 3";
myList[3] = "item 4";
myList[4] = "item 5";

IIterator iterator = myList.CreateIterator();
object item = iterator.First();
while (item  != null)
{
    Console.WriteLine($"Find item: {item}");
    item = iterator.Next();
}
Console.Read();