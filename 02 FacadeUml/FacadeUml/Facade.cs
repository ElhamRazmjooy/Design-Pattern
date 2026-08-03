using FacadeUml.SubSys1;
using FacadeUml.SubSys2;
using FacadeUml.SubSys3;

namespace FacadeUml
{
    public class Facade
    {
        public void doSomething()
        {
            new Class1().Action1();
            new Class2().Action2(); 
            new Class3().Action3();
            new Class1().Finish();
        }
    }
}
