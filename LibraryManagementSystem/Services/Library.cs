using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

using static LibraryManagementSystem.Models.BorrowRecord;

namespace LibraryManagementSystem.Services
{
    
        public class library
        {
            List<BorrowRecord> BorrowRecords = new List<BorrowRecord>();
            List<Member> Members = new List<Member>();
            List<Book> Books = new List<Book>();
            public void BorrowBook()
            {
                Console.WriteLine(" Enter member id");
                int memberId = int.Parse(Console.ReadLine());
                Member member = Members.FirstOrDefault(m => m.ID == memberId);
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
            int recordId = int.Parse(Console.ReadLine());
            BorrowRecord record = BorrowRecords.FirstOrDefault(r => r.Id == recordId);

            if (record == null)
            {
                Console.WriteLine("Borrow record not found.");
                return;
            }
            record.IsReturned = true;
            record.Book.AvailableCopies++;
            record.ReturnDate = DateTime.Now;
            Console.WriteLine("book return succesfully");
        }
            public void ViewBorrowRecords()
            {
                foreach (BorrowRecord record in BorrowRecords)
                {
                    record.DisplayRecord();
                }
            }
        }

    }




//using System.Threading.Channels;

//namespace LibraryManagementSystem.Services
//{
  public class Library
   {
      public List<Member> Members = new List<Member>();
      public void RegisterMember()
        {
            Console.Write("Enter your Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter phone number: ");
            string phone = Console.ReadLine();
            Console.WriteLine("Enter the id: ");
            int id =int.Parse( Console.ReadLine());
            Console.WriteLine("Enter the email: ");
        string email= Console.ReadLine();
          Member member = new Member();
            member.FullName = name;
            member.Phone = phone;
            member.Email = email;
            member.ID = id;
           Members.Add(member);
        }
        public void UpdateMember()
        {
           try
          {
              Console.Write("Enter ID of Member: ");              int id = int.Parse(Console.ReadLine());

               var result = Members.FirstOrDefault(M => M.ID == id);
               if (result == null)
               {
                   Console.WriteLine("Member Not Found");
               }
                else
                {
                    Console.Write("Enter your NewName: ");
                    string newname = Console.ReadLine();
                  Console.Write("Enter phone Newnumber: ");
                   string newphone = Console.ReadLine();
                   Console.WriteLine("Enter the Newemail: ");
                    string newemail = Console.ReadLine();
                 result.FullName = newname;
                   result.Phone = newphone;
                    result.Email = newemail;
                    Console.WriteLine(" Updated successfully ");
                }
           }
           catch (Exception ex)
           {
               Console.WriteLine(ex.ToString()); 
         }
        }

        public void DeleteMember()
       {
            Console.Write("Enter Member ID: ");
           int id = int.Parse(Console.ReadLine());

            var result = Members.FirstOrDefault(m => m.ID == id);

            if (result == null)
            {
                Console.WriteLine("Member Not Found");
            }
            else if (result.BorrowedBooks.Count > 0)
            {
                Console.WriteLine("Cannot delete member");
            }
            else
            {
                Members.Remove(result);
                Console.WriteLine("Member deleted successfully");
            }
        }
        public void DisplayMembers()
        {
            if (Members.Count == 0)
            {
                Console.WriteLine("No Members");
            }
            else
            {
                foreach (var member in Members)
                {
                    Console.WriteLine($"ID: {member.ID}");
                    Console.WriteLine($"Name: {member.FullName}");
                    Console.WriteLine($"Phone: {member.Phone}");
                    Console.WriteLine($"Email: {member.Email}");
                    Console.WriteLine("----------------");
               }
            }
        }
    }
    


