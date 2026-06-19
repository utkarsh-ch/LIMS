Begin Tran
-- Commit
DECLARE @LabId int = (Select Id from lab where slug='NCTL')
DECLARE @TestCategoryId int = (Select Id from TestCategory where Name='Dispensary Plant Material')

INSERT INTO NeededBy(
    LabId, TestCategoryId, MicroSelected, ReceivedDOW, NeededByDOW, NeededByTime,
    CreatedOn, Active, Deleted, IsEarlyStart
)
VALUES
(@LabId, @TestCategoryId, NULL, 'Monday',    'Wednesday', '23:59', getdate(), 1, 0, 1),
(@LabId, @TestCategoryId, NULL, 'Tuesday',   'Thursday',  '23:59', getdate(), 1, 0, 1),
(@LabId, @TestCategoryId, NULL, 'Wednesday', 'Friday',    '23:59', getdate(), 1, 0, 1),
(@LabId, @TestCategoryId, NULL, 'Thursday',  'Monday',    '23:59', getdate(), 1, 0, 1),
(@LabId, @TestCategoryId, NULL, 'Friday',    'Monday',   '23:59', getdate(), 1, 0, 1),
(@LabId, @TestCategoryId, NULL, 'Saturday',  'Tuesday',   '23:59', getdate(), 1, 0, 1);