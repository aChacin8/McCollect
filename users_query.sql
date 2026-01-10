CREATE TABLE dbo.Users (
	Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	FirstName NVARCHAR (150) NOT NULL,
	LastName NVARCHAR (150) NOT NULL,
	Email NVARCHAR (150) NOT NULL,
	PasswordHash NVARCHAR (250) NOT NULL,
	PhoneNumber NVARCHAR (20),
	Address NVARCHAR (250),
	WorkStartTime TIME,
	WorkEndTime TIME,
	Status INT NOT NULL,

	IsAdmin BIT DEFAULT 0,

	CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    DeactivatedAt DATETIME2 NULL
)

INSERT INTO dbo.Users (Id, FirstName, LastName, Email, PasswordHash, PhoneNumber, Address, WorkStartTime, WorkEndTime, Status, IsAdmin, CreatedAt, DeactivatedAt)
VALUES (NEWID(), 'Admin','Root','admin1@admin.com','$2a$11$9zYDpP8s9FJfDqzM8t9VnO4l8X9GzYq2cQvN8P1W9K5vYQ3l2X0J6', NULL, NULL, '00:00','23:50', 1, 1, SYSDATETIME(), NULL); --PasswordHash = Admin1*
