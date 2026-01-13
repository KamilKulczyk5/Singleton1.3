

public class Director
{
    public Pizza ConstructPizza(IBuilder builder)
    {
        // przykładowy wariant (możesz zmienić składniki)
        return builder
            .SetCiasto("cienkie")
            .SetSer("mozzarella")
            .SetWedliny("pepperoni")
            .SetWarzywa("papryka, cebula")
            .SetPrzyprawy("oregano")
            .Build();
    }

    // (opcjonalnie) inne warianty
    public Pizza ConstructMargherita(IBuilder builder)
    {
        return builder
            .SetCiasto("cienkie")
            .SetSer("mozzarella")
            .SetWarzywa("pomidory")
            .SetPrzyprawy("bazylia")
            .Build();
    }
}
