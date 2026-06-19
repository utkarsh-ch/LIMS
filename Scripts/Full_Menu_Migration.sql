-- =====================================================
-- Full Menu Items Migration Script
-- Migrates ALL static React menu items to database-driven navigation
-- Target: XImport database, xNavMenuItems table
-- =====================================================

-- Clear existing Main menu items to prevent duplicates
DELETE FROM [XImport].[dbo].[xNavMenuItems] 
WHERE MenuKey = 'Main';

-- Insert top-level menu items
INSERT INTO [XImport].[dbo].[xNavMenuItems] 
(MenuKey, Name, PageTitle, Url, UrlArgs, Icon, [Order], Value, SpecialProcessingMethod, SpecialProcessingArgs, ParentNavMenuItemId)
VALUES 
-- Receiving (parent)
('Main', 'Receiving', 'Receiving', NULL, NULL, 'Icons.Regular.Size16.Inbox', 100, NULL, NULL, NULL, NULL),

-- Reporting
('Main', 'Reporting', 'Reporting', '/client/reporting', NULL, 'Icons.Regular.Size16.DataBarVertical', 200, NULL, NULL, NULL, NULL),

-- Prep - Pending (this was already in the database from the summary, but including for completeness)
('Main', 'Prep - Pending', 'Prep - Pending', '/client/prep-pending', NULL, 'Icons.Regular.Size16.Beaker', 300, NULL, NULL, NULL, NULL),

-- Analysis-Pending
('Main', 'Analysis-Pending', 'Analysis-Pending', '/client/analysis-pending', NULL, 'Icons.Regular.Size16.Bug', 400, NULL, NULL, NULL, NULL),

-- Primary Review-Pending
('Main', 'Primary Review-Pending', 'Primary Review-Pending', '/client/primary-review-pending', NULL, 'Icons.Regular.Size16.DocumentSearch', 500, NULL, NULL, NULL, NULL),

-- Admin (parent)
('Main', 'Admin', 'Administration', NULL, NULL, 'Icons.Regular.Size16.Settings', 600, NULL, NULL, NULL, NULL);

-- Get parent IDs for child items
DECLARE @ReceivingParentId INT;
DECLARE @AdminParentId INT;

SELECT @ReceivingParentId = NavMenuItemId FROM [XImport].[dbo].[xNavMenuItems] WHERE MenuKey = 'Main' AND Name = 'Receiving' AND ParentNavMenuItemId IS NULL;
SELECT @AdminParentId = NavMenuItemId FROM [XImport].[dbo].[xNavMenuItems] WHERE MenuKey = 'Main' AND Name = 'Admin' AND ParentNavMenuItemId IS NULL;

-- Insert Receiving child menu items
INSERT INTO [XImport].[dbo].[xNavMenuItems] 
(MenuKey, Name, PageTitle, Url, UrlArgs, Icon, [Order], Value, SpecialProcessingMethod, SpecialProcessingArgs, ParentNavMenuItemId)
VALUES 
('Main', 'Import Manifest from Metrc', 'Import Manifest from Metrc', '/client/receiving/import-metrc', NULL, NULL, 110, NULL, NULL, NULL, @ReceivingParentId),
('Main', 'Import Manifest from FILE', 'Import Manifest from FILE', '/client/receiving/import-file', NULL, NULL, 120, NULL, NULL, NULL, @ReceivingParentId),
('Main', 'Current Manifests', 'Current Manifests', '/client/receiving/current-manifests', NULL, NULL, 130, NULL, NULL, NULL, @ReceivingParentId),
('Main', 'Manifest Archive', 'Manifest Archive', '/client/receiving/manifest-archive', NULL, NULL, 140, NULL, NULL, NULL, @ReceivingParentId);

-- Insert Admin child menu items
INSERT INTO [XImport].[dbo].[xNavMenuItems] 
(MenuKey, Name, PageTitle, Url, UrlArgs, Icon, [Order], Value, SpecialProcessingMethod, SpecialProcessingArgs, ParentNavMenuItemId)
VALUES 
-- Dashboard
('Main', 'Dashboard', 'Admin Dashboard', '/client/admin', NULL, 'Icons.Regular.Size16.Home', 610, NULL, NULL, NULL, @AdminParentId),

-- SOP Management
('Main', 'Prep Batch SOPs', 'Prep Batch SOP Management', '/client/admin/prep-batch-sop', NULL, 'Icons.Regular.Size16.Beaker', 620, NULL, NULL, NULL, @AdminParentId),
('Main', 'Analytical Batch SOPs', 'Analytical Batch SOP Management', '/client/admin/analytical-batch-sop', NULL, 'Icons.Regular.Size16.TestTube', 630, NULL, NULL, NULL, @AdminParentId),

-- Compound Management
('Main', 'Compound Management', 'Compound Management', '/client/admin/compound-management', NULL, 'Icons.Regular.Size16.Beaker', 640, NULL, NULL, NULL, @AdminParentId),
('Main', 'CC Compound Management', 'Confident Cannabis Compound Management', '/client/admin/cc-compound-management', NULL, 'Icons.Regular.Size16.Beaker', 650, NULL, NULL, NULL, @AdminParentId),

