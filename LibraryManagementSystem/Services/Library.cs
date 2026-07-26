using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static LibraryManagementSystem.Models.BorrowRecord;

namespace LibraryManagementSystem.Services
{
    
        public class library
        {
            List<Borrow_Record> BorrowRecords = new List<Borrow_Record>();
            List<Member> Members = new List<Member>();
            List<Book> Books = new List<Book>();
            public void BorrowBook()
            {
                Console.WriteLine(" Enter member id");
                int memberId = int.Parse(Console.ReadLine());
                Member member = Members.FirstOrDefault(m => m.Id == memberId);
                if (member == null)
                {
                    Console.WriteLine("Member not found.");
                    return;
                }
                Console.WriteLine(" Enter Book id");
                int bookId = int.Parse(Console.ReadLine());
                Book book = Books.FirstOrDefault(b => b.ID == bookId);
                if (book == null)
                {
                    Console.WriteLine("Book not found.");
                    return;
                }
                if (book.AvailableCopies == 0)
                {
                    Console.WriteLine("Book is not available.");
                    return;
                }
                //
                book.AvailableCopies--;
                // Create Borrow Record
                BorrowRecord record = new BorrowRecord(
                    BorrowRecords.Count + 1,
                    book,
                    member,
                    DateTime.Now,
                    DateTime.Now.AddDays(14)
                );

                BorrowRecords.Add(record);

                Console.WriteLine("Book borrowed successfully.");
            }
            public void ReturnBook()
            {
                Console.Write("Enter Borrow Record ID: ");
                BorrowRecord record = BorrowRecords.FirstOrDefault(r => r.Id == recordId);
                int recordId = int.Parse(Console.ReadLine());
                if (record == null)
                {
                    Console.WriteLine("Borrow record not found.");
                    return;
                }
                record.IsReturned = true;
                record.Book.AvailableCopies++;
                record.ReturnDate = DateTime.Now;
                Console.WriteLine("book return succesfully");
            public void ViewBorrowRecords()
            {
                foreach (BorrowRecord record in BorrowRecords)
                {
                    record.DisplayRecord();
                }
            }
        }

    }



