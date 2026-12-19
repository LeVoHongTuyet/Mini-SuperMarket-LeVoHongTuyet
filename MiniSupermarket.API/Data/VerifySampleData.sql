USE MocGardenDb;
GO

SELECT N'Users' AS Entity, COUNT(*) AS [RowCount] FROM dbo.Users
UNION ALL SELECT N'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT N'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT N'Customers', COUNT(*) FROM dbo.Customers
UNION ALL SELECT N'Orders', COUNT(*) FROM dbo.Orders
UNION ALL SELECT N'OrderDetails', COUNT(*) FROM dbo.OrderDetails;

SELECT UserId, Username, FullName, Role, IsActive FROM dbo.Users ORDER BY UserId;
SELECT * FROM dbo.Categories ORDER BY CategoryId;
SELECT p.ProductId, p.Barcode, p.ProductName, c.CategoryName, p.Price, p.StockQuantity, p.Unit
FROM dbo.Products p JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
ORDER BY p.ProductId;
SELECT * FROM dbo.Customers ORDER BY CustomerId;
SELECT o.OrderId, o.OrderCode, o.OrderDate, c.CustomerName, u.Username, o.TotalAmount, o.Status
FROM dbo.Orders o
JOIN dbo.Customers c ON c.CustomerId = o.CustomerId
JOIN dbo.Users u ON u.UserId = o.UserId
ORDER BY o.OrderId;
SELECT d.OrderDetailId, o.OrderCode, p.ProductName, d.Quantity, d.Unit, d.UnitPrice, d.LineTotal
FROM dbo.OrderDetails d
JOIN dbo.Orders o ON o.OrderId = d.OrderId
JOIN dbo.Products p ON p.ProductId = d.ProductId
ORDER BY d.OrderDetailId;

-- Kết quả phải trống: không có hóa đơn sai tổng tiền.
SELECT o.OrderId, o.TotalAmount, COALESCE(SUM(d.LineTotal), 0) AS DetailTotal
FROM dbo.Orders o LEFT JOIN dbo.OrderDetails d ON d.OrderId = o.OrderId
GROUP BY o.OrderId, o.TotalAmount
HAVING o.TotalAmount <> COALESCE(SUM(d.LineTotal), 0);
