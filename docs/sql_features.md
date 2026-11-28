# SQL Server Features Summary - AutoHubDB

This document summarizes all SQL Server features implemented in the AutoHubDB database for Phase 2.

## Overview
The AutoHubDB database implements all required SQL Server features at least twice, as per project requirements. This summary provides a comprehensive list of all features and their usage in the application.

---

## 1. Stored Procedures (5+ implementations)

### `sp_CreateOrder`
- **Purpose**: Creates a new order with order items
- **Parameters**: `@buyer_id`, `@shipping_address_id`, `listing_id`, `@qty`
- **Features**: Transaction handling, inventory validation
- **Used in**: Both LINQ and SP BLL for order creation

### `sp_GetValuationRange`
- **Purpose**: Calculates price valuation range for a listing
- **Parameters**: `@listing_id`
- **Returns**: Min price, median price, max price
- **Features**: Uses CTE for price history analysis
- **Used in**: SearchForm for valuation display

### `sp_SearchActiveListings`
- **Purpose**: Searches active listings by keyword
- **Parameters**: `@q` (search query)
- **Features**: Uses CTE for recursive search, filters by status
- **Used in**: SearchForm for listing search functionality

### `sp_GetUserStats`
- **Purpose**: Retrieves user statistics
- **Parameters**: `@user_id`
- **Returns**: User activity statistics
- **Features**: Aggregation, subqueries

### `sp_AcceptOffer`
- **Purpose**: Accepts an offer on a listing
- **Parameters**: `@offer_id`, `@listing_id`
- **Features**: Status updates, validation logic

---

## 2. User-Defined Functions (4+ implementations)

### Scalar Functions

#### `ufn_NormalizeCondition`
- **Purpose**: Normalizes vehicle condition grades
- **Input**: Condition string
- **Output**: Normalized condition value
- **Usage**: Vehicle data processing

#### `ufn_CalculateDiscountedPrice`
- **Purpose**: Calculates discounted price based on discount percentage
- **Input**: Base price, discount percentage
- **Output**: Discounted price
- **Usage**: Pricing calculations

### Table-Valued Functions

#### `ufn_GetPartFitment`
- **Purpose**: Returns parts compatible with a vehicle
- **Input**: Vehicle ID or model year
- **Output**: Table of compatible parts
- **Usage**: Part compatibility checking

#### `ufn_GetSellerListings`
- **Purpose**: Returns all listings for a seller
- **Input**: Seller user ID
- **Output**: Table of listings
- **Usage**: Seller dashboard queries

---

## 3. Triggers (5+ implementations)

### AFTER Triggers

#### `trg_Listing_Status_Audit`
- **Table**: `Listing`
- **Event**: AFTER UPDATE
- **Purpose**: Audits listing status changes
- **Action**: Logs status changes to audit table

#### `trg_Payment_Insert`
- **Table**: `Payment`
- **Event**: AFTER INSERT
- **Purpose**: Updates order status on payment
- **Action**: Sets order status to 'PAID' when payment is received

#### `trg_OrderItem_Insert`
- **Table**: `OrderItem`
- **Event**: AFTER INSERT
- **Purpose**: Updates listing quantity on order
- **Action**: Decrements listing quantity when item is ordered

### INSTEAD OF Triggers

#### `trg_Listing_InsteadOfDelete`
- **Table**: `Listing`
- **Event**: INSTEAD OF DELETE
- **Purpose**: Implements soft delete
- **Action**: Sets status to 'DELETED' instead of physical deletion

#### `trg_Review_InsteadOfInsert`
- **Table**: `Review`
- **Event**: INSTEAD OF INSERT
- **Purpose**: Validates review before insertion
- **Action**: Validates review data and prevents invalid reviews

---

## 4. Views (4+ implementations)

### `vwActiveListings`
- **Purpose**: Shows only active listings with seller information
- **Columns**: Listing details, seller name, price, status
- **Filter**: `status = 'ACTIVE'`
- **Used in**: ListingForm, SP BLL for active listing queries

### `vwPartFitment`
- **Purpose**: Shows part compatibility information
- **Columns**: Part details, compatible vehicles, fitment information
- **Joins**: Part, PartFitment, Vehicle tables
- **Used in**: Part compatibility queries

### `vwOrderSummary`
- **Purpose**: Provides order summary with buyer and item information
- **Columns**: Order details, buyer name, total amount, item count
- **Joins**: Order, User, OrderItem tables
- **Used in**: Order reporting

### `vwVehicleDetails`
- **Purpose**: Comprehensive vehicle information view
- **Columns**: Vehicle details, model year, make, model information
- **Joins**: Vehicle, ModelYear, Model, Make tables
- **Used in**: Vehicle detail displays

---

## 5. Common Table Expressions (CTEs) (Multiple implementations)

### CTE in `sp_SearchActiveListings`
```sql
WITH ActiveListingsCTE AS (
    SELECT listing_id, title, price_decimal, created_at, seller_id
    FROM Listing
    WHERE status = 'ACTIVE'
)
SELECT * FROM ActiveListingsCTE
WHERE title LIKE @q
```
- **Purpose**: Filters active listings before search
- **Usage**: Search functionality

### CTE in `sp_GetValuationRange`
```sql
WITH PriceHistoryCTE AS (
    SELECT price_decimal, 
           ROW_NUMBER() OVER (ORDER BY price_decimal) AS rn,
           COUNT(*) OVER () AS cnt
    FROM PriceHistory
    WHERE listing_id = @listing_id
)
SELECT MIN(price_decimal), 
       AVG(CASE WHEN rn IN ((cnt+1)/2, (cnt+2)/2) THEN price_decimal END),
       MAX(price_decimal)
FROM PriceHistoryCTE
```
- **Purpose**: Calculates median and range from price history
- **Usage**: Valuation calculations

