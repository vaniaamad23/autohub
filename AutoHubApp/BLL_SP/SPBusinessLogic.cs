using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using AutoHubApp.Interfaces;
using AutoHubApp.Models;

namespace AutoHubApp.BLL_SP
{
    public class SPBusinessLogic : IBusinessLogic
    {
        private string _connectionString;

        public SPBusinessLogic()
        {
            _connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["AutoHubDB"].ConnectionString;
        }

        // User operations using Stored Procedures and direct SQL
        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT user_id, email, password_hash, full_name, phone, created_at, status FROM [User] ORDER BY full_name", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = reader.GetInt32(0),
                                Email = reader.GetString(1),
                                PasswordHash = (byte[])reader[2],
                                FullName = reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                CreatedAt = reader.GetDateTime(5),
                                Status = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            return users;
        }

        public User GetUserById(int userId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT user_id, email, password_hash, full_name, phone, created_at, status FROM [User] WHERE user_id = @userId", conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = reader.GetInt32(0),
                                Email = reader.GetString(1),
                                PasswordHash = (byte[])reader[2],
                                FullName = reader.GetString(3),
                                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                                CreatedAt = reader.GetDateTime(5),
                                Status = reader.GetString(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool CreateUser(User user)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO [User] (email, password_hash, full_name, phone, created_at, status) " +
                        "VALUES (@email, @password_hash, @full_name, @phone, @created_at, @status)", conn))
                    {
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@password_hash", user.PasswordHash);
                        cmd.Parameters.AddWithValue("@full_name", user.FullName);
                        cmd.Parameters.AddWithValue("@phone", (object)user.Phone ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@created_at", DateTime.UtcNow);
                        cmd.Parameters.AddWithValue("@status", user.Status ?? "ACTIVE");
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateUser(User user)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE [User] SET email = @email, full_name = @full_name, phone = @phone, status = @status WHERE user_id = @user_id", conn))
                    {
                        cmd.Parameters.AddWithValue("@user_id", user.UserId);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@full_name", user.FullName);
                        cmd.Parameters.AddWithValue("@phone", (object)user.Phone ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", user.Status);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Vehicle operations using Stored Procedures
        public List<Vehicle> GetAllVehicles()
        {
            var vehicles = new List<Vehicle>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT vehicle_id, vin, modelyear_id, mileage_km, fuel_type, transmission, body_type, condition_grade, created_by, created_at FROM Vehicle ORDER BY vehicle_id", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vehicles.Add(new Vehicle
                            {
                                VehicleId = reader.GetInt32(0),
                                Vin = reader.IsDBNull(1) ? null : reader.GetString(1),
                                ModelyearId = reader.GetInt32(2),
                                MileageKm = reader.GetInt32(3),
                                FuelType = reader.GetString(4),
                                Transmission = reader.GetString(5),
                                BodyType = reader.GetString(6),
                                ConditionGrade = reader.GetByte(7),
                                CreatedBy = reader.GetInt32(8),
                                CreatedAt = reader.GetDateTime(9)
                            });
                        }
                    }
                }
            }
            return vehicles;
        }

        public Vehicle GetVehicleById(int vehicleId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT vehicle_id, vin, modelyear_id, mileage_km, fuel_type, transmission, body_type, condition_grade, created_by, created_at FROM Vehicle WHERE vehicle_id = @vehicleId", conn))
                {
                    cmd.Parameters.AddWithValue("@vehicleId", vehicleId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Vehicle
                            {
                                VehicleId = reader.GetInt32(0),
                                Vin = reader.IsDBNull(1) ? null : reader.GetString(1),
                                ModelyearId = reader.GetInt32(2),
                                MileageKm = reader.GetInt32(3),
                                FuelType = reader.GetString(4),
                                Transmission = reader.GetString(5),
                                BodyType = reader.GetString(6),
                                ConditionGrade = reader.GetByte(7),
                                CreatedBy = reader.GetInt32(8),
                                CreatedAt = reader.GetDateTime(9)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Vehicle> GetVehiclesByModelYear(int modelYearId)
        {
            var vehicles = new List<Vehicle>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT vehicle_id, vin, modelyear_id, mileage_km, fuel_type, transmission, body_type, condition_grade, created_by, created_at FROM Vehicle WHERE modelyear_id = @modelYearId", conn))
                {
                    cmd.Parameters.AddWithValue("@modelYearId", modelYearId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vehicles.Add(new Vehicle
                            {
                                VehicleId = reader.GetInt32(0),
                                Vin = reader.IsDBNull(1) ? null : reader.GetString(1),
                                ModelyearId = reader.GetInt32(2),
                                MileageKm = reader.GetInt32(3),
                                FuelType = reader.GetString(4),
                                Transmission = reader.GetString(5),
                                BodyType = reader.GetString(6),
                                ConditionGrade = reader.GetByte(7),
                                CreatedBy = reader.GetInt32(8),
                                CreatedAt = reader.GetDateTime(9)
                            });
                        }
                    }
                }
            }
            return vehicles;
        }

        public bool CreateVehicle(Vehicle vehicle)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Vehicle (vin, modelyear_id, mileage_km, fuel_type, transmission, body_type, condition_grade, created_by, created_at) " +
                        "VALUES (@vin, @modelyear_id, @mileage_km, @fuel_type, @transmission, @body_type, @condition_grade, @created_by, @created_at)", conn))
                    {
                        cmd.Parameters.AddWithValue("@vin", (object)vehicle.Vin ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@modelyear_id", vehicle.ModelyearId);
                        cmd.Parameters.AddWithValue("@mileage_km", vehicle.MileageKm);
                        cmd.Parameters.AddWithValue("@fuel_type", vehicle.FuelType);
                        cmd.Parameters.AddWithValue("@transmission", vehicle.Transmission);
                        cmd.Parameters.AddWithValue("@body_type", vehicle.BodyType);
                        cmd.Parameters.AddWithValue("@condition_grade", vehicle.ConditionGrade);
                        cmd.Parameters.AddWithValue("@created_by", vehicle.CreatedBy);
                        cmd.Parameters.AddWithValue("@created_at", DateTime.UtcNow);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Listing operations using Stored Procedures
        public List<Listing> GetAllListings()
        {
            var listings = new List<Listing>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT l.listing_id, l.seller_id, l.item_type, l.vehicle_id, l.part_id, l.title, l.description, " +
                    "l.price_decimal, l.currency, l.quantity, l.status, l.created_at " +
                    "FROM Listing l ORDER BY l.created_at DESC", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listings.Add(new Listing
                            {
                                ListingId = reader.GetInt32(0),
                                SellerId = reader.GetInt32(1),
                                ItemType = reader.GetString(2),
                                VehicleId = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                                PartId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                Title = reader.GetString(5),
                                Description = reader.IsDBNull(6) ? null : reader.GetString(6),
                                PriceDecimal = reader.GetDecimal(7),
                                Currency = reader.GetString(8),
                                Quantity = reader.GetInt32(9),
                                Status = reader.GetString(10),
                                CreatedAt = reader.GetDateTime(11)
                            });
                        }
                    }
                }
            }
            return listings;
        }

        public List<Listing> GetActiveListings()
        {
            // Uses view through stored procedure
            var listings = new List<Listing>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM vwActiveListings", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listings.Add(new Listing
                            {
                                ListingId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                PriceDecimal = reader.GetDecimal(2),
                                Currency = reader.GetString(3),
                                CreatedAt = reader.GetDateTime(4),
                                Status = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            return listings;
        }

        public Listing GetListingById(int listingId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT l.listing_id, l.seller_id, l.item_type, l.vehicle_id, l.part_id, l.title, l.description, " +
                    "l.price_decimal, l.currency, l.quantity, l.status, l.created_at " +
                    "FROM Listing l WHERE l.listing_id = @listingId", conn))
                {
                    cmd.Parameters.AddWithValue("@listingId", listingId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Listing
                            {
                                ListingId = reader.GetInt32(0),
                                SellerId = reader.GetInt32(1),
                                ItemType = reader.GetString(2),
                                VehicleId = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                                PartId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                Title = reader.GetString(5),
                                Description = reader.IsDBNull(6) ? null : reader.GetString(6),
                                PriceDecimal = reader.GetDecimal(7),
                                Currency = reader.GetString(8),
                                Quantity = reader.GetInt32(9),
                                Status = reader.GetString(10),
                                CreatedAt = reader.GetDateTime(11)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Listing> SearchListings(string searchTerm)
        {
            // Uses stored procedure with CTE
            var listings = new List<Listing>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_SearchActiveListings", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@q", searchTerm);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listings.Add(new Listing
                            {
                                ListingId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                PriceDecimal = reader.GetDecimal(2),
                                CreatedAt = reader.GetDateTime(3),
                                SellerId = reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            return listings;
        }

        public bool CreateListing(Listing listing)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Listing (seller_id, item_type, vehicle_id, part_id, title, description, price_decimal, currency, quantity, status, created_at) " +
                        "VALUES (@seller_id, @item_type, @vehicle_id, @part_id, @title, @description, @price_decimal, @currency, @quantity, @status, @created_at)", conn))
                    {
                        cmd.Parameters.AddWithValue("@seller_id", listing.SellerId);
                        cmd.Parameters.AddWithValue("@item_type", listing.ItemType);
                        cmd.Parameters.AddWithValue("@vehicle_id", (object)listing.VehicleId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@part_id", (object)listing.PartId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@title", listing.Title);
                        cmd.Parameters.AddWithValue("@description", (object)listing.Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@price_decimal", listing.PriceDecimal);
                        cmd.Parameters.AddWithValue("@currency", listing.Currency ?? "USD");
                        cmd.Parameters.AddWithValue("@quantity", listing.Quantity);
                        cmd.Parameters.AddWithValue("@status", listing.Status ?? "ACTIVE");
                        cmd.Parameters.AddWithValue("@created_at", DateTime.UtcNow);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateListingStatus(int listingId, string status)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE Listing SET status = @status WHERE listing_id = @listingId", conn))
                    {
                        cmd.Parameters.AddWithValue("@listingId", listingId);
                        cmd.Parameters.AddWithValue("@status", status);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Part operations
        public List<Part> GetAllParts()
        {
            var parts = new List<Part>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT part_id, sku, name, brand, category_id, created_by, created_at FROM Part ORDER BY name", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            parts.Add(new Part
                            {
                                PartId = reader.GetInt32(0),
                                Sku = reader.GetString(1),
                                Name = reader.GetString(2),
                                Brand = reader.IsDBNull(3) ? null : reader.GetString(3),
                                CategoryId = reader.GetInt32(4),
                                CreatedBy = reader.GetInt32(5),
                                CreatedAt = reader.GetDateTime(6)
                            });
                        }
                    }
                }
            }
            return parts;
        }

        public Part GetPartById(int partId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT part_id, sku, name, brand, category_id, created_by, created_at FROM Part WHERE part_id = @partId", conn))
                {
                    cmd.Parameters.AddWithValue("@partId", partId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Part
                            {
                                PartId = reader.GetInt32(0),
                                Sku = reader.GetString(1),
                                Name = reader.GetString(2),
                                Brand = reader.IsDBNull(3) ? null : reader.GetString(3),
                                CategoryId = reader.GetInt32(4),
                                CreatedBy = reader.GetInt32(5),
                                CreatedAt = reader.GetDateTime(6)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Part> GetPartsByCategory(int categoryId)
        {
            var parts = new List<Part>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT part_id, sku, name, brand, category_id, created_by, created_at FROM Part WHERE category_id = @categoryId", conn))
                {
                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            parts.Add(new Part
                            {
                                PartId = reader.GetInt32(0),
                                Sku = reader.GetString(1),
                                Name = reader.GetString(2),
                                Brand = reader.IsDBNull(3) ? null : reader.GetString(3),
                                CategoryId = reader.GetInt32(4),
                                CreatedBy = reader.GetInt32(5),
                                CreatedAt = reader.GetDateTime(6)
                            });
                        }
                    }
                }
            }
            return parts;
        }

        // Order operations using Stored Procedures
        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT order_id, buyer_id, shipping_address_id, order_status, order_total, created_at FROM [Order] ORDER BY created_at DESC", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderId = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                ShippingAddressId = reader.GetInt32(2),
                                OrderStatus = reader.GetString(3),
                                OrderTotal = reader.GetDecimal(4),
                                CreatedAt = reader.GetDateTime(5)
                            });
                        }
                    }
                }
            }
            return orders;
        }

        public Order GetOrderById(int orderId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT order_id, buyer_id, shipping_address_id, order_status, order_total, created_at FROM [Order] WHERE order_id = @orderId", conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order
                            {
                                OrderId = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                ShippingAddressId = reader.GetInt32(2),
                                OrderStatus = reader.GetString(3),
                                OrderTotal = reader.GetDecimal(4),
                                CreatedAt = reader.GetDateTime(5)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool CreateOrder(int buyerId, int shippingAddressId, int listingId, int quantity)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("sp_CreateOrder", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@buyer_id", buyerId);
                        cmd.Parameters.AddWithValue("@shipping_address_id", shippingAddressId);
                        cmd.Parameters.AddWithValue("@listing_id", listingId);
                        cmd.Parameters.AddWithValue("@qty", quantity);
                        var result = cmd.ExecuteScalar();
                        return result != null && Convert.ToInt32(result) > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Appraisal operations
        public List<Appraisal> GetAppraisalsByVehicle(int vehicleId)
        {
            var appraisals = new List<Appraisal>();
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT appraisal_id, requester_id, vehicle_id, source, estimated_value, confidence, assessor_id, created_at FROM Appraisal WHERE vehicle_id = @vehicleId ORDER BY created_at DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@vehicleId", vehicleId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appraisals.Add(new Appraisal
                            {
                                AppraisalId = reader.GetInt32(0),
                                RequesterId = reader.GetInt32(1),
                                VehicleId = reader.GetInt32(2),
                                Source = reader.GetString(3),
                                EstimatedValue = reader.GetDecimal(4),
                                Confidence = reader.GetDecimal(5),
                                AssessorId = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6),
                                CreatedAt = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return appraisals;
        }

        public bool CreateAppraisal(Appraisal appraisal)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Appraisal (requester_id, vehicle_id, source, estimated_value, confidence, assessor_id, created_at) " +
                        "VALUES (@requester_id, @vehicle_id, @source, @estimated_value, @confidence, @assessor_id, @created_at)", conn))
                    {
                        cmd.Parameters.AddWithValue("@requester_id", appraisal.RequesterId);
                        cmd.Parameters.AddWithValue("@vehicle_id", appraisal.VehicleId);
                        cmd.Parameters.AddWithValue("@source", appraisal.Source);
                        cmd.Parameters.AddWithValue("@estimated_value", appraisal.EstimatedValue);
                        cmd.Parameters.AddWithValue("@confidence", appraisal.Confidence);
                        cmd.Parameters.AddWithValue("@assessor_id", (object)appraisal.AssessorId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@created_at", DateTime.UtcNow);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Statistics using Stored Procedures and Functions
        public int GetTotalUsers()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM [User]", conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetTotalVehicles()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Vehicle", conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetTotalListings()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Listing", conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetActiveListingsCount()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM vwActiveListings", conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public decimal GetValuationRange(int listingId, out decimal minPrice, out decimal maxPrice)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_GetValuationRange", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@listing_id", listingId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            minPrice = reader.GetDecimal(0);
                            var median = reader.GetDecimal(1);
                            maxPrice = reader.GetDecimal(2);
                            return median;
                        }
                    }
                }
            }
            minPrice = 0;
            maxPrice = 0;
            return 0;
        }
    }
}

