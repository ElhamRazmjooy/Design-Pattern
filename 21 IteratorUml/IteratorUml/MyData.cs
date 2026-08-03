using System.Collections;

namespace IteratorUml
{
    public class MyData
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }
    public class MyDataCollection : IEnumerable<MyData>
    {
        private List<MyData> myDatas;

        public MyDataCollection(List<MyData> myDatas) => this.myDatas=myDatas;

        public IEnumerator<MyData> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
