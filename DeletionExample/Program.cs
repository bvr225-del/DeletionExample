using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DeletionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create reference variables
            SqlConnection cn;
            SqlCommand cmd;

            //create objects
            cn = new SqlConnection();
            cmd = new SqlCommand();

            //calling properties
            cn.ConnectionString = "data source=DESKTOP-S8CP3CH; integrated security=yes; initial catalog=departmentsandemployeesdatabase";
            cmd.CommandText = "delete from Employees where EmpID=25";
            cmd.Connection = cn;

            //calling methods
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cn.Close();

            Console.WriteLine(n + " rows deleted");
            Console.ReadKey();
        }
    }
}
