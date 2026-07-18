USE RehabilitationDB
GO

CREATE TABLE APPOINTMENTS(
	Appointment_ID int IDENTITY(1, 1) PRIMARY KEY,
	Victim_ID int FOREIGN KEY REFERENCES VICTIMS(Victim_ID) ON DELETE CASCADE,
	Counsellor_ID int FOREIGN KEY REFERENCES COUNSELLORS(Counsellor_ID) ON DELETE CASCADE,
	AppointmentDate date
);

GO

CREATE PROCEDURE updateAppointment
	@Appointment_ID int,
	@AppointmentDate date = NULL,
	@Counsellor_ID int = NULL


AS 
BEGIN
UPDATE APPOINTMENTS SET
	AppointmentDate = COALESCE(@AppointmentDate, AppointmentDate),
    Counsellor_ID = COALESCE(@Counsellor_ID, CounsellorID) 
	WHERE  Appointment_ID = @Appointment_ID
END;

GO

CREATE PROCEDURE addAppointment
	@Victim_ID int,	
	@Counsellor_ID int = NULL,
	@AppointmentDate date = NULL

AS
BEGIN
INSERT INTO APPOINTMENTS (Victim_ID, Counsellor_ID, AppointmentDate) VALUES
(@Victim_ID, @Counsellor_ID, @AppointmentDate);
END;
GO

CREATE PROCEDURE deleteAppointment
	@Appointment_ID int

	AS
	BEGIN
		DELETE FROM APPOINTMENTS 
		WHERE Appointment_ID = @Appointment_ID
	END;
GO

