using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
                Library library = new Library();

                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine("=====> Member Management <=====");
                    Console.WriteLine("1. Register Member");
                    Console.WriteLine("2. Update Member");
                    Console.WriteLine("3. Delete Member");
                    Console.WriteLine("4. Display Members");
                    Console.WriteLine("5. Exit");

                    Console.Write("Choose: ");
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            library.RegisterMember();
                            break;

                        case 2:
                            library.UpdateMember();
                            break;

                        case 3:
                            library.DeleteMember();
                            break;

                        case 4:
                            library.DisplayMembers();
                            break;

                        case 5:
                            exit = true;
                            break;

                        default:
                            Console.WriteLine("Invalid Choice");
                            break;
                    }
                }
            }
        }
    }

