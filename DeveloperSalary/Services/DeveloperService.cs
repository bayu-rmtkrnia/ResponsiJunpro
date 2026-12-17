using System;
using System.Collections.Generic;
using System.Text;
using DeveloperSalary.Services;
using DeveloperSalary.Models;
using System.Data;
using Npgsql;

namespace DeveloperSalary.Services
{
    public class DeveloperService : Koneksi
    {
        public DataTable LoadData() {
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "select * from dev_select";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                DataTable dt = new DataTable();
                NpgsqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
                return dt;
            }
        }

        public void InsertData() {
            Developer dev = new Developer(); Proyek proyek;

            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"insert into developer(id_proyek,nama_dev,status_kontrak,fitur_selesai,jumlah_bug)
                                values(:_id_proyek,:_nama_dev,:_status_kontrak,:_fitur_selesai,:_jumlah_bug";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                    
                
                return
            }

        }

        public void UpdateData()
        {
            Developer dev = new Developer(); Proyek proyek;

            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"update developer set id_proyek,nama_dev,status_kontrak,fitur_selesai,jumlah_bug
                             ";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn)
                return 
            }

        }

        public void DeleteData()
        {
            Developer dev = new Developer(); Proyek proyek;

            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"update developer set id_proyek,nama_dev,status_kontrak,fitur_selesai,jumlah_bug
                             ";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn)
                return
            }

        }
    }
}
