using System.Linq.Expressions;

namespace ThePotionMastersOfPattren;

/*• All potions start as water.
• Adding stardust to water turns it into an elixir.
• Adding snake venom to an elixir turns it into a poison potion.
• Adding dragon breath to an elixir turns it into a flying potion.
• Adding shadow glass to an elixir turns it into an invisibility potion.
• Adding an eyeshine gem to an elixir turns it into a night sight potion.
• Adding shadow glass to a night sight potion turns it into a cloudy brew.
• Adding an eyeshine gem to an invisibility potion turns it into a cloudy brew.
• Adding stardust to a cloudy brew turns it into a wraith potion.
• Anything else results in a ruined potion.

Objectives:
• Create enumerations for the potion and ingredient types.
• Tell the user what type of potion they currently have and what ingredient choices are available.
• Allow them to enter an ingredient choice. Use a pattern to turn the user’s response into an
ingredient.
• Change the current potion type according to the rules above using a pattern.
• Allow them to choose whether to complete the potion or continue before adding an ingredient. If
the user decides to complete the potion, end the program.
• When the user creates a ruined potion, tell them and start over with water.*/

class Program
{
    static void Main(string[] args)
    {
        PotionType currentPotion = PotionType.Water;
        int userSelection;

        do
        {
            Console.Clear();
            Console.WriteLine($"Your potion type is: {currentPotion}\n\nAdd one of the following ingredients:");

            int count = 0;
            foreach (Ingredients ingredient in Enum.GetValues(typeof(Ingredients)))
            {
                Console.WriteLine($"{count++}: {ingredient.ToString()}");
            }

            Console.Write("Your choice: ");
            int.TryParse(Console.ReadLine(), out userSelection);
            if (userSelection == 5) break;

            currentPotion = (currentPotion, (Ingredients)userSelection) switch
            {
                (PotionType.Water, Ingredients.Stardust) => PotionType.Elixir,
                (PotionType.Elixir, Ingredients.SnakeVenom) => PotionType.Poison,
                (PotionType.Elixir, Ingredients.DragonBreath) => PotionType.Flying,
                (PotionType.Elixir, Ingredients.ShadowGlass) => PotionType.Invisibility,
                (PotionType.Elixir, Ingredients.EyeshineGem) => PotionType.NightSight,
                (PotionType.NightSight, Ingredients.ShadowGlass) => PotionType.CloudyBrew,
                (PotionType.Invisibility, Ingredients.EyeshineGem) => PotionType.CloudyBrew,
                (PotionType.CloudyBrew, Ingredients.Stardust) => PotionType.Wraith,
                _ => PotionType.Ruined
            };

            if (currentPotion == PotionType.Ruined)
            {
                Console.Write("\nThe potion has been Ruined!\nPress any key to continue: ");
                Console.ReadKey();
                currentPotion = PotionType.Water;
            }

        } while (true);
    }
}

enum PotionType
{
    Water,
    Elixir,
    Poison,
    Flying,
    Invisibility,
    NightSight,
    CloudyBrew,
    Wraith,
    Ruined
}

enum Ingredients
{
    Stardust,
    SnakeVenom,
    DragonBreath,
    ShadowGlass,
    EyeshineGem
}