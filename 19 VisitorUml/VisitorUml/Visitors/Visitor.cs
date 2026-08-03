namespace VisitorUml.Visitors
{
    //public abstract class Visitor
    //{
    //    public abstract void VisitConcreteElementA(ConcreteElementA element);
    //    public abstract void VisitConcreteElementB(ConcreteElementB element);
    //    public abstract void VisitTaxiOrder(TaxiOrder taxiOrder);
    //    public abstract void VisitFoodOrder(FoodOrder foodOrder);
    //}
    public abstract class Element
    {
        public abstract void Accept(ConcreteVisitorA visitor);
    }
    public class ConcreteElementA : Element
    {
        public string Name { get; private set; }
        public ConcreteElementA(string name) => Name=name;
        public override void Accept(ConcreteVisitorA visitor) => visitor.Visit(this);
    }
    public class ConcreteElementB : Element
    {
        public int OrderId { get; private set; }
        public ConcreteElementB(int orderId) => OrderId = orderId;

        public override void Accept(ConcreteVisitorA visitor) => visitor.Visit(this);
    }
    public class ConcreteVisitorA /*: Visitor*/
    {
        public void Visit(ConcreteElementA element) => Console.WriteLine($"Type: {element.GetType().Name} | Name: {element.Name} | Visitor: {this.GetType().Name}");
        public void Visit(ConcreteElementB element) => Console.WriteLine($"Type: {element.GetType().Name} | OrderId: {element.OrderId} | Visitor: {this.GetType().Name}");
        public void Visit(FoodOrder foodOrder) => Console.WriteLine($"Type: {foodOrder.GetType().Name} | Visitor: {GetType().Name}");
        public void Visit(TaxiOrder taxiOrder) => Console.WriteLine($"Type: {taxiOrder.GetType().Name} | Visitor: {this.GetType().Name}");
    }
    public class ObjectStructure
    {
        private List<Element> elements = [];
        public void Add(Element element) => elements.Add(element);
        public void Remove(Element element) => elements.Remove(element);
        public void Accept(ConcreteVisitorA visitor)
        {
            foreach (var item in elements)
            {
                item.Accept(visitor);
            }
        }
    }
    public class TaxiOrder : Element
    {
        public override void Accept(ConcreteVisitorA visitor) => visitor.Visit(this);
    }
    public class FoodOrder : Element
    {
        public override void Accept(ConcreteVisitorA visitor) => visitor.Visit(this);
    }
}
