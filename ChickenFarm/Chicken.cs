public class ChickenFarm
{
    public string Name {get; set;}
    public int Eggs {get; set;}

    public Chicken(string nameData)
    {
        Name = nameData;
        Eggs = 0;
    }

    public void LayEgg()
    {
        Eggs++;
    }

    
}

