SELECT name, itemID, Distance
FROM dbo.Attractions, dbo.ItemAttractions
WHERE ItemID =25
ORDER BY name ASC;
