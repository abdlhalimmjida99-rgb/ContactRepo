using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contact;
using System.Data.SqlClient;
using System.Data;

namespace ContactsProject
{
    internal class Program
    {

       public  enum enChoise {Exit =0 ,  ShowAllContact =1 , addNewContact , UpdateNewContact , DeleteContact , SearchByName , CountContact , }



        public static void ShowAllContacts()
        {
            DataTable Contacts = clsContacts.ShowAllContacts();
            if (Contacts == null)
            {
                Console.WriteLine("Not Contacts Found");
                return;
            }


            foreach (DataRow Row in Contacts.Rows)
            {
                Console.WriteLine("ContactID: {0} , FirstName: {1} , LastName: {2} , Phone: {3} , Email: {4} , City: {5}", Row["ContactID"], Row["FirstName"], Row["LastName"], Row["Phone"], Row["Email"], Row["City"]);
            }

          } 
        

        public static void AddNewContact()
        {
            clsContacts Contact = new clsContacts();
            Contact.FirstName = "Nadia";
            Contact.LastName = "ElMalhi";
            Contact.Phone = "9876545";
            Contact.City = "Martil";
            Contact.Email = "Nadia@gmail.com";
            if(Contact.save())
            {
                Console.WriteLine("Add Successfully");
            }
        }


        public static void UpdateContact(int ID )
        {
            clsContacts Contact = new clsContacts(ID);

            Contact.FirstName = "youssef";
            Contact.LastName = "ElMalhi";
            Contact.Phone = "9876545";
            Contact.City = "Martil";
            Contact.Email = "Nadia@gmail.com";
            if (Contact.save())
            {
                Console.WriteLine(Contact.ContactID);
            }
            else Console.WriteLine("Not found");
        }



        public static void DeleteContact(int ID)
        {
            
            if (clsContacts.DeleteContact(ID))
            {
                Console.WriteLine(ID);
            }
        }

         public static void SearchByName (string Name )
        {
            DataTable Contact = clsContacts.SearchByName(Name);
            foreach(DataRow Row in Contact.Rows)
            {
                Console.WriteLine("ContactID: {0} , FirstName: {1} , LastName: {2} , Phone: {3} , Email: {4} , City: {5}", Row["ContactID"], Row["FirstName"], Row["LastName"], Row["Phone"], Row["Email"], Row["City"]);
            }
        }
        public static void CountContact()
        {
           Console.WriteLine(  "Count :{0}",clsContacts.CountContact());
        }
        public static int  ReadChoose()
        {
            Console.WriteLine("Choose:");
            int Choose = Convert.ToInt32(Console.ReadLine());
            return Choose;
        }
        public static void BackToMainMenu()
        {
            Console.ReadKey(intercept: true);
            Console.WriteLine("Press in key  to back to meain menu");
            Console.Clear();
            PhoneBook();
        }
        public static void accessMethod (enChoise Choise)
        {
            switch (Choise)
            {
                case enChoise.addNewContact:
                    AddNewContact();
                    BackToMainMenu();
                    break;
                case enChoise.CountContact:
                    CountContact();
                    BackToMainMenu();
                    break;
                case enChoise.DeleteContact:
                    DeleteContact(ReadChoose());
                    BackToMainMenu();
                    break;
                case enChoise.SearchByName:
                    SearchByName(Console.ReadLine());
                    BackToMainMenu();
                    break;
                case enChoise.ShowAllContact:
                    ShowAllContacts();
                    BackToMainMenu();
                    break;
                case enChoise.UpdateNewContact:
                    UpdateContact(ReadChoose());
                    BackToMainMenu();
                    break;
                default: return;
            
            
            
            }

        }
        public static void PhoneBook()
        {
            Console.WriteLine("===========================");
            Console.WriteLine("        Phone Book");
            Console.WriteLine("===========================");
            Console.WriteLine("1 Show All Contact :");
            Console.WriteLine("2 Add new contact  :");
            Console.WriteLine("3 Update Contact   :");
            Console.WriteLine("4 Delete Contact   :");
            Console.WriteLine("5 Search by name   :");
            Console.WriteLine("6 Count Contacts   :");
            Console.WriteLine("0 Exit :");
            accessMethod((enChoise)ReadChoose());


        }


       public  static void  FilterbyCity()
        {
            Console.Write("Enter city: ");
            DataTable Contacts = clsContacts.FilterByCity(Console.ReadLine());
            foreach (DataRow row in Contacts.Rows)
            {
                Console.WriteLine("ContactID: {0} , FirstName: {1} , LastName: {2} , Phone: {3} , Email: {4} , City: {5} ", row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString());
            }
        }

        static void Main(string[] args)
        {
            //honeBook();
            //FilterbyCity();
            //ShowAllContacts();
            SearchByName("ElMalhi");
        }
}

}