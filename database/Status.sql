USE RehabilitationDB;
GO

CREATE TABLE STATUS(
	Status_ID int IDENTITY(1, 1) PRIMARY KEY,
	Case_ID int FOREIGN KEY REFERENCES GBVCASES(Case_ID), 
	Victim_ID int FOREIGN KEY REFERENCES VICTIMS(Victim_ID)
	ON DELETE CASCADE,
	ProgStage varchar(50),
	Prescription varchar(100)
);

GO



