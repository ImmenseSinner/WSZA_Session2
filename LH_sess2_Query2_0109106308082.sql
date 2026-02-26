SELECT title, NumberOfBeds, NumberOfBedrooms, capacity, Price
FROM dbo.Items, dbo.itemprices
WHERE price >= 150
ORDER BY Title ASC;

