USE [NewBornDb];

IF COL_LENGTH(N'dbo.[User]', N'FirstName') IS NULL
BEGIN
	ALTER TABLE dbo.[User] ADD FirstName NVARCHAR(100) NOT NULL CONSTRAINT DF_User_FirstName DEFAULT N'';
END;

IF COL_LENGTH(N'dbo.[User]', N'LastName') IS NULL
BEGIN
	ALTER TABLE dbo.[User] ADD LastName NVARCHAR(100) NOT NULL CONSTRAINT DF_User_LastName DEFAULT N'';
END;

IF COL_LENGTH(N'dbo.[User]', N'IsActive') IS NULL
BEGIN
	ALTER TABLE dbo.[User] ADD IsActive BIT NOT NULL CONSTRAINT DF_User_IsActive DEFAULT 1;
END;

IF COL_LENGTH(N'dbo.[User]', N'ProfileImage') IS NULL
BEGIN
	IF COL_LENGTH(N'dbo.[User]', N'ProfileImageBase64') IS NOT NULL
	BEGIN
		EXEC sys.sp_rename N'dbo.[User].ProfileImageBase64', N'ProfileImage', N'COLUMN';
	END
	ELSE
	BEGIN
		ALTER TABLE dbo.[User] ADD ProfileImage NVARCHAR(MAX) NULL;
	END
END;

--UPDATE dbo.[User]
--SET FirstName = Username
--WHERE FirstName = N'';
