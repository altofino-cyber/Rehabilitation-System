SELECT v.FirstName, v.LastName, c.CaseType
                             FROM VICTIMS v
                             INNER JOIN STATUS s ON v.Victim_ID = s.Victim_ID
                             INNER JOIN GBVCASES c ON s.Case_ID = c.Case_ID
                             WHERE c.CaseType = @CaseType

SELECT V.FirstName, V.LastName, C.ProgStage
                             FROM VICTIMS V
                             INNER JOIN STATUS C ON V.Victim_ID = C.Victim_ID
                             WHERE C.ProgStage = @Status
