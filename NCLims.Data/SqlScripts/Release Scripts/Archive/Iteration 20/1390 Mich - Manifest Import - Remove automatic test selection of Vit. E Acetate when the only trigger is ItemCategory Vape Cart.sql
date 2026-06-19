/*
*   Do not run this script.  It is the wrong fix for the story.
*/

--delete pp from PanelPanel pp
-- join panel pcp on pp.ChildPanelId = pcp.Id
-- join panel ppp on pp.ParentPanelId = ppp.Id
-- where ParentPanelId = (select id from panel where slug = 'VAPE') and ppp.LabId = (select id from Lab where slug = 'NCTLM')
-- and pp.ChildPanelId = (select id from panel where slug = 'VEA')