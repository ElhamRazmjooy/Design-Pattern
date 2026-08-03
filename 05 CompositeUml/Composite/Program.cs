using CompositeUml.CompositeClass;

Component component = new Composite("Root Item", new Component[]
{
    new Leaf("Leaf 1"),
    new Composite("Composite 1", new Component[]
    {
        new Leaf("Leaf 1-1"),
        new Composite("Composite 1-1", new Component[]
        {
             new Leaf("Leaf 1-1-1"),

        }),
    }),
    new Leaf("Leaf 2"),
    new Leaf("Leaf 3")
});
component.Display(1);

Console.ReadLine();