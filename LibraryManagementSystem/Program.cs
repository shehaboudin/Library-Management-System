using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class Library
    {
        static void Main(string[] args)
        {
            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Library library = new Library();

            //bool exit = false;

            //while (!exit)
            //{
            //    Console.WriteLine("=====> Member Management <=====");
            //    Console.WriteLine("1. Register Member");
            //    Console.WriteLine("2. Update Member");
            //    Console.WriteLine("3. Delete Member");
            //    Console.WriteLine("4. Display Members");
            //    Console.WriteLine("5. Exit");

            //    Console.Write("Choose: ");

            //    int choice = int.Parse(Console.ReadLine());

            //    switch (choice)
            //    {
            //        case 1:
            //            library.RegisterMember();
            //            break;

            //        case 2:
            //            library.UpdateMember();
            //            break;

            //        case 3:
            //            library.DeleteMember();
            //            break;

            //        case 4:
            //            library.DisplayMembers();
            //            break;

            //        case 5:
            //            exit = true;
            //            break;

            //        default:
            //            Console.WriteLine("Invalid Choice");
            //            break;
            //    }
            //}

                        Console.WriteLine(" Borrow& Return ");

                        library Library = new library();
                       

                        while (true)
                        {
                            Console.WriteLine("1. Borrow Book");
                            Console.WriteLine("2. Return Book");
                            Console.WriteLine("3. View Borrow Records");
                            Console.WriteLine("4. Exit");

                            int choice = int.Parse(Console.ReadLine());

                            switch (choice)
                            {
                                case 1:
                                    Library.BorrowBook();
                                    break;

                                case 2:
                                    Library.ReturnBook();
                                    break;

                                case 3:
                                    Library.ViewBorrowRecords();
                                    break;

                                case 4:
                                    return;

                                default:
                                    Console.WriteLine("Invalid choice.");
                                    break;
                            }
                        }
                }
            }
        }
    


