public class FarmTest
{
    private Farm farm;
    private Chicken ginger;
    private Chicken edwina;
    private Chicken bunty;

    public FarmTest()
    {
        farm = new Farm("Tweedsdale");

        ginger = new Chicken("Ginger");
        edwina = new Chicken("Edwina");
        bunty = new Chicken("Bunty");

        farm.AddChicken(ginger);
        farm.AddChicken(edwina);
        farm.AddChicken(bunty);
    }

    [Fact]
    public void CanCountChickens()
    {
        Assert.Equal(3, farm.GetChickenCount());
    }

    [Fact]
    public void CanAddChickenToFarm()
    {
        Chicken mac = new Chicken("Mac");
        farm.AddChicken(mac);
        Assert.Equal(4, farm.GetChickenCount());
    }

    [Fact]
    public void CanRemoveChickenFromFarm()
    {
        bool removed = farm.RemoveChicken(edwina);
        Assert.True(removed);
        Assert.Equal(2, farm.GetChickenCount());
    }
}