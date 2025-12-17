public class Farmer
{
    public string Name { get; set; }
    public int CollectedEggs { get; set; }

    public Farmer(string nameData)
    {
        Name = nameData;
        CollectedEggs = 0;
    }

    public void CollectEggs(Farm farm)
        // loop through the chickens on the farm
        // count the number of eggs available
        // Add those eggs to the CollectedEggs
        // set all chicken eggs to zero
    {
        int totalEggs = 0;
        foreach (Chicken bird in farm.Chickens)
        {
            totalEggs = totalEggs + bird.Eggs;
            bird.Eggs = 0;
        }
        CollectedEggs = totalEggs;
    }

    public void AssignEggsForSale(Farm farm)
    {
        farm.EggsForSale = CollectedEggs - 2;
        CollectedEggs = 2;
    }


}