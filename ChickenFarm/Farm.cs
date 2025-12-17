public class Farm
{
    public string Name { get; set;}
    public List<Chicken> Chickens { get; private set; }
    public int EggsForSale { get; set; }

    public Farm(string nameData)
    {
        Name = nameData;
        Chickens = new List<Chicken>();
        EggsForSale = 0;
    }

    public int GetChickenCount()
    {
        return Chickens.Count;
    }

    public void AddChicken(Chicken newChicken)
    {
        Chickens.Add(newChicken);
    }

    public bool RemoveChicken(Chicken chicken)
    {
        return Chickens.Remove(chicken);
    }