-- System Configuration
('Main', 'DB Enum Management', 'Database Enum Management', '/client/admin/db-enum-management', NULL, 'Icons.Regular.Size16.DataBarVertical', 660, NULL, NULL, NULL, @AdminParentId),
('Main', 'File Parser Management', 'File Parser Management', '/client/admin/file-parser-management', NULL, 'Icons.Regular.Size16.DocumentSearch', 670, NULL, NULL, NULL, @AdminParentId),
('Main', 'Navigation Menu Management', 'Navigation Menu Management', '/client/admin/nav-menu-management', NULL, 'Icons.Regular.Size16.ClipboardTaskList', 680, NULL, NULL, NULL, @AdminParentId),

-- Testing Configuration
('Main', 'Panel Management', 'Panel Management', '/client/admin/panel-management', NULL, 'Icons.Regular.Size16.Box', 690, NULL, NULL, NULL, @AdminParentId),
('Main', 'Item Type Management', 'Item Type Management', '/client/admin/item-type-management', NULL, 'Icons.Regular.Size16.BoxMultiple', 700, NULL, NULL, NULL, @AdminParentId),

-- Lab Assets
('Main', 'Instrument Management', 'Instrument Management', '/client/admin/instrument-management', NULL, 'Icons.Regular.Size16.Settings', 710, NULL, NULL, NULL, @AdminParentId),
('Main', 'Lab Asset Vendors', 'Lab Asset Vendor Management', '/client/admin/lab-asset-vendors', NULL, 'Icons.Regular.Size16.Package', 720, NULL, NULL, NULL, @AdminParentId),
('Main', 'Lab Asset Types', 'Lab Asset Type Management', '/client/admin/lab-asset-types', NULL, 'Icons.Regular.Size16.BoxArchive', 730, NULL, NULL, NULL, @AdminParentId),
('Main', 'Purchased Reagent Lab Assets', 'Purchased Reagent Lab Asset Management', '/client/admin/purchased-reagent-lab-assets', NULL, 'Icons.Regular.Size16.Archive', 740, NULL, NULL, NULL, @AdminParentId),

-- Other Admin Items
('Main', 'Needed By Management', 'Needed By Management', '/client/admin/needed-by-management', NULL, 'Icons.Regular.Size16.ClipboardTaskList', 750, NULL, NULL, NULL, @AdminParentId),
('Main', 'Panel Group Management', 'Panel Group Management', '/client/admin/panel-group-management', NULL, 'Icons.Regular.Size16.BoxMultiple', 760, NULL, NULL, NULL, @AdminParentId),
('Main', 'Test Category Management', 'Test Category Management', '/client/admin/test-category-management', NULL, 'Icons.Regular.Size16.CheckmarkCircle', 770, NULL, NULL, NULL, @AdminParentId),

-- Client Management
('Main', 'Client Management', 'Client Management', '/client/admin/clients', NULL, 'Icons.Regular.Size16.Mail', 780, NULL, NULL, NULL, @AdminParentId),
('Main', 'Client License Categories', 'Client License Category Management', '/client/admin/client-license-category', NULL, 'Icons.Regular.Size16.Receipt', 790, NULL, NULL, NULL, @AdminParentId),
('Main', 'Client License Types', 'Client License Type Management', '/client/admin/client-license-type', NULL, 'Icons.Regular.Size16.Receipt', 800, NULL, NULL, NULL, @AdminParentId),

-- Sample Configuration
('Main', 'Potency Category Management', 'Potency Category Management', '/client/admin/potency-category-management', NULL, 'Icons.Regular.Size16.DataBarVertical', 810, NULL, NULL, NULL, @AdminParentId),
('Main', 'Control Sample Specifications', 'Control Sample Specification Management', '/client/admin/control-sample-specification-management', NULL, 'Icons.Regular.Size16.CheckmarkCircle', 820, NULL, NULL, NULL, @AdminParentId);

-- =====================================================
-- Verification Query
-- =====================================================
/*
SELECT 
    nm.NavMenuItemId,
    nm.MenuKey,
    nm.Name,
    nm.PageTitle,
    nm.Url,
    nm.Icon,
    nm.[Order],
    nm.ParentNavMenuItemId,
    p.Name as ParentName
FROM [XImport].[dbo].[xNavMenuItems] nm
LEFT JOIN [XImport].[dbo].[xNavMenuItems] p ON nm.ParentNavMenuItemId = p.NavMenuItemId
WHERE nm.MenuKey = 'Main' 
ORDER BY nm.[Order];
*/

-- =====================================================
-- Instructions for deploying to production:
-- 1. Execute this script on the XImport database
-- 2. Run the synchronization process that copies from xNavMenuItems to NavMenuItem
-- 3. The React application will automatically load the menu from the database
-- =====================================================