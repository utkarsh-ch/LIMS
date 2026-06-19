begin tran

declare @labid int
set @labid = (select id from lab where slug = 'NCTLM')
 
 -- RPM
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 2,null,'Sunday','Friday','08:00',1,0

  -- Additional Tests
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Monday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Tuesday','Thursday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Wednesday','Friday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Thursday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Friday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Saturday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,0,'Sunday','Wednesday','19:00',1,0


    -- Additional Tests
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 4,1,'Sunday','Friday','08:00',1,0


      -- R&D
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Monday','Saturday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Tuesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Wednesday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Thursday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Friday','Thursday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Saturday','Saturday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 3,null,'Sunday','Saturday','19:00',1,0

   -- Infused Beverages
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 5,null,'Sunday','Friday','08:00',1,0


   -- Infused Edible
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 6,null,'Sunday','Friday','08:00',1,0


   -- Infused Non-edible
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 7,null,'Sunday','Friday','08:00',1,0


   -- Inhalable Compound Concentrate
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 8,null,'Sunday','Friday','08:00',1,0

  -- Inhalable Compound Concentrate (each)
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Wednesday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Thursday','Tuesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 9,null,'Sunday','Friday','08:00',1,0


   -- Inhalabale Concentrate
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Monday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Tuesday','Thursday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Wednesday','Friday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Thursday','Monday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Friday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Saturday','Wednesday','19:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 10,null,'Sunday','Wednesday','19:00',1,0


   -- Non-Solvent Concentrate
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Wednesday','Monday','11:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Thursday','Tuesday','11:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 11,null,'Sunday','Friday','08:00',1,0


   -- Vape Concentrate
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Wednesday','Monday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Thursday','Tuesday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 12,null,'Sunday','Friday','08:00',1,0


     -- Tinctures
 insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Monday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Tuesday','Saturday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Wednesday','Monday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Thursday','Tuesday','12:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Friday','Wednesday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Saturday','Friday','08:00',1,0

   insert into NeededBy(LabId, TestCategoryId, MicroSelected, [ReceivedDow],[NeededByDow], [NeededByTime], Active, Deleted)
  select @labid, 13,null,'Sunday','Friday','08:00',1,0

  -- rollback
  -- commit
