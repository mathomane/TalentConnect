-- Script to add computed geography column and spatial index to Locations table

USE WeCareDB; -- Replace with your actual database name
GO

-- Add the computed geography column if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Locations]') AND name = 'Location')
BEGIN
    ALTER TABLE [dbo].[Locations] 
    ADD [Location] AS geography::Point([Latitude], [Longitude], 4326) PERSISTED;
    PRINT 'Geography column "Location" added successfully.';
END
ELSE
BEGIN
    PRINT 'Geography column "Location" already exists.';
END
GO

-- Create spatial index if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.indexes WHERE name = 'SIndx_Locations_Location' AND object_id = OBJECT_ID(N'[dbo].[Locations]'))
BEGIN
    CREATE SPATIAL INDEX SIndx_Locations_Location 
    ON [dbo].[Locations]([Location])
    USING GEOGRAPHY_GRID
    WITH (
        GRIDS = (
            LEVEL_1 = MEDIUM,
            LEVEL_2 = MEDIUM,
            LEVEL_3 = MEDIUM,
            LEVEL_4 = MEDIUM
        ),
        CELLS_PER_OBJECT = 16
    );
    PRINT 'Spatial index "SIndx_Locations_Location" created successfully.';
END
ELSE
BEGIN
    PRINT 'Spatial index "SIndx_Locations_Location" already exists.';
END
GO

