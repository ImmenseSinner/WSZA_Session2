SELECT 
  title,
  capacity,
  price,
  price * capacity AS [Maximum Cost Per Night]
FROM dbo.Items
JOIN dbo.ItemPrices ON ItemID = ItemID
ORDER BY title ASC;