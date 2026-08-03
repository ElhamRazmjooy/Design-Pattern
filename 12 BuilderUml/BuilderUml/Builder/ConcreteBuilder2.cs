using BuilderUml.Classes;

namespace BuilderUml.Builder
{
    public class ConcreteBuilder2 : Builder
    {
        public override void BuildPart1() => product.Part1 = "x Part1 x";
        public override void BuildPart2() => product.Part2 = "x Part2 x";
        public override Product GetResult()
        {
            product.Name = "Product 2";
            Console.WriteLine($"{product.Name} Created...");
            return base.GetResult();
        }
    }
}
