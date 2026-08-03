using AbstractFactoryUml.Services.Product1;
using AbstractFactoryUml.Services.ProductB;

namespace AbstractFactoryUml.AbstractFactory
{
    public class ConcreteFactory2 : IAbstractFactory
    {
        public IAbstractProductA CreateProductA() => new ProductA2();

        public IAbstractProductB CreateProductB() => new ProductB2();
    }
}
