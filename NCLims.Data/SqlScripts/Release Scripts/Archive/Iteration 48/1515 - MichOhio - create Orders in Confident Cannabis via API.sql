declare @labIdOhio int = (select id from lab where slug = 'NCTL')
declare @labIdMich int = (select id from lab where slug = 'NCTLM')
declare @stateIdOhio int = (select id from state where Abbreviation = 'OH')
declare @stateIdMich int = (select id from state where Abbreviation = 'MI')

BEGIN TRAN

------ Insert master data into CCSampleType and CCSampleCategory tables -------


INSERT [dbo].[CcSampleCategory] ([CcId], [Name], [DefaultCcSampleProductionMethodId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (1, N'Plant', 1, CAST(N'2023-05-25T20:37:11.6503078' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:12.2933333' AS DateTime2))

INSERT [dbo].[CcSampleCategory] ([CcId], [Name], [DefaultCcSampleProductionMethodId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (2, N'Concentrates & Extracts', 1, CAST(N'2023-05-25T20:37:11.6503474' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:12.2933333' AS DateTime2))

INSERT [dbo].[CcSampleCategory] ([CcId], [Name], [DefaultCcSampleProductionMethodId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (3, N'Ingestible', 1, CAST(N'2023-05-25T20:37:11.6503847' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:12.2933333' AS DateTime2))

INSERT [dbo].[CcSampleCategory] ([CcId], [Name], [DefaultCcSampleProductionMethodId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (4, N'Topical', 1, CAST(N'2023-05-25T20:37:11.6504151' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:12.2933333' AS DateTime2))

INSERT [dbo].[CcSampleCategory] ([CcId], [Name], [DefaultCcSampleProductionMethodId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (5, N'Other', 1, CAST(N'2023-05-25T20:37:11.6449782' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:12.2933333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (1, N'Flower - Cured', 1, CAST(N'2023-05-25T20:37:18.5227241' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (2, N'Leaf - Fresh', 1, CAST(N'2023-05-25T20:37:18.5214883' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (3, N'Root', 1, CAST(N'2023-05-25T20:37:18.5214710' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (4, N'Trim', 1, CAST(N'2023-05-25T20:37:18.5214530' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (5, N'Stem/Stalk', 1, CAST(N'2023-05-25T20:37:18.5209795' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (6, N'Sprouts', 1, CAST(N'2023-05-25T20:37:18.5215067' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (7, N'Other', 1, CAST(N'2023-05-25T20:37:18.5215622' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))

INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (8, N'Hash - Oil', 2, CAST(N'2023-05-25T20:37:18.5215790' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (9, N'Hash - Hard', 2, CAST(N'2023-05-25T20:37:18.5215968' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (10, N'Wax', 2, CAST(N'2023-05-25T20:37:18.5228984' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (11, N'Shatter', 2, CAST(N'2023-05-25T20:37:18.5228819' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (12, N'Kief', 2, CAST(N'2023-05-25T20:37:18.5228655' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (13, N'RSO', 2, CAST(N'2023-05-25T20:37:18.5228485' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (14, N'Other', 2, CAST(N'2023-05-25T20:37:18.5216147' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (15, N'Baked Goods', 3, CAST(N'2023-05-25T20:37:18.5216316' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (16, N'Hard Lozenge', 3, CAST(N'2023-05-25T20:37:18.5221633' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (17, N'Soft Chew', 3, CAST(N'2023-05-25T20:37:18.5221835' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (18, N'Chocolate', 3, CAST(N'2023-05-25T20:37:18.5216483' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (19, N'Solid Fats (Butter, Sat Fats)', 3, CAST(N'2023-05-25T20:37:18.5216667' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (20, N'Beverage', 3, CAST(N'2023-05-25T20:37:18.5216970' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (21, N'Capsule', 3, CAST(N'2023-05-25T20:37:18.5217153' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (22, N'Other', 3, CAST(N'2023-05-25T20:37:18.5219457' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (23, N'Lotion', 4, CAST(N'2023-05-25T20:37:18.5219678' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (24, N'Salve', 4, CAST(N'2023-05-25T20:37:18.5219965' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (25, N'Other', 4, CAST(N'2023-05-25T20:37:18.5220425' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (26, N'Tincture', 3, CAST(N'2023-05-25T20:37:18.5217344' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (27, N'Clone', 1, CAST(N'2023-05-25T20:37:18.5214289' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (28, N'Air', 5, CAST(N'2023-05-25T20:37:18.5220603' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (29, N'Water', 5, CAST(N'2023-05-25T20:37:18.5220836' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (30, N'Soil', 5, CAST(N'2023-05-25T20:37:18.5221025' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (31, N'Swabs', 5, CAST(N'2023-05-25T20:37:18.5221235' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (32, N'Other', 5, CAST(N'2023-05-25T20:37:18.5221430' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (33, N'Live Resin', 2, CAST(N'2023-05-25T20:37:18.5228167' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (34, N'Rosin', 2, CAST(N'2023-05-25T20:37:18.5227961' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (35, N'Press', 2, CAST(N'2023-05-25T20:37:18.5227730' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (36, N'Sugar Wax', 2, CAST(N'2023-05-25T20:37:18.5227572' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (37, N'Caviar', 2, CAST(N'2023-05-25T20:37:18.5227398' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (38, N'Hash - Ice Water', 2, CAST(N'2023-05-25T20:37:18.5229148' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (39, N'Crumble', 2, CAST(N'2023-05-25T20:37:18.5227090' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (40, N'Seed', 1, CAST(N'2023-05-25T20:37:18.5215242' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (41, N'Moon Rock', 1, CAST(N'2023-05-25T20:37:18.5215423' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (42, N'Suppository', 3, CAST(N'2023-05-25T20:37:18.5217775' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.5733333' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (43, N'Syrup/Honey', 3, CAST(N'2023-05-25T20:37:18.5218259' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (44, N'Ice Cream', 3, CAST(N'2023-05-25T20:37:18.5218714' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (45, N'Liquid Fats (Oils)', 3, CAST(N'2023-05-25T20:37:18.5219107' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (46, N'Cannabinoid Isolate', 2, CAST(N'2023-05-25T20:37:18.5226932' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (47, N'Transdermal Patch', 4, CAST(N'2023-05-25T20:37:18.5220216' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (48, N'Full Extract Cannabis Oil', 2, CAST(N'2023-05-25T20:37:18.5226775' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (49, N'Distillate', 2, CAST(N'2023-05-25T20:37:18.5226612' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (50, N'Crystalline Solid', 2, CAST(N'2023-05-25T20:37:18.5226461' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (51, N'Industrial Hemp', 5, CAST(N'2023-05-25T20:37:18.5222023' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (52, N'Preroll', 1, CAST(N'2023-05-25T20:37:18.5222225' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (53, N'Enhanced/Infused Preroll', 1, CAST(N'2023-05-25T20:37:18.5225813' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (54, N'Bottle Rinse', 5, CAST(N'2023-05-25T20:37:18.5222434' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (55, N'Popcorn Buds', 1, CAST(N'2023-05-25T20:37:18.5222708' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (56, N'Sugar Leaf', 1, CAST(N'2023-05-25T20:37:18.5223021' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (57, N'Body Oil', 4, CAST(N'2023-05-25T20:37:18.5223746' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (58, N'Bath Salts', 4, CAST(N'2023-05-25T20:37:18.5224144' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (59, N'Soap', 4, CAST(N'2023-05-25T20:37:18.5224366' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (60, N'Live Rosin', 2, CAST(N'2023-05-25T20:37:18.5226315' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (61, N'Diamonds', 2, CAST(N'2023-05-25T20:37:18.5226167' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (62, N'Orally-Dissolving Product', 3, CAST(N'2023-05-25T20:37:18.5224569' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (63, N'Fresh Frozen', 1, CAST(N'2023-05-25T20:37:18.5224816' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (64, N'Biomass', 1, CAST(N'2023-05-25T20:37:18.5225020' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (65, N'Flower - Wet', 1, CAST(N'2023-05-25T20:37:18.5225170' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (66, N'Flower - Uncured', 1, CAST(N'2023-05-25T20:37:18.5225347' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (67, N'Hemp', 1, CAST(N'2023-05-25T20:37:18.5225560' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (68, N'Sauce', 2, CAST(N'2023-05-25T20:37:18.5226010' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (69, N'Batter/Badder', 2, CAST(N'2023-05-25T20:37:18.5230002' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (70, N'Vape - Oil', 2, CAST(N'2023-05-25T20:37:18.5229321' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (71, N'Honeycomb', 2, CAST(N'2023-05-25T20:37:18.5229827' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (72, N'Budder', 2, CAST(N'2023-05-25T20:37:18.5229660' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (73, N'Crude', 2, CAST(N'2023-05-25T20:37:18.5229493' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (74, N'Vape Hardware', 5, CAST(N'2023-05-25T20:37:18.5230197' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (75, N'Flower/Trim - Mixed', 1, CAST(N'2023-05-25T20:37:18.5230381' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (76, N'Emulsion', 2, CAST(N'2023-05-25T20:37:18.5230936' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (77, N'Tarantula', 2, CAST(N'2023-05-25T20:37:18.5230740' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (78, N'Caviar Preroll', 2, CAST(N'2023-05-25T20:37:18.5230557' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (79, N'Infused/Enhanced Preroll', 2, CAST(N'2023-05-25T20:37:18.5231301' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))
 
INSERT [dbo].[CCSampleType] ([CcId], [Name], [CcSampleCategoryId], [CreatedOn], [ModifiedBy], [ModifiedOn]) VALUES (80, N'Cannagars/Cannarillos', 1, CAST(N'2023-05-25T20:37:18.5231116' AS DateTime2), NULL, CAST(N'2023-05-25T20:37:18.6066667' AS DateTime2))


-------------------------------------------------------------------------------



--- Updation of CC Test package Ids against Panels -----

UPDATE Panel SET CcTestPackageId =39140 WHERE Slug = 'PPM' and LabId= @labIdOhio  

UPDATE Panel SET CcTestPackageId =39144 WHERE Slug = 'NSMI' and LabId= @labIdOhio  

UPDATE Panel SET CcTestPackageId =39145 WHERE Slug = 'NSPNPT' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =77433 WHERE Slug = 'PPPT' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =39143 WHERE Slug = 'SBMI' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =39141 WHERE Slug = 'SBPNPT' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42261 WHERE Slug = 'POT' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42264 WHERE Slug = 'FM' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42267 WHERE Slug = 'HM' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42265 WHERE Slug = 'MICRO' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42262 WHERE Slug = 'MC' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42266 WHERE Slug = 'MYCO' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42268 WHERE Slug = 'PEST' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42263 WHERE Slug = 'WA' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =42269 WHERE Slug = 'RSA' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =39159 WHERE Slug = 'TERPS' and LabId= @labIdOhio

UPDATE Panel SET CcTestPackageId =79681 WHERE Slug = 'CRA' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =82913 WHERE Slug = 'RPM' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107727 WHERE Slug = 'BEV' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107728 WHERE Slug = 'EDIBLE' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107729 WHERE Slug = 'NONEDIBLE' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107731 WHERE Slug = 'COMBO' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107732 WHERE Slug = 'CONC' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107733 WHERE Slug = 'NSC' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =107734 WHERE Slug = 'VAPE' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79688 WHERE Slug = 'MICRO' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79682 WHERE Slug = 'HM' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79687 WHERE Slug = 'WA' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79686 WHERE Slug = 'FM' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79684 WHERE Slug = 'TERPS' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79685 WHERE Slug = 'RSA' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79681 WHERE Slug = 'CRGC' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79680 WHERE Slug = 'POT' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79680 WHERE Slug = 'POT' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79681 WHERE Slug = 'CRLC' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79681 WHERE Slug = 'CRLC1' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79681 WHERE Slug = 'CRLC2' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79689 WHERE Slug = 'VEA' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79730 WHERE Slug = 'HOM' and LabId= @labIdMich

UPDATE Panel SET CcTestPackageId =79739 WHERE Slug = 'MYCO' and LabId= @labIdMich 

----------------------------------------------------------------------------------------

---- Updation of CC Test Package Ids against Test Categories ------

Update TestCategory set CcTestPackageId=39139 Where Name='Dispensary Plant Material' and StateId = @stateIdOhio
Update TestCategory set CcTestPackageId=39144 Where Name='Non-Solvent Marijuana Ingredient' and StateId = @stateIdOhio
Update TestCategory set CcTestPackageId=39145 Where Name='Non-Solvent Product (Not Previously Tested)' and StateId = @stateIdOhio
Update TestCategory set CcTestPackageId=77433 Where Name='Processed Product (Previously Tested)' and StateId = @stateIdOhio
Update TestCategory set CcTestPackageId=39140 Where Name='Processor Plant Material' and StateId = @stateIdOhio
Update TestCategory set CcTestPackageId=39143 Where Name='Solvent Based Marijuana Ingredient' and StateId = @stateIdOhio
Update TestCategory set CcTestPackageId=39141 Where Name='Solvent Based Product (Not Previously Tested)' and StateId = @stateIdOhio

Update TestCategory set CcTestPackageId=82913 Where Name='Raw Plant Material' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107727 Where Name='Infused Beverages' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107728 Where Name='Infused Edible' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107729 Where Name='Infused Non-Edible' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107731 Where Name='Inhalable Compound Concentrate' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107731 Where Name='Inhalable Compound Concentrate (each)' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107732 Where Name='Inhalable Concentrate' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107733 Where Name='Non-Solvent Concentrate' and StateId = @stateIdMich
Update TestCategory set CcTestPackageId=107734 Where Name='Vape Concentrate' and StateId = @stateIdMich

----------------------------------------------------------------------------------


--------- Updation of CCSampleTypeId in ItemCategory table ---------


UPDATE ItemCategory SET CcSampleTypeId =14 WHERE Name = 'Bulk Concentrate' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Bulk Edible' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Bulk Flower/Buds' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =21 WHERE Name = 'Capsule for Oral Administration' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Edible for Oral Administration' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Environmental' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =23 WHERE Name = 'Lotion/Cream' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId = 70 WHERE Name = 'Metered Oil or Solid for Vaporization' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Oil for Oral Administration' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =25 WHERE Name = 'Ointment for Topical Administration' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Other' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =14 WHERE Name = 'Recalled Concentrate' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =40 WHERE Name = 'Seeds' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Shake/Trim' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Shake/Trim (By Strain)' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =26 WHERE Name = 'Tinctures for Oral Administration' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =47 WHERE Name = 'Transdermal Patches' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Buds' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =1 WHERE Name = 'Buds (prepackaged)' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =14 WHERE Name = 'Concentrate' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =14 WHERE Name = 'Concentrate (Each)' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Environmental' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Gas' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'HEMP - Concentrate' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Infused Liquid' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Infused Liquid (each)' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Infused Non-Edible Liquid' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Infused Non-Edible Solid' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Infused-Edible' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Inhalable Compound Concentrate' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Inhalable Compound Concentrate (each)' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =12 WHERE Name = 'Kief' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Other' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Shake/Trim' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Shake/Trim (by strain)' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Shake/Trim (prepackaged)' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =70 WHERE Name = 'Vape Cart' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Wet Whole Plants' and StateId= @stateIdMich

UPDATE ItemCategory SET CcSampleTypeId =14 WHERE Name = 'Metered Oil or Solid for Vaporization' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =32 WHERE Name = 'Bulk Kief' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =7 WHERE Name = 'Plant Material for Vaporization' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =22 WHERE Name = 'Sublingual for Oral Administration' and StateId= @stateIdOhio

UPDATE ItemCategory SET CcSampleTypeId =25 WHERE Name = 'Lotion/Cream for Topical Administration' and StateId= @stateIdOhio

----------------------------------------------------------------------------------

--------- Insert Data into LabLicense table ---------

insert into LabLicense (Active,Deleted,Name,LicenseNumber,StateId,LabId,CreatedOn,ClientLicenseCategoryId,CCLabLicenseId)
values (1,0,'','',@stateIdOhio,@labIdOhio,GETDATE(),1,10162)

----------------------------------------------------------------------------------

--------- Updation of CCLabLicenseId in LabLicense table ---------

UPDATE LabLicense SET CCLabLicenseId =80362 WHERE LicenseNumber='AU-SC-000114' and StateId=@stateIdMich

UPDATE LabLicense SET CCLabLicenseId =24321 WHERE LicenseNumber='SC-000019' and StateId=@stateIdMich

--------------------------


----------- Update DefaultCcSampleProductionMethodId in CCSampleCategory table ---------------

update CcSampleCategory set DefaultCcSampleProductionMethodId=99
where Name='Plant'

update CcSampleCategory set DefaultCcSampleProductionMethodId=98
where Name='Concentrates & Extracts'

update CcSampleCategory set DefaultCcSampleProductionMethodId=97
where Name='Ingestible'

update CcSampleCategory set DefaultCcSampleProductionMethodId=96
where Name='Topical'

update CcSampleCategory set DefaultCcSampleProductionMethodId=95
where Name='Other'

----------------------------------------------------

-- commit
-- rollback
