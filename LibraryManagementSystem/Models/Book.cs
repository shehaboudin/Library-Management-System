using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LibraryManagementSystem.Models
{
<<<<<<< HEAD
    public interface ISearchable
=======
    public class Book
>>>>>>> 1f202e1644cd52563eea152cf798f68abf160040
    {
        bool IsSearchable(string name);
    }
    public abstract class LibraryItems
    {
        public int ID { get; set; }
        public abstract void DisplayInfo();
    }

    public class Book : LibraryItems, ISearchable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public string ISBN { get; set; }
        public int PublishedYear { get; set; }
        public int TotalCopies { get; set; }
        private int availableCopies;
        //***********************
        public int AvailableCopies
        {
            get { return availableCopies; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Available Copies can't be Negative!");
                    availableCopies = 0;
                }
                else
                {
                    availableCopies = value;
                }
            }
        }
        public Book()
        {

        }
        //***********************
        public Book(int id, string title, string author, string category, string isbn, int publishedYear, int totalCopies)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Book title cannot be empty!");
            }
            if (totalCopies <= 0)
            {
                Console.WriteLine("Copies must be greater than zero.");
                totalCopies = 1;
            }

            ID = id;
            Title = title;
            Author = author;
            Category = category;
            ISBN = isbn;
            PublishedYear = publishedYear;
            TotalCopies = totalCopies;
            AvailableCopies = totalCopies;
        }
        //***********************
        public override void DisplayInfo()
        {
            Console.WriteLine($"{Title} by {Author}\n");
        }
        //***********************
        public void DisplayBookInfo()
        {
            //Console.WriteLine($"ID : {ID} , " + $"Title : {Title} \n" +
            //    $"Author : {Author} \n" + $"Category : {Category} \n" + $"Available Copies : {AvailableCopies}\n");

            Console.WriteLine($"ID: {ID}\nTitle: {Title}\nAuthor: {Author}\nCategory: {Category}\nAvailable Copies: {AvailableCopies}");

            Console.WriteLine("--------------------------------------");
        }
        //***********************


        /*public void BorrowCopy()
        {
            if(AvailableCopies == 0)
                Console.WriteLine("No copies available,Sorry!");
            else
            {
                AvailableCopies--;
                Console.WriteLine("A copy is borrowed Successfully!");
            }
        }*/


        //***********************

        /*public void ReturnCopy()
        {
            if(AvailableCopies >= TotalCopies)
                Console.WriteLine("All copies are returned.");
            else
            {
                AvailableCopies++;
                Console.WriteLine("You returned a copy!");
            }
        }*/


        //***********************
        public void UpdateInfo(string newTitle, string newAuthor, string newCategory, int newTotalCopies)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                Console.WriteLine("Book title cannot be empty!");
            else
                Title = newTitle;

            Author = newAuthor;
            Category = newCategory;
            if (newTotalCopies <= 0)
                Console.WriteLine("Copies must be greater than zero!");
            else
            {
                int available = newTotalCopies - TotalCopies;
                TotalCopies = newTotalCopies;
                AvailableCopies += available;
            }
            //Console.WriteLine("Book Updated Successfully!");
        }
        //***********************
        public bool IsSearchable(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            string key = name.ToLower();

            return Title.ToLower().Contains(key) ||
                Author.ToLower().Contains(key) ||
                Category.ToLower().Contains(key) ||
                ISBN.ToLower().Contains(key);
        }
        //***********************



        // BOOKManagement


        private List<Book> books = new List<Book>();
        public void AddBook(Book book)
        {
            bool exists = books.Any(b => b.ISBN == book.ISBN);
            if (exists)
            {
                Console.WriteLine("ISBN must be unique.");
                return;
            }
            books.Add(book);
            Console.WriteLine("Book is added Successfully!");
        }
        //***********************
        public void DeleteBook(int id)
        {
            Book book = books.FirstOrDefault(b => b.ID == id);
            if (book == null)
            {
                Console.WriteLine("Book not found!");
                return;
            }

            /*if (book.AvailableCopies < book.TotalCopies)
            {
                Console.WriteLine("");
            }*/


            books.Remove(book);
            Console.WriteLine("Book is deleted Successfully!");
        }
        //***********************


        /*public List<Book> SearchBooks(string key)
        {
            return books.Where(b=>b.IsSearchable(key)).ToList();
        }*/


        //***********************
        public Book GetBookById(int id)
        {
            Book book = books.FirstOrDefault(b => b.ID == id);
            if (book == null)
                Console.WriteLine("Book not found!");
            return book;
        }
        //***********************
        public List<Book> SortByTitle()
        {
            return books.OrderBy(b => b.Title).ToList();
        }
        //***********************
        public List<Book> SortByAvailableDescending()
        {
            return books.OrderByDescending(b => b.AvailableCopies).ToList();
        }
        //***********************
        public void DisplayAllBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("Library is Empty.There are no books in it!");
                return;
            }
            foreach (Book book in books)
            {
                book.DisplayBookInfo();
            }
        }
        //***********************
        public List<Book> SearchBooks(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("Search word can't be empty!");
                return new List<Book>();
            }
            var results = books.Where(b => b.IsSearchable(keyword)).ToList();
            if (results.Count == 0)
                Console.WriteLine($"No book with keyword : {keyword} found!");
            else
                Console.WriteLine("Your Book is Found!");
            return results;
        }
        //***********************
    }
    //*************************************************************
}
