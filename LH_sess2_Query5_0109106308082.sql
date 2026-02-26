SELECT Name, ItemID, DurationOnFoot
FROM dbo.itemattractions, dbo.services
WHERE DurationOnFoot < 70;
