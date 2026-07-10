SELECT * FROM Users

-- Assign clubs in round-robin fashion to evenly distribute users
WITH NumberedUsers AS (
    SELECT 
        Id AS UserId,
        ROW_NUMBER() OVER (ORDER BY NEWID()) AS RowNum
    FROM Users
),
NumberedClubs AS (
    SELECT 
        Id AS ClubId,
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS ClubNum
    FROM Clubs
),
ClubCount AS (
    SELECT COUNT(*) AS TotalClubs FROM Clubs
),
UserClubAssignment AS (
    SELECT 
        nu.UserId,
        nc.ClubId,
        ((nu.RowNum - 1) % cc.TotalClubs) + 1 AS ClubAssignment
    FROM NumberedUsers nu
    CROSS JOIN ClubCount cc
    CROSS JOIN NumberedClubs nc
    WHERE nc.ClubNum = ((nu.RowNum - 1) % cc.TotalClubs) + 1
)
UPDATE Users
SET ClubId = uca.ClubId
FROM Users u
INNER JOIN UserClubAssignment uca ON u.Id = uca.UserId;

-- AGREGAR PUNTOS A LOS USUARIOS

UPDATE Users
SET Score = ABS(CHECKSUM(NEWID())) % 10000 + 1
-- This gives a random number between 1 and 20,000

--SELECT CAST(((RAND() * 200) + 1) * (RAND() * 100) AS INT)