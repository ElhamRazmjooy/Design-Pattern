using BuilderUml.Classes;

namespace BuilderUml.Builder
{
    public abstract class Builder
    {
        protected Product product;
        public Builder() => product = new Product();
        public virtual Product GetResult() => product;
        public abstract void BuildPart1();
        public abstract void BuildPart2();
    }
}
