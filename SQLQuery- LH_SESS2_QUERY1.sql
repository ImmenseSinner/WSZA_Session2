SELECT title, NumberOfBeds, NumberOfBedrooms, capacity
FROM dbo.Items
WHERE NumberOfBedrooms > 1
ORDER BY Title ASC;

