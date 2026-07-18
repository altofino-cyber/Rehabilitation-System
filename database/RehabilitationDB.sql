USE RehabilitationDB;
GO

CREATE TABLE VICTIMS(
	Victim_ID int IDENTITY(1, 1) PRIMARY KEY, 
	FirstName varchar(30), 
	LastName varchar(30),
	ID_Number char(13),
	Gender varchar(10),
	ContactNumber char(15),
	Email varchar(50),
	Nationality varchar(20)
	);
GO

CREATE PROCEDURE addVictim
	@FirstName varchar(30), 
	@LastName varchar(30),
	@ID_Number char(13),
	@Gender varchar(10),
	@ContactNumber char(15),
	@Email varchar(50),
	@Nationality varchar(20)

	AS
	BEGIN
		INSERT INTO VICTIMS (FirstName, LastName, ID_Number, Gender, ContactNumber, Email, Nationality) 
		VALUES (@FirstName, @LastName, @ID_Number, @Gender, @ContactNumber, @Email, @Nationality)
	END;
GO

CREATE PROCEDURE deleteVictim
	@Victim_ID int

	AS
	BEGIN
		DELETE FROM VICTIMS 
		WHERE Victim_ID = @Victim_ID
	END;
GO

CREATE PROCEDURE updateVictim
    @Victim_ID int,
    @LastName varchar(30) = NULL,
    @ContactNumber char(15) = NULL,
    @Email varchar(50) = NULL
AS
BEGIN
    UPDATE VICTIMS
    SET 
    LastName = COALESCE(@LastName, LastName),
    ContactNumber = COALESCE(@ContactNumber, ContactNumber),
    Email = COALESCE(@Email, Email)
    WHERE Victim_ID = @Victim_ID
END;
GO


		 



