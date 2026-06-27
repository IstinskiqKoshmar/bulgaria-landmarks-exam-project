CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT NOT NULL,
    Icon TEXT NOT NULL,
    Color TEXT NOT NULL,
    IsActive INTEGER NOT NULL
);

CREATE TABLE Regions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    CenterCity TEXT NOT NULL,
    Area TEXT NOT NULL,
    Description TEXT NOT NULL,
    IsActive INTEGER NOT NULL
);

CREATE TABLE Landmarks (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    CategoryId INTEGER NOT NULL,
    RegionId INTEGER NOT NULL,
    ShortDescription TEXT NOT NULL,
    Details TEXT NOT NULL,
    Location TEXT NOT NULL,
    WorkingHours TEXT NOT NULL,
    EntranceFee TEXT NOT NULL,
    IsFreeEntry INTEGER NOT NULL,
    IsChildFriendly INTEGER NOT NULL,
    BestSeason TEXT NOT NULL,
    TransportInfo TEXT NOT NULL,
    Tips TEXT NOT NULL,
    Latitude REAL NOT NULL,
    Longitude REAL NOT NULL,
    Rating REAL NOT NULL,
    VisitDurationHours INTEGER NOT NULL,
    ImageLabel TEXT NOT NULL,
    FOREIGN KEY(CategoryId) REFERENCES Categories(Id),
    FOREIGN KEY(RegionId) REFERENCES Regions(Id)
);

CREATE TABLE RoutePlans (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    RegionName TEXT NOT NULL,
    Duration TEXT NOT NULL,
    Description TEXT NOT NULL,
    Stops TEXT NOT NULL,
    SuitableFor TEXT NOT NULL,
    EstimatedBudget TEXT NOT NULL
);

CREATE TABLE FavoritePlaces (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PlanNumber TEXT NOT NULL UNIQUE,
    LandmarkId INTEGER NOT NULL,
    VisitorName TEXT NOT NULL,
    Email TEXT NOT NULL,
    PlannedVisitDate TEXT NOT NULL,
    Status TEXT NOT NULL,
    Notes TEXT NOT NULL,
    CreatedOn TEXT NOT NULL,
    FOREIGN KEY(LandmarkId) REFERENCES Landmarks(Id)
);
