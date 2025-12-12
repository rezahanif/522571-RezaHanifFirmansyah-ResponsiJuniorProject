using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResponsiJunpro.Services
{
    public class Database

    {

        private static string connStr =

            "Host=localhost;Port=5432;Username=postgres;Password=Usti;Database=Responsi";

        public static NpgsqlConnection GetConn()

        {

            return new NpgsqlConnection(connStr);

        }

    }
}



