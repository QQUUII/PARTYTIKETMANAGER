CREATE DATABASE IF NOT EXISTS PartyTicketManager
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE PartyTicketManager;

CREATE TABLE IF NOT EXISTS AspNetRoles (
  Id varchar(255) NOT NULL,
  Name varchar(256) NULL,
  NormalizedName varchar(256) NULL,
  ConcurrencyStamp longtext NULL,
  PRIMARY KEY (Id),
  UNIQUE KEY RoleNameIndex (NormalizedName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS AspNetUsers (
  Id varchar(255) NOT NULL,
  UserName varchar(256) NULL,
  NormalizedUserName varchar(256) NULL,
  Email varchar(256) NULL,
  NormalizedEmail varchar(256) NULL,
  EmailConfirmed tinyint(1) NOT NULL DEFAULT 0,
  PasswordHash longtext NULL,
  SecurityStamp longtext NULL,
  ConcurrencyStamp longtext NULL,
  PhoneNumber longtext NULL,
  PhoneNumberConfirmed tinyint(1) NOT NULL DEFAULT 0,
  TwoFactorEnabled tinyint(1) NOT NULL DEFAULT 0,
  LockoutEnd datetime(6) NULL,
  LockoutEnabled tinyint(1) NOT NULL DEFAULT 0,
  AccessFailedCount int NOT NULL DEFAULT 0,
  PRIMARY KEY (Id),
  UNIQUE KEY UserNameIndex (NormalizedUserName),
  KEY EmailIndex (NormalizedEmail)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS AspNetRoleClaims (
  Id int NOT NULL AUTO_INCREMENT,
  RoleId varchar(255) NOT NULL,
  ClaimType longtext NULL,
  ClaimValue longtext NULL,
  PRIMARY KEY (Id),
  KEY IX_AspNetRoleClaims_RoleId (RoleId),
  CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId
    FOREIGN KEY (RoleId) REFERENCES AspNetRoles (Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS AspNetUserClaims (
  Id int NOT NULL AUTO_INCREMENT,
  UserId varchar(255) NOT NULL,
  ClaimType longtext NULL,
  ClaimValue longtext NULL,
  PRIMARY KEY (Id),
  KEY IX_AspNetUserClaims_UserId (UserId),
  CONSTRAINT FK_AspNetUserClaims_AspNetUsers_UserId
    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS AspNetUserLogins (
  LoginProvider varchar(255) NOT NULL,
  ProviderKey varchar(255) NOT NULL,
  ProviderDisplayName longtext NULL,
  UserId varchar(255) NOT NULL,
  PRIMARY KEY (LoginProvider, ProviderKey),
  KEY IX_AspNetUserLogins_UserId (UserId),
  CONSTRAINT FK_AspNetUserLogins_AspNetUsers_UserId
    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS AspNetUserRoles (
  UserId varchar(255) NOT NULL,
  RoleId varchar(255) NOT NULL,
  PRIMARY KEY (UserId, RoleId),
  KEY IX_AspNetUserRoles_RoleId (RoleId),
  CONSTRAINT FK_AspNetUserRoles_AspNetRoles_RoleId
    FOREIGN KEY (RoleId) REFERENCES AspNetRoles (Id) ON DELETE CASCADE,
  CONSTRAINT FK_AspNetUserRoles_AspNetUsers_UserId
    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS AspNetUserTokens (
  UserId varchar(255) NOT NULL,
  LoginProvider varchar(255) NOT NULL,
  Name varchar(255) NOT NULL,
  Value longtext NULL,
  PRIMARY KEY (UserId, LoginProvider, Name),
  CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId
    FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS Tables (
  Id int NOT NULL AUTO_INCREMENT,
  TableNumber varchar(50) NOT NULL,
  Capacity int NOT NULL,
  Location varchar(200) NULL,
  CreatedBy varchar(255) NULL,
  CreatedAt datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  Status varchar(20) NOT NULL DEFAULT 'active',
  PRIMARY KEY (Id),
  UNIQUE KEY IX_Tables_TableNumber (TableNumber),
  KEY IX_Tables_CreatedBy (CreatedBy),
  CONSTRAINT CK_Tables_Capacity_Positive CHECK (Capacity > 0),
  CONSTRAINT FK_Tables_AspNetUsers_CreatedBy
    FOREIGN KEY (CreatedBy) REFERENCES AspNetUsers (Id) ON DELETE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS Tickets (
  Id int NOT NULL AUTO_INCREMENT,
  QrCode varchar(500) NOT NULL,
  GuestName varchar(100) NOT NULL,
  GuestPhone varchar(20) NOT NULL,
  GuestEmail varchar(100) NOT NULL,
  TableId int NOT NULL,
  CreatedBy varchar(255) NULL,
  CreatedAt datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  CheckInStatus varchar(20) NOT NULL DEFAULT 'pending',
  CheckedInAt datetime(6) NULL,
  CheckedInBy varchar(255) NULL,
  Note varchar(500) NULL,
  PRIMARY KEY (Id),
  UNIQUE KEY IX_Tickets_QrCode (QrCode),
  KEY IX_Tickets_TableId (TableId),
  KEY IX_Tickets_CreatedBy (CreatedBy),
  KEY IX_Tickets_CheckedInBy (CheckedInBy),
  CONSTRAINT FK_Tickets_Tables_TableId
    FOREIGN KEY (TableId) REFERENCES Tables (Id) ON DELETE RESTRICT,
  CONSTRAINT FK_Tickets_AspNetUsers_CreatedBy
    FOREIGN KEY (CreatedBy) REFERENCES AspNetUsers (Id) ON DELETE NO ACTION,
  CONSTRAINT FK_Tickets_AspNetUsers_CheckedInBy
    FOREIGN KEY (CheckedInBy) REFERENCES AspNetUsers (Id) ON DELETE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS TableOccupancyLogs (
  Id int NOT NULL AUTO_INCREMENT,
  TableId int NOT NULL,
  ActualPeopleCount int NOT NULL,
  UpdatedBy varchar(255) NULL,
  UpdatedAt datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (Id),
  KEY IX_TableOccupancyLogs_TableId (TableId),
  KEY IX_TableOccupancyLogs_UpdatedBy (UpdatedBy),
  CONSTRAINT FK_TableOccupancyLogs_Tables_TableId
    FOREIGN KEY (TableId) REFERENCES Tables (Id) ON DELETE CASCADE,
  CONSTRAINT FK_TableOccupancyLogs_AspNetUsers_UpdatedBy
    FOREIGN KEY (UpdatedBy) REFERENCES AspNetUsers (Id) ON DELETE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp) VALUES
('af338a73-3b28-4691-bff5-d0511e56929e', 'IT', 'IT', 'af338a73-3b28-4691-bff5-d0511e56929e'),
('ff3c7a23-cd40-44fb-b100-f8c14187d89d', 'SalesManager', 'SALESMANAGER', 'ff3c7a23-cd40-44fb-b100-f8c14187d89d'),
('1df8d203-e50f-427e-98ba-85d77958ab32', 'SaleStaff', 'SALESTAFF', '1df8d203-e50f-427e-98ba-85d77958ab32'),
('b81463c3-49f1-49e2-8636-97e22b851365', 'FBManager', 'FBMANAGER', 'b81463c3-49f1-49e2-8636-97e22b851365'),
('ca8cfc3b-514e-496e-a719-efdf2b9f9a17', 'FBStaff', 'FBSTAFF', 'ca8cfc3b-514e-496e-a719-efdf2b9f9a17'),
('be7957fe-ec1a-400e-ab29-51d22435e6ba', 'Checker', 'CHECKER', 'be7957fe-ec1a-400e-ab29-51d22435e6ba'),
('f37d3790-ddf4-45f6-8ad7-a19ad7d93a96', 'Guest', 'GUEST', 'f37d3790-ddf4-45f6-8ad7-a19ad7d93a96');

INSERT IGNORE INTO AspNetUsers (
  Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
  PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumberConfirmed,
  TwoFactorEnabled, LockoutEnabled, AccessFailedCount
) VALUES (
  '1684d7a1-617f-4a72-87ca-10cb3cf02df9',
  'admin@party.com',
  'ADMIN@PARTY.COM',
  'admin@party.com',
  'ADMIN@PARTY.COM',
  1,
  'AQAAAAIAAYagAAAAEMF60YybUoqu7Is0zGys91AUH3cR+spzWlbh8o73A1G3m2zQA1spwSf9N7Q8ClPtsg==',
  '398fa0ab-5c84-4e19-accc-efa375992df1',
  '1684d7a1-617f-4a72-87ca-10cb3cf02df9',
  0,
  0,
  1,
  0
);

INSERT IGNORE INTO AspNetUserRoles (UserId, RoleId) VALUES
('1684d7a1-617f-4a72-87ca-10cb3cf02df9', 'af338a73-3b28-4691-bff5-d0511e56929e');
