namespace ChickenFarmTests;

public class ChickenTest
{
    [Fact]
    public void Constructor_ShouldInitialiseAllProperties()
    {
        Chicken ginger = new Chicken("Ginger");
        Assert.Equal("Ginger", ginger.Name);
        Assert.Equal(0, ginger.Eggs);
    }

    [Fact]
    public void ChickenCanLayEgg()
    {
        Chicken bunty = new Chicken("Bunty");
        bunty.LayEgg();
        bunty.LayEgg();
        Assert.Equal(2, bunty.Eggs);
    }

}
