begin tran
   select Name, Slug, MarijuanaCoAUnc
     from Lab

   update Lab
     Set MarijuanaCoAUnc = 'NCTL Ohio CoA Template - PJLA.pdf'
   where Slug = 'NCTL'

   update Lab
     Set MarijuanaCoAUnc = 'NCTL Michigan CoA Template - PJLA.pdf'
   where Slug = 'NCTLM'

   select Name, Slug, MarijuanaCoAUnc
     from Lab

-- rollback
--commit