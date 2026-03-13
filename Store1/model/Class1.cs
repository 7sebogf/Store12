using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store1
{
    internal class Class1
    {
        public static DataSet userSet = new DataSet();
        public static SqlDataAdapter sqlDataAdapter;

       
       
        public static string connectionString = @"Data Source=(localdb)\mssqllocaldb;Initial Catalog=ВсеДляШитья;Integrated Security=True;";

    }
}