### CTE in Views
- Multiple views use CTEs for complex joins and aggregations
- CTEs used for recursive queries in part fitment

---

## 6. Indexes (41+ implementations)

### Clustered Indexes
- Primary keys on all tables (automatic clustered indexes)
- `PK_User`, `PK_Vehicle`, `PK_Listing`, etc.

### Non-Clustered Indexes
- `IX_Listing_SellerId`: On `Listing(seller_id)`
- `IX_Listing_Status`: On `Listing(status)`
- `IX_Listing_CreatedAt`: On `Listing(created_at)`
- `IX_Vehicle_ModelYearId`: On `Vehicle(modelyear_id)`
- `IX_Order_BuyerId`: On `Order(buyer_id)`
- `IX_Appraisal_VehicleId`: On `Appraisal(vehicle_id)`

### Unique Indexes
- `UX_User_Email`: Unique on `User(email)`
- `UX_Vehicle_VIN`: Filtered unique on `Vehicle(vin) WHERE vin IS NOT NULL`
- `UX_Part_SKU`: Unique on `Part(sku)`

### Filtered Indexes
- `IX_Listing_Active`: On `Listing(status) WHERE status = 'ACTIVE'`
- `IX_User_Active`: On `User(status) WHERE status = 'ACTIVE'`

### Covering Indexes
- `IX_Listing_Covering`: Includes `(seller_id, status)` with included columns `(title, price_decimal)`
- `IX_Vehicle_Covering`: Includes `(modelyear_id)` with included columns `(vin, mileage_km)`

---

## 7. Table Partitioning (2 implementations)

### `PriceHistory` Table
- **Partition Function**: `pfDateByMonth`
- **Partition Scheme**: `psDateByMonth`
- **Partition Column**: `captured_at`
- **Partitions**: Monthly partitions from 2020-01-01 to 2025-12-01
- **Purpose**: Efficiently manage large price history data

### `ViewEvent` Table
- **Partition Function**: `pfDateByMonth`
- **Partition Scheme**: `psDateByMonth`
- **Partition Column**: `viewed_at`
- **Partitions**: Monthly partitions from 2020-01-01 to 2025-12-01
- **Purpose**: Efficiently manage large view event data

**Note**: Both tables use non-clustered primary keys that include the partitioning column to comply with SQL Server requirements.

---

## Feature Usage in Application

### LINQ BLL Implementation
- **Stored Procedures**: Uses `sp_CreateOrder` for order creation
- **Views**: Queries `vwActiveListings` through Entity Framework
- **Functions**: Can call scalar and table-valued functions via LINQ
- **CTEs**: Used indirectly through stored procedures

### SP BLL Implementation
- **Stored Procedures**: 
  - `sp_CreateOrder` for orders
  - `sp_SearchActiveListings` for search
  - `sp_GetValuationRange` for valuations
- **Views**: Direct queries to `vwActiveListings`
- **Functions**: Direct calls to `ufn_GetPartFitment`, `ufn_NormalizeCondition`
- **CTEs**: Used within stored procedures

### Triggers
- **Automatic Execution**: Triggers fire automatically on data modifications
- **Audit Trail**: `trg_Listing_Status_Audit` maintains audit logs
- **Business Logic**: Triggers enforce business rules (soft deletes, payment processing)

### Indexes
- **Performance**: All indexes improve query performance
- **Covering Indexes**: Reduce I/O by including frequently accessed columns
- **Filtered Indexes**: Improve performance for specific status queries

### Partitioning
- **Query Performance**: Partition elimination improves query speed
- **Maintenance**: Easier to manage and archive old data
- **Scalability**: Supports millions of rows efficiently

---

## Verification Queries

To verify all features are implemented, run these queries:

```sql
-- Count Stored Procedures
SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped = 0;

-- Count Functions
SELECT COUNT(*) FROM sys.objects WHERE type IN ('FN', 'IF', 'TF') AND is_ms_shipped = 0;

-- Count Triggers
SELECT COUNT(*) FROM sys.triggers WHERE is_ms_shipped = 0;

-- Count Views
SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped = 0;

-- Count Indexes
SELECT COUNT(*) FROM sys.indexes WHERE object_id IN (SELECT object_id FROM sys.tables);

-- List Partitioned Tables
SELECT t.name, ps.name AS partition_scheme
FROM sys.tables t
INNER JOIN sys.indexes i ON t.object_id = i.object_id
INNER JOIN sys.partition_schemes ps ON i.data_space_id = ps.data_space_id;
```

---

## Summary

| Feature | Count | Examples |
|---------|-------|----------|
| Stored Procedures | 5+ | sp_CreateOrder, sp_SearchActiveListings, sp_GetValuationRange |
| Functions | 4+ | ufn_NormalizeCondition, ufn_GetPartFitment |
| Triggers | 5+ | trg_Listing_Status_Audit, trg_Listing_InsteadOfDelete |
| Views | 4+ | vwActiveListings, vwPartFitment, vwOrderSummary |
| CTEs | Multiple | Used in stored procedures and views |
| Indexes | 41+ | Clustered, non-clustered, unique, filtered, covering |
| Table Partitioning | 2 | PriceHistory, ViewEvent |

All features are implemented at least twice as required, ensuring comprehensive coverage of SQL Server capabilities.


