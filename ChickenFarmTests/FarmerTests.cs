public class FarmerTest
{
    private Farmer farmer;
    private Farm farm;
    private Chicken ginger;
    private Chicken edwina;
    private Chicken bunty;

    public FarmerTest()
    {
        farmer = new Farmer("Helen");
        farm = new Farm("Tweedsdale");

        ginger = new Chicken("Ginger");
        ginger.LayEgg();
        ginger.LayEgg();

        edwina = new Chicken("Edwina");
        edwina.LayEgg();

        bunty = new Chicken("Bunty");
        bunty.LayEgg();
        bunty.LayEgg();
        bunty.LayEgg();

        farm.AddChicken(ginger);
        farm.AddChicken(edwina);
        farm.AddChicken(bunty);
    }

    [Fact]
    public void CollectedEggsStartAtZero()
    {
        Assert.Equal(0, farmer.CollectedEggs);
    }

    [Fact]
    public void FarmerCanCollectEggs()
    {
        farmer.CollectEggs(farm);
        Assert.Equal(6, farmer.CollectedEggs);
    }

    [Fact]
    public void CanAssignEggsForSale()
    {
        farmer.CollectEggs(farm);
        farmer.AssignEggsForSale(farm);
        Assert.Equal(4, farm.EggsForSale);
        Assert.Equal(2, farmer.CollectedEggs);
    }
}