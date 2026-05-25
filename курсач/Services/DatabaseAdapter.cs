using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using курсач.Models;

namespace курсач.Services
{
    internal class DatabaseAdapter
    {
        private string connectionString;

        public DatabaseAdapter()
        {
            string dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db.accdb");
            connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath}";
        }

        private OleDbConnection GetConnection()
        {
            return new OleDbConnection(connectionString);
        }

        public User AuthenticateUser(string login, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT UserID, Login, Password, Role FROM Users WHERE Login = ? AND Password = ?";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", login);
                    cmd.Parameters.AddWithValue("?", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                Password = reader.GetString(2),
                                Role = reader.GetString(3)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Warehouse> GetAllWarehouses()
        {
            var warehouses = new List<Warehouse>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT Number, UserID, Size, SafetySystem, Status FROM Warehouses";
                using (var cmd = new OleDbCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        warehouses.Add(new Warehouse
                        {
                            Number = reader.GetInt32(0),
                            UserID = reader.GetInt32(1),
                            Size = reader.GetString(2),
                            SafetySystem = reader.GetString(3),
                            Status = reader.GetString(4)
                        });
                    }
                }
            }
            return warehouses;
        }

        public List<Warehouse> GetPendingRequests()
        {
            return GetAllWarehouses().Where(w => w.Status == "pending").ToList();
        }

        public Warehouse GetWarehouseByNumber(int number)
        {
            return GetAllWarehouses().FirstOrDefault(w => w.Number == number);
        }

        public void AddWarehouseRequest(Warehouse warehouse)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Warehouses (UserID, Size, SafetySystem, Status) VALUES (?, ?, ?, ?)";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", warehouse.UserID);
                    cmd.Parameters.AddWithValue("?", warehouse.Size);
                    cmd.Parameters.AddWithValue("?", warehouse.SafetySystem);
                    cmd.Parameters.AddWithValue("?", warehouse.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ApproveWarehouse(int number)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "UPDATE Warehouses SET Status = 'approved' WHERE Number = ? AND Status = 'pending'";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", number);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateWarehouse(Warehouse updated)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "UPDATE Warehouses SET Size = ?, SafetySystem = ? WHERE Number = ?";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", updated.Size);
                    cmd.Parameters.AddWithValue("?", updated.SafetySystem);
                    cmd.Parameters.AddWithValue("?", updated.Number);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteWarehouse(int number)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Warehouses WHERE Number = ?";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", number);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Visit> GetAllVisits()
        {
            var visits = new List<Visit>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT VisitID, [from], [to] FROM Visits";
                using (var cmd = new OleDbCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        visits.Add(new Visit
                        {
                            VisitID = reader.GetInt32(0),
                            from = reader.GetDateTime(1),
                            to = reader.GetDateTime(2)
                        });
                    }
                }
            }
            return visits;
        }

        public void AddVisit(Visit visit)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Visits ([from], [to]) VALUES (?, ?)";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", visit.from);
                    cmd.Parameters.AddWithValue("?", visit.to);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteVisit(int visitId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Visits WHERE VisitID = ?";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", visitId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
