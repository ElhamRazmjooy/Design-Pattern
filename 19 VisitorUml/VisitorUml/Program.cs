using VisitorUml.Visitors;

TaxiOrder taxiOrder = new();
FoodOrder foodOrder = new();

ConcreteElementA a1 = new("A1");
ConcreteElementA a2 = new("A2"); 
ConcreteElementA a3 = new("A3"); 
ConcreteElementA a4 = new("A4"); 

ConcreteElementB b1 = new(1);
ConcreteElementB b2 = new(2); 
ConcreteElementB b3 = new(3); 
ConcreteElementB b4 = new(4);

ObjectStructure objectStructure = new();
//objectStructure.Add(taxiOrder);
//objectStructure.Add(foodOrder);
objectStructure.Add(a1);
objectStructure.Add(b1);
objectStructure.Add(a2); 
objectStructure.Add(b2); 
objectStructure.Add(a3); 
objectStructure.Add(b3); 
objectStructure.Add(a4); 
objectStructure.Add(b4);

var visitor = new ConcreteVisitor();
objectStructure.Accept(visitor);

Console.ReadKey();