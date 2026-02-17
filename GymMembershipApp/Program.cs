namespace GymMembershipApp
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Welcome to the Gym Membership Registration\n");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your age: ");
            string age = Console.ReadLine();

            Console.Write("Enter membership type (Monthly / Yearly): ");
            string type = Console.ReadLine();

            Console.Write("Enter start date (e.g. 01/03/2026): ");
            string date = Console.ReadLine();

            Console.WriteLine($"\n===== GYM MEMBERSHIP CARD =====");
            Console.WriteLine($"Name: {name}");

            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Membership Type: {type}");
            Console.WriteLine($"Start Date: {date}");
            Console.WriteLine($"===============================");

            Console.WriteLine($"\nWelcome {name}! Your {type} membership starts on {date}.");
        }
    }
}
