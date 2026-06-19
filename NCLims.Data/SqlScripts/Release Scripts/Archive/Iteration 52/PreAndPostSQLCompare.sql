
/* 
 * StateId is being added as a foreign key to the Manifest table with a trigger to keep it up to date. 
 * But Redgate cannot add it because it will cause an FK violation, because StateId has no actual values (besides the default of 0).
 * The following steps disable the FK Constraint on the local DB before you run Sql Compare.  Then they hit the manifest table to cause
 * the trigger to update all the proper StateId values.  Then they restore the FK constraint.
 *
 * Read the steps carefully so you run them on the proper DB.
 */

 
-------------------- Before SQL Compare -----------------------------
-- Step 1: Run this on local DB before using Redgate on Azure DB.
ALTER TABLE [dbo].[Manifest] DROP CONSTRAINT IF EXISTS FK_Manifest_State_StateId;

----------------------- SQL Compare  ----------------------------
-- Step 2: Update Schema on Azure using Sql Compare between local DB and Azure DB

------------------------ After SQL Compare  --------------------------------

-- Step 3: Run this on Azure DB after Sql Compare
update [dbo].[Manifest]
set StateId = StateId 

-- Step 4: Run this on Azure DB
-- Step 5: Run this on Local DB
ALTER TABLE [dbo].[Manifest]  WITH CHECK ADD  CONSTRAINT [FK_Manifest_State_StateId] FOREIGN KEY([StateId])
REFERENCES [dbo].[State] ([Id])
GO
ALTER TABLE [dbo].[Manifest] CHECK CONSTRAINT [FK_Manifest_State_StateId]
GO


