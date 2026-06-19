
select slug, scalefactor
from panel

begin tran

update panel
set scalefactor = 1
where slug = 'MYCO'

select slug, scalefactor
from panel

--rollback
--commit



