using System;
using System.Collections.Generic;
using System.Linq;
using AutoHubApp.Data;
using AutoHubApp.Interfaces;
using AutoHubApp.Models;

namespace AutoHubApp.BLL_LINQ
{
    public class LINQBusinessLogic : IBusinessLogic
    {
        private AutoHubDbContext _context;

        public LINQBusinessLogic()
        {
            _context = new AutoHubDbContext();
        }

        // User operations using LINQ
        public List<User> GetAllUsers()
        {
            return _context.Users.OrderBy(u => u.FullName).ToList();
        }

        public User GetUserById(int userId)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == userId);
        }

        public bool CreateUser(User user)
        {
            try
            {
                user.CreatedAt = DateTime.UtcNow;
                user.Status = user.Status ?? "ACTIVE";
                _context.Users.Add(user);
                _context.SaveChanges();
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
                var existing = _context.Users.Find(user.UserId);
                if (existing == null) return false;

                existing.Email = user.Email;
                existing.FullName = user.FullName;
                existing.Phone = user.Phone;
                existing.Status = user.Status;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Vehicle operations using LINQ
        public List<Vehicle> GetAllVehicles()
        {
            return _context.Vehicles
                .Include("ModelYear")
                .OrderBy(v => v.VehicleId)
                .ToList();
        }

        public Vehicle GetVehicleById(int vehicleId)
        {
            return _context.Vehicles
                .Include("ModelYear")
                .FirstOrDefault(v => v.VehicleId == vehicleId);
        }

        public List<Vehicle> GetVehiclesByModelYear(int modelYearId)
        {
            return _context.Vehicles
                .Where(v => v.ModelyearId == modelYearId)
                .ToList();
        }

        public bool CreateVehicle(Vehicle vehicle)
        {
            try
            {
                vehicle.CreatedAt = DateTime.UtcNow;
                _context.Vehicles.Add(vehicle);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Listing operations using LINQ
        public List<Listing> GetAllListings()
        {
            return _context.Listings
                .Include("Seller")
                .OrderByDescending(l => l.CreatedAt)
                .ToList();
        }

        public List<Listing> GetActiveListings()
        {
            // Uses view through LINQ
            return _context.Listings
                .Where(l => l.Status == "ACTIVE")
                .Include("Seller")
                .OrderByDescending(l => l.CreatedAt)
                .ToList();
        }

        public Listing GetListingById(int listingId)
        {
            return _context.Listings
                .Include("Seller")
                .FirstOrDefault(l => l.ListingId == listingId);
        }

        public List<Listing> SearchListings(string searchTerm)
        {
            // Uses CTE-like logic with LINQ
            var activeListings = _context.Listings
                .Where(l => l.Status == "ACTIVE")
                .AsQueryable();

            return activeListings
                .Where(l => l.Title.Contains(searchTerm))
                .Include("Seller")
                .OrderByDescending(l => l.CreatedAt)
                .ToList();
        }

        public bool CreateListing(Listing listing)
        {
            try
            {
                listing.CreatedAt = DateTime.UtcNow;
                listing.Status = listing.Status ?? "ACTIVE";
                _context.Listings.Add(listing);
                _context.SaveChanges();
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
                var listing = _context.Listings.Find(listingId);
                if (listing == null) return false;

                listing.Status = status;
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Part operations using LINQ
        public List<Part> GetAllParts()
        {
            return _context.Parts.OrderBy(p => p.Name).ToList();
        }

        public Part GetPartById(int partId)
        {
            return _context.Parts.FirstOrDefault(p => p.PartId == partId);
        }

        public List<Part> GetPartsByCategory(int categoryId)
        {
            return _context.Parts
                .Where(p => p.CategoryId == categoryId)
                .ToList();
        }

        // Order operations using LINQ
        public List<Order> GetAllOrders()
        {
            return _context.Orders.OrderByDescending(o => o.CreatedAt).ToList();
        }

        public Order GetOrderById(int orderId)
        {
            return _context.Orders.FirstOrDefault(o => o.OrderId == orderId);
        }

        public bool CreateOrder(int buyerId, int shippingAddressId, int listingId, int quantity)
        {
            try
            {
                // Uses stored procedure through LINQ for order creation
                var result = _context.Database.SqlQuery<int>(
                    "EXEC sp_CreateOrder @buyer_id, @shipping_address_id, @listing_id, @qty",
                    new System.Data.SqlClient.SqlParameter("@buyer_id", buyerId),
                    new System.Data.SqlClient.SqlParameter("@shipping_address_id", shippingAddressId),
                    new System.Data.SqlClient.SqlParameter("@listing_id", listingId),
                    new System.Data.SqlClient.SqlParameter("@qty", quantity)
                ).FirstOrDefault();

                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // Appraisal operations using LINQ
        public List<Appraisal> GetAppraisalsByVehicle(int vehicleId)
        {
            return _context.Appraisals
                .Where(a => a.VehicleId == vehicleId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
        }

        public bool CreateAppraisal(Appraisal appraisal)
        {
            try
            {
                appraisal.CreatedAt = DateTime.UtcNow;
                _context.Appraisals.Add(appraisal);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Statistics using LINQ
        public int GetTotalUsers()
        {
            return _context.Users.Count();
        }

        public int GetTotalVehicles()
        {
            return _context.Vehicles.Count();
        }

        public int GetTotalListings()
        {
            return _context.Listings.Count();
        }

        public int GetActiveListingsCount()
        {
            return _context.Listings.Count(l => l.Status == "ACTIVE");
        }

        public decimal GetValuationRange(int listingId, out decimal minPrice, out decimal maxPrice)
        {
            // Uses function through LINQ
            var prices = _context.Database.SqlQuery<decimal>(
                "SELECT price_decimal FROM PriceHistory WHERE listing_id = @listingId ORDER BY captured_at DESC",
                new System.Data.SqlClient.SqlParameter("@listingId", listingId)
            ).Take(200).ToList();

            if (prices.Any())
            {
                minPrice = prices.Min();
                maxPrice = prices.Max();
                return prices.OrderBy(p => p).Skip(prices.Count / 2).First(); // Median
            }

            minPrice = 0;
            maxPrice = 0;
            return 0;
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}


