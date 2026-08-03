using AbstractFactoryUml.Services.Product1;
using AbstractFactoryUml.Services.ProductB;

namespace AbstractFactoryUml.AbstractFactory
{
    public class ConcreteFactory1 : IAbstractFactory
    {
        public IAbstractProductA CreateProductA() => new ProductA1();

        public IAbstractProductB CreateProductB() => new ProductB1();
    }
}
