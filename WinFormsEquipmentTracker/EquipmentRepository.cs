using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace WinFormsEquipmentTracker
{
    public class EquipmentRepository
    {
        private string connectionString = @"Server=.\SQLEXPRESS;Database=EquipmentDB;Trusted_Connection=True;";


        public List<Equipment> GetAllEquipment()
        {
            List<Equipment> list = new List<Equipment>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id_, name_, location_, lastService_, status_, notes_ FROM Equipment_";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Equipment
                        {
                            Id = reader["id_"].ToString(),
                            Name = reader["name_"].ToString(),
                            Location = reader["location_"].ToString(),
                            LastService = reader["lastService_"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["lastService_"]),
                            Status = reader["status_"].ToString(),
                            Notes = reader["notes_"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void AddEquipment(Equipment eq)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Equipment_ 
                                (id_, name_, location_, lastService_, status_, notes_) 
                                VALUES (@Id, @Name, @Location, @LastService, @Status, @Notes)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", eq.Id);
                    cmd.Parameters.AddWithValue("@Name", eq.Name);
                    cmd.Parameters.AddWithValue("@Location", (object)eq.Location ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@LastService", (object)eq.LastService ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", (object)eq.Status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Notes", (object)eq.Notes ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
