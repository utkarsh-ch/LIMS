-- =====================================================
-- Admin Menu Items Migration Script
-- Migrates static React admin menu items to database-driven navigation
-- Target: XImport database, xNavMenuItems table
-- =====================================================

-- NOTE: This script uses Lab='NCTL' for North Coast Testing Laboratory
-- Adjust the Lab value as needed for your environment
begin tran
--rollback
--commit

-- Clear existing admin menu items and their children to prevent duplicates
DELETE FROM [XImport].[dbo].[xNavMenuItems] 
WHERE MenuKey = 'Main' 
  AND Lab = 'NCTL'
  AND (Name = 'Admin' OR ParentSlug = 'admin');

-- Insert Admin parent menu item
INSERT INTO [XImport].[dbo].[xNavMenuItems] 
(MenuKey, Name, Slug, PageTitle, Url, UrlArgs, Icon, [Order], SpecialProcessingMethod, SpecialProcessingArgs, ParentSlug, Lab)
VALUES 
('Main', 'Admin', 'admin', 'Administration', NULL, NULL, 'Icons.Regular.Size16.Settings', 600, NULL, NULL, NULL, 'NCTL');

-- Insert Admin child menu items
INSERT INTO [XImport].[dbo].[xNavMenuItems] 
(MenuKey, Name, Slug, PageTitle, Url, UrlArgs, Icon, [Order], SpecialProcessingMethod, SpecialProcessingArgs, ParentSlug, Lab)
VALUES 
-- Dashboard
('Main', 'Dashboard', 'admin-dashboard', 'Admin Dashboard', '/client/admin', NULL, 'Icons.Regular.Size16.Home', 610, NULL, NULL, 'admin', 'NCTL'),

-- SOP Management
('Main', 'Prep Batch SOPs', 'prep-batch-sop', 'Prep Batch SOP Management', '/client/admin/prep-batch-sop', NULL, 'Icons.Regular.Size16.Beaker', 620, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Analytical Batch SOPs', 'analytical-batch-sop', 'Analytical Batch SOP Management', '/client/admin/analytical-batch-sop', NULL, 'Icons.Regular.Size16.TestTube', 630, NULL, NULL, 'admin', 'NCTL'),

-- Compound Management
('Main', 'Compound Management', 'compound-management', 'Compound Management', '/client/admin/compound-management', NULL, 'Icons.Regular.Size16.Beaker', 640, NULL, NULL, 'admin', 'NCTL'),
('Main', 'CC Compound Management', 'cc-compound-management', 'Confident Cannabis Compound Management', '/client/admin/cc-compound-management', NULL, 'Icons.Regular.Size16.Beaker', 650, NULL, NULL, 'admin', 'NCTL'),

-- System Configuration
('Main', 'DB Enum Management', 'db-enum-management', 'Database Enum Management', '/client/admin/db-enum-management', NULL, 'Icons.Regular.Size16.DataBarVertical', 660, NULL, NULL, 'admin', 'NCTL'),
('Main', 'File Parser Management', 'file-parser-management', 'File Parser Management', '/client/admin/file-parser-management', NULL, 'Icons.Regular.Size16.DocumentSearch', 670, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Navigation Menu Management', 'nav-menu-management', 'Navigation Menu Management', '/client/admin/nav-menu-management', NULL, 'Icons.Regular.Size16.ClipboardTaskList', 680, NULL, NULL, 'admin', 'NCTL'),

-- Testing Configuration
('Main', 'Panel Management', 'panel-management', 'Panel Management', '/client/admin/panel-management', NULL, 'Icons.Regular.Size16.Box', 690, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Item Type Management', 'item-type-management', 'Item Type Management', '/client/admin/item-type-management', NULL, 'Icons.Regular.Size16.BoxMultiple', 700, NULL, NULL, 'admin', 'NCTL'),

-- Lab Assets
('Main', 'Instrument Management', 'instrument-management', 'Instrument Management', '/client/admin/instrument-management', NULL, 'Icons.Regular.Size16.Settings', 710, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Lab Asset Vendors', 'lab-asset-vendors', 'Lab Asset Vendor Management', '/client/admin/lab-asset-vendors', NULL, 'Icons.Regular.Size16.Package', 720, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Lab Asset Types', 'lab-asset-types', 'Lab Asset Type Management', '/client/admin/lab-asset-types', NULL, 'Icons.Regular.Size16.BoxArchive', 730, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Purchased Reagent Lab Assets', 'purchased-reagent-lab-assets', 'Purchased Reagent Lab Asset Management', '/client/admin/purchased-reagent-lab-assets', NULL, 'Icons.Regular.Size16.Archive', 740, NULL, NULL, 'admin', 'NCTL'),

-- Other Admin Items
('Main', 'Needed By Management', 'needed-by-management', 'Needed By Management', '/client/admin/needed-by-management', NULL, 'Icons.Regular.Size16.ClipboardTaskList', 750, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Panel Group Management', 'panel-group-management', 'Panel Group Management', '/client/admin/panel-group-management', NULL, 'Icons.Regular.Size16.BoxMultiple', 760, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Test Category Management', 'test-category-management', 'Test Category Management', '/client/admin/test-category-management', NULL, 'Icons.Regular.Size16.CheckmarkCircle', 770, NULL, NULL, 'admin', 'NCTL'),

-- Client Management
('Main', 'Client Management', 'client-management', 'Client Management', '/client/admin/clients', NULL, 'Icons.Regular.Size16.Mail', 780, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Client License Categories', 'client-license-category', 'Client License Category Management', '/client/admin/client-license-category', NULL, 'Icons.Regular.Size16.Receipt', 790, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Client License Types', 'client-license-type', 'Client License Type Management', '/client/admin/client-license-type', NULL, 'Icons.Regular.Size16.Receipt', 800, NULL, NULL, 'admin', 'NCTL'),

-- Sample Configuration
('Main', 'Potency Category Management', 'potency-category-management', 'Potency Category Management', '/client/admin/potency-category-management', NULL, 'Icons.Regular.Size16.DataBarVertical', 810, NULL, NULL, 'admin', 'NCTL'),
('Main', 'Control Sample Specifications', 'control-sample-specification-management', 'Control Sample Specification Management', '/client/admin/control-sample-specification-management', NULL, 'Icons.Regular.Size16.CheckmarkCircle', 820, NULL, NULL, 'admin', 'NCTL');

-- =====================================================
-- Verification Query
-- =====================================================
/*
SELECT 
    nm.MenuKey,
    nm.Name,
    nm.Slug,
    nm.PageTitle,
    nm.Url,
    nm.Icon,
    nm.[Order],
    nm.ParentSlug,
    nm.Lab,
    p.Name as ParentName
FROM [XImport].[dbo].[xNavMenuItems] nm
LEFT JOIN [XImport].[dbo].[xNavMenuItems] p ON nm.ParentSlug = p.Slug AND p.Lab = nm.Lab
WHERE nm.MenuKey = 'Main' 
  AND nm.Lab = 'NCTL'
  AND (nm.Name = 'Admin' OR nm.ParentSlug = 'admin')
ORDER BY nm.[Order];
*/