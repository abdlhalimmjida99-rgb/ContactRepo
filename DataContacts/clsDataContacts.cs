using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using ConnectionSetting;
namespace DataContacts
{
    public class clsDataContacts
    {
        public static DataTable GetAllContacts()
        {
            DataTable DT = new DataTable();
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "Select * from Contact";
            SqlCommand cmd = new SqlCommand(Query, conn);
            try
            {
                conn.Open();
                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows)
                {
                    DT.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception Ex)
            {
                // Console.WriteLine(Ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return DT;
        }
        public static int AddNewContact(string FirstName, string LastName, string Phone, string Email, string City)
        {
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "insert into Contact ( FirstName , Lastname ,Phone , Email , City) " +
                "Values ( @FirstName , @LastName , @Phone , @Email , @City);" +
                " select SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@Firstname", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@City", City);
            int IsAdd = 0;
            try
            {
                conn.Open();
                object ID = cmd.ExecuteScalar();

                if ((int.TryParse(ID.ToString(), out int Number) && ID != null) )
                {

                    return Number;
                }
                else return IsAdd;
            }
            catch (Exception Ex)
            {
                return IsAdd;
            }

            finally { conn.Close(); }

        }
        public static bool UpdateContactContact(int ContactID, string FirstName, string LastName, string Phone, string Email, string City)
        {
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "Update  Contact  set FirstName =@FirstName , LastName=@LastName , Phone=@Phone , Email=@Email , City=@City where ContactID = @ContactID";

            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ContactID", ContactID);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@City", City);
            int IsAdd = 0;
            try
            {
                conn.Open();
                IsAdd = cmd.ExecuteNonQuery();
                if (IsAdd > 0)
                {

                    return true;
                }
                else return false;
            }
            catch (Exception Ex)
            {
                return false;
            }

            finally { conn.Close(); }

        }
        public static bool DeleteConatct(int ContactID)
        {
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "delete from Contact where ContactID =@ContactID";

            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ContactID", ContactID);

            int IsAdd = 0;
            try
            {
                conn.Open();
                IsAdd = cmd.ExecuteNonQuery();
                if (IsAdd > 0)
                {

                    return true;
                }
                else return false;
            }
            catch (Exception Ex)
            {
                return false;
            }

            finally { conn.Close(); }
        }
        public static DataTable SearchByName(string FirstName)
        {



            DataTable DT = new DataTable();
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "Select * from Contact where FirstName like @FirstName +'%' or LastName like @FirstName +'%'";

            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@FirstName", FirstName+'%');
            try
            {
                conn.Open();
                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows)
                {
                    DT.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception Ex)
            {
                // Console.WriteLine(Ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return DT;

        }
         public static int CountContact()
        {
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "Select Count(*) from Contact";

            SqlCommand cmd = new SqlCommand(Query, conn);

            int IsAdd = 0;
            try
            {
                conn.Open();
                object Number  = cmd.ExecuteScalar();
               

                      int.TryParse(Number.ToString(), out int ContactNumber);
                return ContactNumber;
            }
            catch (Exception Ex)
            {
                return -1;
            }

            finally { conn.Close(); }
        }
        public static DataTable  FilterByCity(string City)
        {
            DataTable DT = new DataTable();
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "Select * from Contact where City=@City";
            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@City",City);
            try
            {
                conn.Open();
                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows)
                {
                    DT.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception Ex)
            {
                // Console.WriteLine(Ex.Message);
            }
            finally
            {
                conn.Close();
            }
           
          ; return DT;
        }
        public static DataTable FilterByID(int ContactID )
        {

            DataTable DT = new DataTable();
            SqlConnection conn = new SqlConnection(clsConnectionSitting.ConnactionString);
            string Query = "Select * from Contact where ContactID=@ContactID";
            SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ContactID", ContactID);
            try
            {
                conn.Open();
                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows)
                {
                    DT.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception Ex)
            {
                // Console.WriteLine(Ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return DT;
        }

    }
}
