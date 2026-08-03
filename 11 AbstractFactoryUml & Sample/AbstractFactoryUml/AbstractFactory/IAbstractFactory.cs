using AbstractFactoryUml.Services.Product1;
using AbstractFactoryUml.Services.ProductB;

namespace AbstractFactoryUml.AbstractFactory
{
    public interface IAbstractFactory
    {
        IAbstractProductA CreateProductA();
        IAbstractProductB CreateProductB();
    }
}
