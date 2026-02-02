namespace HTDarsi15;

public class Product
{
    public string Name{get;set;}=string.Empty;
    public double Price{get;set;}
    public int PCS{get;set;}
    public Product (string name, double price, int pcs)
    {
        Name=name;
        Price=price;
        PCS=pcs;
    }
    public void PrintProduct()
    {
        System.Console.WriteLine($"{Name}: price {Price}: {PCS} pcs");
    }
}
