-- Test proximity query: Find locations near Cape Town city center
PRINT '';
PRINT 'Test Query: Locations within 5km of Cape Town city center:';
DECLARE @TestLocation geography = geography::Point(-33.9737, 18.4513, 4326);

SELECT TOP 10
    ID,
    FirstName,
    LastName,
    Bio,
    IsVerified,
    Skills,
    LocationName,
    Latitude,
    Longitude,
    ROUND(Location.STDistance(@TestLocation), 2) AS DistanceInMeters
FROM Locations
inner join Workers On Locations.UserId = Workers.UserId
WHERE Location.STDistance(@TestLocation) <= 20000
ORDER BY Location.STDistance(@TestLocation);



GO
