USE RehabilitationDB;
GO

CREATE TABLE COUNSELLORS(
	Counsellor_ID int IDENTITY(1, 1) PRIMARY KEY,
	FirstName varchar(30),
	LastName varchar(30),
	ContactNumber char(15),
	Email varchar(50),
	ID_Number char(13),
	Gender varchar(10)
);

GO

CREATE PROCEDURE addCounsellor
	@FirstName varchar(30), 
	@LastName varchar(30),
	@ContactNumber char(15),
	@Email varchar(50),
	@ID_Number char(13),
	@Gender varchar(10)
	
	AS
	BEGIN
		INSERT INTO COUNSELLORS(FirstName, LastName, ContactNumber, Email, ID_Number, Gender) 
		VALUES (@FirstName, @LastName, @ContactNumber, @Email, @ID_Number, @Gender)
	END;
GO

CREATE PROCEDURE deleteCounsellor
	@Counsellor_ID int

	AS
	BEGIN
		DELETE FROM COUNSELLORS 
		WHERE Counsellor_ID = @Counsellor_ID
	END;
GO

CREATE PROCEDURE updateCounsellor
    @Counsellor_ID int,
    @LastName varchar(30) = NULL,
    @ContactNumber char(15) = NULL,
    @Email varchar(50) = NULL
AS
BEGIN
    UPDATE COUNSELLORS
    SET 
    LastName = COALESCE(@LastName, LastName),
    ContactNumber = COALESCE(@ContactNumber, ContactNumber),
    Email = COALESCE(@Email, Email)
    WHERE Counsellor_ID = @Counsellor_ID;
END;
GO