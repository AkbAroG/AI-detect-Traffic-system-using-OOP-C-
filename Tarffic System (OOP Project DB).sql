create database Mytarffic;
use Mytarffic;
SELECT * FROM TrafficData ORDER BY Id DESC;

TRUNCATE TABLE TrafficData;

CREATE TABLE TrafficData
(
    Id INT IDENTITY PRIMARY KEY,
    Route NVARCHAR(50),
    Car INT,
    Bike INT,
    Truck INT,
    TukTuk INT,
    Cycle INT,
    Tempo INT,
    Density FLOAT,
    CreatedAt DATETIME DEFAULT GETDATE()
);
