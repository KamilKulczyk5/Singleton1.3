

public class PizzaBuilder : IBuilder
{
    private readonly Pizza pizza = new Pizza();

    public IBuilder SetCiasto(string ciasto)
    {
        pizza.Ciasto = ciasto;
        return this;
    }

    public IBuilder SetWedliny(string wedliny)
    {
        pizza.Wedliny = wedliny;
        return this;
    }

    public IBuilder SetSer(string ser)
    {
        pizza.Ser = ser;
        return this;
    }

    public IBuilder SetWarzywa(string warzywa)
    {
        pizza.Warzywa = warzywa;
        return this;
    }

    public IBuilder SetPrzyprawy(string przyprawy)
    {
        pizza.Przyprawy = przyprawy;
        return this;
    }

    public Pizza Build()
    {
        return pizza;
    }
}
