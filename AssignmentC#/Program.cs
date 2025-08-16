public class Program
{
    private static void Main(string[] args)
    {
        //Create a player class with properties for name(string), age(int), and score(int).
        //Method: Displayinfo() shows the players  name, age, and score.
        //2nd Method: LevelUp() increases the score by 10 and displays a message.
        Console.WriteLine("Hello, World!");
        Player player = new Player();
        player.DisplayInfo();
        player.LevelUp();
    }
    class Player
    {
        //Properties
        string Name = "Taiwo Blessing";
        int Age = 25;
        int Score = 0;

        //Method to display player information
        public void DisplayInfo()
        {
            Console.WriteLine("Name: " + Name, "Age: " + Age, "Score: " + Score);
            //Console.WriteLine($"Name: {Name}, Age: {Age}, Score: {Score}");
        }

        //Method to level up the player
        public void LevelUp()
        {
            Score += 10;
            Console.WriteLine(Name + " leveled up! New score:" + Score);
        }
    }
}