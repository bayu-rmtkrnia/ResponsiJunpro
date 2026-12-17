using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace DeveloperSalary.Services
{
    public class Koneksi
    {
        private string connstring = "Server=localhost,Port=5432,User=postgres,Password=informatika,Databases=DeveloperSalary";

        protected NpgsqlConnection GetConnection() {
            return new NpgsqlConnection(connstring);
        }
    }
}
