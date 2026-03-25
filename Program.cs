using ShopEasy.Data;
using ShopEasy.Menu;
class Program
{
    static void Main()
    {
        AppDbContext context = new AppDbContext();
        //DbSeeder.Seed(context);

        MainMenu.Menu(context);
   
    }
}
