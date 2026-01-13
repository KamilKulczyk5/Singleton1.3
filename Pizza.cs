using System;

public class Pizza
{
    public string Ciasto { get; set; }
    public string Wedliny { get; set; }
    public string Ser { get; set; }
    public string Warzywa { get; set; }
    public string Przyprawy { get; set; }

    public override string ToString()
    {
        return $"Pizza:\n" +
               $"- ciasto: {Ciasto}\n" +
               $"- wędliny: {Wedliny}\n" +
               $"- ser: {Ser}\n" +
               $"- warzywa: {Warzywa}\n" +
               $"- przyprawy: {Przyprawy}";
    }
}
