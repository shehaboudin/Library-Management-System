using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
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
                     
            //*********************************************************
            Book books = new Book();
            // Adding Books
            Book b1 = new Book(1, "C# Fundemintals", "Anders Helsberg", "Programming", "789456", 2000, 10);
            books.AddBook(b1);
            Book b2 = new Book(2, "JavaScript Basics", "Brendan Eich", "Programming", "321654", 1995, 7);
            books.AddBook(b2);
            Book b3 = new Book(3, "C++", "Bjarne Stroustrup", "Programming", "741852", 1979, 5);
            books.AddBook(b3);
            //Display all books
            Console.WriteLine("Displaying all books \n--------------------------------------");
            books.DisplayAllBooks();
            // Update Book
            Console.WriteLine("Updating a book...\n");
            b1.UpdateInfo("C#", "Anders", "Back-End", 6);
            b1.DisplayInfo();
            Console.WriteLine("Book Updated Successfully! \n --------------------------------------");
            //Searching 
            Console.WriteLine("Searching for your book...");
            var result = books.SearchBooks("cooking");
            Console.WriteLine("\n");
            var result1 = books.SearchBooks("Programming");
            foreach (Book book in result1)
            {
                book.DisplayBookInfo();
            }
            //Deleting 
            books.DeleteBook(2);
            books.DisplayAllBooks();
            //Sorting


            //*****************************************************************************************************
        }
    }
}


