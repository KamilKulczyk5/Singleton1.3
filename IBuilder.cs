

public interface IBuilder
{
    IBuilder SetCiasto(string ciasto);
    IBuilder SetWedliny(string wedliny);
    IBuilder SetSer(string ser);
    IBuilder SetWarzywa(string warzywa);
    IBuilder SetPrzyprawy(string przyprawy);

    Pizza Build();
}
