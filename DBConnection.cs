using System.Data.SqlClient;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CORE_System
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(@"Server=ELGAMAL\SQLEXPRESS;Database=CORE_System;Integrated Security=True;");
        }
    }
}
