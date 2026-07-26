using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Models
{
    internal class BorrowRecord
    {
        public class Borrow_Record
        {
            public class BorrowRecord
            {
                public int Id { get; set; }
                public Book Book { get; set; }
                public Member Member { get; set; }

                public DateTime BorrowDate { get; set; }
                public DateTime DueDate { get; set; }
                public DateTime? ReturnDate { get; set; }
                public bool IsReturned { get; set; }
                //constructor
                public BorrowRecord(int id, Book book, Member member,
                         DateTime borrowDate, DateTime dueDate)
                {
                    Id = id;
                    Book = book;
                    Member = member;
                    BorrowDate = borrowDate;
                    DueDate = dueDate;
                    IsReturned = false;
                }
                public void DisplayRecord()
                {
                    Console.WriteLine($"Record ID: {Id}");
                    Console.WriteLine($"Book: {Book.Title}");
                    Console.WriteLine($"Member: {Member.Name}");
                    Console.WriteLine($"Borrow Date: {BorrowDate}");
                    Console.WriteLine($"Due Date: {DueDate}");
                    Console.WriteLine($"Returned: {IsReturned}");
                }
            }

        }
    }
}

