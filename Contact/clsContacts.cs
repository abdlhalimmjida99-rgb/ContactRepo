using System;
using System.Data;
using DataContacts;

namespace Contact
{
    public class clsContacts
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode = enMode.AddNew;

        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string City { get; set; }

        // New contact (AddNew mode)
        public clsContacts()
        {
            ContactID = -1;
            FirstName = "";
            LastName = "";
            Phone = "";
            Email = "";
            City = "";
            _Mode = enMode.AddNew;
        }

        // ID = -1  -> AddNew mode
        // ID > 0   -> Update mode (the form fills the properties, then calls save())
        public clsContacts(int ID) : this()
        {
            ContactID = ID;
            _Mode = (ID == -1) ? enMode.AddNew : enMode.Update;
        }

        private bool _AddNewContact()
        {
            ContactID = clsDataContacts.AddNewContact(FirstName, LastName, Phone, Email, City);
            return ContactID > 0;
        }

        private bool _UpdateContact()
        {
            return clsDataContacts.UpdateContactContact(ContactID, FirstName, LastName, Phone, Email, City);
        }

        public bool save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewContact())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateContact();
            }
            return false;
        }

        public static DataTable ShowAllContacts()
        {
            return clsDataContacts.GetAllContacts();
        }

        public static DataTable FindByID(int ContactID)
        {
            return clsDataContacts.FilterByID(ContactID);
        }

        public static bool DeleteContact(int ContactID)
        {
            return clsDataContacts.DeleteConatct(ContactID);
        }

        public static DataTable SearchByName(string Name)
        {
            return clsDataContacts.SearchByName(Name);
        }

        public static int CountContact()
        {
            return clsDataContacts.CountContact();
        }

        public static DataTable FilterByCity(string City)
        {
            return clsDataContacts.FilterByCity(City);
        }
    }
}
