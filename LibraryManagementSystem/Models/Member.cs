using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public string FullName { get; set; }
        public  int ID { get; set; }
        public string MembershipDate { get; set; }

        public List<Book> BorrowedBooks { get; set; } = new List<Book>();


        private string _email;
        public string Email
        {
            get{ return _email; }
            set { 
                if (value==null|| value== "")
                {
                    Console.WriteLine(" Email Required ");
                }
                else
                {
                    _email = value;
                };
            }
        }
        private string _Phone;
        public string Phone
        {
            get { return _Phone; }
            set {
                    if (value == null||value=="")
                    {
                        Console.WriteLine(" Phone Required ");
                    }
                    else
                    {
                        _Phone = value;
                    }
                ;}
        }
    }
}
