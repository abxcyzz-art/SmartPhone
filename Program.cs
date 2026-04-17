
ISmartphone phoneAbex = new Samsung();
Fotographer fotographer = new Fotographer();
fotographer.Kerja(phoneAbex);

phoneAbex = new IPhone();
fotographer.Kerja(phoneAbex);

interface ISmartphone
{
    public void AmbilFoto();
}
class IPhone : ISmartphone
{
    public void AmbilFoto()
    {
     Console.WriteLine("mengaktifkan sensor kamera premium..*cekrekk*");
    }
}
class Samsung : ISmartphone
{
    public void AmbilFoto()
    {
        Console.WriteLine("mengaktifkan fitur filter aseli..*cekrek*");
    }
}
class Fotographer
{
    public void Kerja (ISmartphone phone)
    {
       phone .AmbilFoto();
    }
}