-- Filling SamplePanel Neededby with parent Sample Neededby

update sp
    set sp.NeededBy = s.NeededBy
  from SamplePanel sp
  join Sample s on sp.SampleId = s.Id
