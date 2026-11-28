using System.Collections.Generic;
using AutoHubApp.Models;

namespace AutoHubApp.Interfaces
{
    public interface IBusinessLogic
    {
        // User operations
        List<User> GetAllUsers();
        User GetUserById(int userId);
        bool CreateUser(User user);
        bool UpdateUser(User user);

        // Vehicle operations
        List<Vehicle> GetAllVehicles();
        Vehicle GetVehicleById(int vehicleId);
        List<Vehicle> GetVehiclesByModelYear(int modelYearId);
        bool CreateVehicle(Vehicle vehicle);

        // Listing operations
        List<Listing> GetAllListings();
        List<Listing> GetActiveListings();
        Listing GetListingById(int listingId);
        List<Listing> SearchListings(string searchTerm);
        bool CreateListing(Listing listing);
        bool UpdateListingStatus(int listingId, string status);

        // Part operations
        List<Part> GetAllParts();
        Part GetPartById(int partId);
        List<Part> GetPartsByCategory(int categoryId);

        // Order operations
        List<Order> GetAllOrders();
        Order GetOrderById(int orderId);
        bool CreateOrder(int buyerId, int shippingAddressId, int listingId, int quantity);

        // Appraisal operations
        List<Appraisal> GetAppraisalsByVehicle(int vehicleId);
        bool CreateAppraisal(Appraisal appraisal);

        // Statistics and analytics
        int GetTotalUsers();
        int GetTotalVehicles();
        int GetTotalListings();
        int GetActiveListingsCount();
        decimal GetValuationRange(int listingId, out decimal minPrice, out decimal maxPrice);
    }
}


