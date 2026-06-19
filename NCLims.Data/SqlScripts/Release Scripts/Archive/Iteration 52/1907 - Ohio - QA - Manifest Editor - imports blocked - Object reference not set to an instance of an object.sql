/* Don't run this.  The PreAndPostSQlCompare.sql script and Redgate SqlCompare will do this instead 
 */


-- =============================================
-- Author:		Utkarsh Choudhary
-- Create date: 28 Aug 2023
-- Description:	Update stateId column on the basis of Labid
-- =============================================
--CREATE OR ALTER TRIGGER Trigger_InsertUpdateStateId
--   ON  Manifest 
--   AFTER INSERT, UPDATE
--AS 
--BEGIN

--	SET NOCOUNT ON;

--	   UPDATE m
--	   SET StateId = l.StateId
--	   FROM Manifest m 
--	   INNER JOIN inserted i on i.Id = m.Id
--	   INNER JOIN Lab l on l.Id = i.LabId 

--END

--Go

--update manifest
--set stateid = stateid

--alter table Manifest alter column stateid int not null

