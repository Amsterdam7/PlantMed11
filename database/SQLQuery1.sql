CREATE DATABASE PlantMedDb;
GO

USE PlantMedDb;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
    ProfileImagePath NVARCHAR(255) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE Plants (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PlantName NVARCHAR(120) NOT NULL,
    ScientificName NVARCHAR(150) NOT NULL,
    Family NVARCHAR(100) NULL,
    Description NVARCHAR(MAX) NOT NULL,
    MedicinalUses NVARCHAR(MAX) NOT NULL,
    PreparationMethod NVARCHAR(MAX) NULL,
    CultivationTips NVARCHAR(MAX) NULL,
    HarvestingGuide NVARCHAR(MAX) NULL,
    EthicalSourcingInfo NVARCHAR(MAX) NULL,
    ImagePath NVARCHAR(255) NULL,
    IsPublished BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
GO

CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL
);
GO

CREATE TABLE PlantCategories (
    PlantId INT NOT NULL,
    CategoryId INT NOT NULL,
    CONSTRAINT PK_PlantCategories PRIMARY KEY (PlantId, CategoryId),
    CONSTRAINT FK_PlantCategories_Plants FOREIGN KEY (PlantId) REFERENCES Plants(Id) ON DELETE CASCADE,
    CONSTRAINT FK_PlantCategories_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE CASCADE
);
GO

CREATE TABLE Articles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    ArticleType NVARCHAR(50) NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    ImagePath NVARCHAR(255) NULL,
    IsPublished BIT NOT NULL DEFAULT 1,
    PublishedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE Comments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Content NVARCHAR(MAX) NOT NULL,
    UserId INT NOT NULL,
    PlantId INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Comments_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comments_Plants FOREIGN KEY (PlantId) REFERENCES Plants(Id) ON DELETE CASCADE
);
GO

CREATE TABLE ActivityLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Action NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_ActivityLogs_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO

USE master;
GO
DROP DATABASE PlantMedDb;
GO

USE master;
GO
ALTER DATABASE PlantMedDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
DROP DATABASE PlantMedDb;
GO


USE PlantMedDb;
GO

--------------------------------------------------
-- USERS
--------------------------------------------------
INSERT INTO Users (FullName, Email, PasswordHash, Role, ProfileImagePath, CreatedAt)
VALUES
('PlantMed Administrator', 'admin@plantmed.local', 'HASHED_PASSWORD_PLACEHOLDER', 'Admin', '/uploads/profiles/admin.jpg', DATEADD(DAY, -7, SYSUTCDATETIME())),
('Maria Santos', 'maria.santos@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/maria.jpg', DATEADD(DAY, -6, SYSUTCDATETIME())),
('John Reyes', 'john.reyes@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/john.jpg', DATEADD(DAY, -6, SYSUTCDATETIME())),
('Angela Cruz', 'angela.cruz@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/angela.jpg', DATEADD(DAY, -5, SYSUTCDATETIME())),
('Kevin Dela Pena', 'kevin.delapena@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/kevin.jpg', DATEADD(DAY, -5, SYSUTCDATETIME())),
('Sofia Lim', 'sofia.lim@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/sofia.jpg', DATEADD(DAY, -4, SYSUTCDATETIME())),
('Daniel Flores', 'daniel.flores@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/daniel.jpg', DATEADD(DAY, -3, SYSUTCDATETIME())),
('Nicole Ramos', 'nicole.ramos@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/nicole.jpg', DATEADD(DAY, -2, SYSUTCDATETIME()));
GO

--------------------------------------------------
-- CATEGORIES
--------------------------------------------------
INSERT INTO Categories (Name)
VALUES
('Herbal Medicine'),
('Respiratory Care'),
('Digestive Health'),
('Skin Care'),
('Immune Support'),
('Cultivation'),
('Ethical Sourcing'),
('Traditional Use');
GO

--------------------------------------------------
-- PLANTS
--------------------------------------------------
INSERT INTO Plants
(
    PlantName, ScientificName, Family, Description, MedicinalUses,
    PreparationMethod, CultivationTips, HarvestingGuide, EthicalSourcingInfo,
    ImagePath, IsPublished, CreatedAt, UpdatedAt
)
VALUES
('Lagundi', 'Vitex negundo', 'Lamiaceae',
 'A well-known medicinal shrub used in traditional Filipino herbal practices.',
 'Commonly associated with relief for cough, colds, and mild respiratory discomfort.',
 'Leaves are often prepared as decoction or herbal tea following proper guidance.',
 'Grow in full sun with well-drained soil and moderate watering.',
 'Harvest mature leaves only and avoid damaging young shoots.',
 'Harvest sustainably and avoid stripping all leaves from one plant.',
 '/uploads/plants/lagundi.jpg', 1, DATEADD(DAY, -7, SYSUTCDATETIME()), DATEADD(DAY, -2, SYSUTCDATETIME())),

('Sambong', 'Blumea balsamifera', 'Asteraceae',
 'An aromatic medicinal shrub widely used in herbal traditions.',
 'Traditionally used in wellness practices related to urinary health and body balance.',
 'Leaves may be dried or boiled depending on intended traditional preparation.',
 'Needs warm climate, sunlight, and moist but well-drained soil.',
 'Pick healthy leaves in the morning once the plant is established.',
 'Encourage backyard cultivation instead of wild overharvesting.',
 '/uploads/plants/sambong.jpg', 1, DATEADD(DAY, -6, SYSUTCDATETIME()), DATEADD(DAY, -1, SYSUTCDATETIME())),

('Tsaang Gubat', 'Ehretia microphylla', 'Boraginaceae',
 'A small shrub commonly used in local herbal remedies.',
 'Often associated with traditional support for stomach discomfort and digestive wellness.',
 'Leaves are usually washed and prepared as tea.',
 'Thrives in tropical climate with regular pruning.',
 'Harvest only mature leaves and keep the shrub healthy.',
 'Cultivate in home gardens when possible.',
 '/uploads/plants/tsaang-gubat.jpg', 1, DATEADD(DAY, -6, SYSUTCDATETIME()), NULL),

('Akapulko', 'Senna alata', 'Fabaceae',
 'A flowering medicinal plant recognized in community herbal use.',
 'Traditionally linked to skin care applications.',
 'Leaves may be crushed or prepared externally with proper traditional reference.',
 'Prefers sunny areas and fertile soil.',
 'Select healthy leaves and avoid overcutting branches.',
 'Use cultivated sources whenever available.',
 '/uploads/plants/akapulko.jpg', 1, DATEADD(DAY, -5, SYSUTCDATETIME()), DATEADD(DAY, -1, SYSUTCDATETIME())),

('Yerba Buena', 'Clinopodium douglasii', 'Lamiaceae',
 'A fragrant creeping herb valued for traditional household use.',
 'Commonly associated with comfort measures for pain and mild body discomfort.',
 'Leaves are often steeped or crushed depending on folk use.',
 'Grows well in partial sun with moist soil.',
 'Trim lightly to encourage regrowth.',
 'Do not uproot entire patches during harvest.',
 '/uploads/plants/yerba-buena.jpg', 1, DATEADD(DAY, -5, SYSUTCDATETIME()), NULL),

('Bayabas', 'Psidium guajava', 'Myrtaceae',
 'A fruit tree whose leaves are also used in traditional plant medicine.',
 'Often associated with cleansing and skin-related traditional uses.',
 'Leaves are commonly boiled and cooled before traditional external use.',
 'Grow in sunny spaces with regular watering while young.',
 'Harvest healthy leaves sparingly from mature branches.',
 'Avoid excessive pruning during repeated collection.',
 '/uploads/plants/bayabas.jpg', 1, DATEADD(DAY, -4, SYSUTCDATETIME()), NULL),

('Ampalaya', 'Momordica charantia', 'Cucurbitaceae',
 'A climbing vine known both as a vegetable and a traditional medicinal plant.',
 'Traditionally associated with wellness support in blood sugar management practices.',
 'Fruit and leaves are prepared according to culinary or herbal guidance.',
 'Provide trellis support and full sunlight.',
 'Harvest fruits regularly to encourage new growth.',
 'Use pesticide-free home cultivation when possible.',
 '/uploads/plants/ampalaya.jpg', 1, DATEADD(DAY, -3, SYSUTCDATETIME()), NULL),

('Malunggay', 'Moringa oleifera', 'Moringaceae',
 'A nutrient-rich tree widely used in food and traditional wellness.',
 'Often associated with nutrition support and general wellness.',
 'Leaves may be cooked fresh or dried depending on use.',
 'Thrives in warm weather and tolerates dry conditions once established.',
 'Harvest young leaves and branches carefully.',
 'Promote sustainable backyard planting.',
 '/uploads/plants/malunggay.jpg', 1, DATEADD(DAY, -2, SYSUTCDATETIME()), DATEADD(DAY, -1, SYSUTCDATETIME())),

('Oregano', 'Plectranthus amboinicus', 'Lamiaceae',
 'A fleshy aromatic herb commonly grown in home gardens.',
 'Traditionally used for cough and throat discomfort in household remedies.',
 'Leaves are often crushed or steeped in warm water.',
 'Easy to grow in pots with partial to full sunlight.',
 'Pick leaves moderately to keep the plant bushy.',
 'Best sourced from home-grown cuttings.',
 '/uploads/plants/oregano.jpg', 1, DATEADD(DAY, -2, SYSUTCDATETIME()), NULL),

('Tanglad', 'Cymbopogon citratus', 'Poaceae',
 'A fragrant grass used in culinary and traditional wellness practices.',
 'Often associated with soothing teas and aromatic preparations.',
 'Stalks and leaves may be boiled for tea or steam preparations.',
 'Needs full sun and regular watering.',
 'Cut outer stalks first and leave inner shoots intact.',
 'Divide and replant clumps to maintain supply sustainably.',
 '/uploads/plants/tanglad.jpg', 1, DATEADD(DAY, -1, SYSUTCDATETIME()), NULL);
GO

--------------------------------------------------
-- PLANT CATEGORY LINKS
--------------------------------------------------
INSERT INTO PlantCategories (PlantId, CategoryId)
VALUES
(1, 1), (1, 2), (1, 8),
(2, 1), (2, 5), (2, 8),
(3, 1), (3, 3), (3, 8),
(4, 1), (4, 4), (4, 8),
(5, 1), (5, 8),
(6, 1), (6, 4), (6, 8),
(7, 1), (7, 5), (7, 8),
(8, 1), (8, 5), (8, 6),
(9, 1), (9, 2), (9, 6),
(10, 1), (10, 6), (10, 8);
GO

--------------------------------------------------
-- ARTICLES
--------------------------------------------------
INSERT INTO Articles (Title, Content, ArticleType, Author, ImagePath, IsPublished, PublishedAt)
VALUES
('Welcome to PlantMed: Exploring Medicinal Plants Responsibly',
 'PlantMed was launched to help users discover medicinal plants, their traditional uses, and responsible harvesting practices through an accessible digital platform.',
 'News', 'PlantMed Team', '/uploads/articles/welcome.jpg', 1, DATEADD(DAY, -7, SYSUTCDATETIME())),

('Why Ethical Sourcing Matters in Herbal Communities',
 'Ethical sourcing protects biodiversity, respects local knowledge, and encourages sustainable cultivation over harmful overharvesting.',
 'Guide', 'PlantMed Team', '/uploads/articles/ethical-sourcing.jpg', 1, DATEADD(DAY, -6, SYSUTCDATETIME())),

('Understanding Lagundi in Traditional Wellness',
 'Lagundi remains one of the most recognized medicinal plants in local herbal practice, especially in household respiratory care traditions.',
 'Study', 'PlantMed Team', '/uploads/articles/lagundi-study.jpg', 1, DATEADD(DAY, -5, SYSUTCDATETIME())),

('Top 5 Easy Medicinal Plants to Grow at Home',
 'For beginners, herbs such as oregano, lagundi, and tanglad are practical options for home cultivation because they are easy to maintain and familiar in many households.',
 'Guide', 'Maria Santos', '/uploads/articles/home-plants.jpg', 1, DATEADD(DAY, -4, SYSUTCDATETIME())),

('Phytotherapy and Modern Interest in Plant-Based Wellness',
 'Interest in phytotherapy continues to grow as more communities look into plant-based wellness, traditional knowledge, and research-backed herbal information.',
 'News', 'Angela Cruz', '/uploads/articles/phytotherapy.jpg', 1, DATEADD(DAY, -3, SYSUTCDATETIME())),

('How to Start a Small Backyard Medicinal Garden',
 'A simple medicinal garden can begin with a few adaptable plants, a sunny area, good drainage, and attention to sustainable harvesting habits.',
 'Guide', 'John Reyes', '/uploads/articles/garden.jpg', 1, DATEADD(DAY, -2, SYSUTCDATETIME())),

('This Week in PlantMed: New Plants and User Contributions',
 'This week PlantMed added new plant entries, fresh educational articles, and community comments from registered users.',
 'News', 'PlantMed Team', '/uploads/articles/weekly-roundup.jpg', 1, DATEADD(DAY, -1, SYSUTCDATETIME()));
GO

--------------------------------------------------
-- COMMENTS
--------------------------------------------------
INSERT INTO Comments (Content, UserId, PlantId, CreatedAt)
VALUES
('Very helpful entry. I like that the preparation method is easy to understand.', 2, 1, DATEADD(DAY, -6, SYSUTCDATETIME())),
('We actually grow lagundi at home, so this description feels realistic.', 3, 1, DATEADD(DAY, -5, SYSUTCDATETIME())),
('The cultivation tips are useful for beginners.', 4, 2, DATEADD(DAY, -5, SYSUTCDATETIME())),
('I hope more plants for digestive health get added soon.', 5, 3, DATEADD(DAY, -4, SYSUTCDATETIME())),
('Akapulko is one of the plants my grandparents always mention.', 6, 4, DATEADD(DAY, -4, SYSUTCDATETIME())),
('Nice layout and clear explanation for oregano.', 7, 9, DATEADD(DAY, -2, SYSUTCDATETIME())),
('Malunggay should definitely stay featured on the homepage.', 8, 8, DATEADD(DAY, -1, SYSUTCDATETIME())),
('Would love to see more scientific references in future updates.', 3, 7, DATEADD(HOUR, -18, SYSUTCDATETIME())),
('Tanglad is also great for home gardening because it grows fast.', 2, 10, DATEADD(HOUR, -12, SYSUTCDATETIME())),
('This platform feels complete already for a student project.', 4, 5, DATEADD(HOUR, -6, SYSUTCDATETIME()));
GO

--------------------------------------------------
-- ACTIVITY LOGS
--------------------------------------------------
INSERT INTO ActivityLogs (UserId, Action, Description, CreatedAt)
VALUES
(1, 'System Setup', 'Initialized PlantMed database and core records.', DATEADD(DAY, -7, SYSUTCDATETIME())),
(1, 'Create Article', 'Published Welcome to PlantMed article.', DATEADD(DAY, -7, SYSUTCDATETIME())),
(2, 'Register', 'User account created.', DATEADD(DAY, -6, SYSUTCDATETIME())),
(3, 'Register', 'User account created.', DATEADD(DAY, -6, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Lagundi plant record.', DATEADD(DAY, -7, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Sambong plant record.', DATEADD(DAY, -6, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Tsaang Gubat plant record.', DATEADD(DAY, -6, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Akapulko plant record.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(4, 'Register', 'User account created.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(5, 'Register', 'User account created.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(1, 'Create Article', 'Published ethical sourcing guide.', DATEADD(DAY, -6, SYSUTCDATETIME())),
(1, 'Create Article', 'Published Lagundi study article.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(6, 'Register', 'User account created.', DATEADD(DAY, -4, SYSUTCDATETIME())),
(2, 'Comment', 'Commented on Lagundi entry.', DATEADD(DAY, -6, SYSUTCDATETIME())),
(3, 'Comment', 'Commented on Lagundi entry.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Yerba Buena plant record.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Bayabas plant record.', DATEADD(DAY, -4, SYSUTCDATETIME())),
(7, 'Register', 'User account created.', DATEADD(DAY, -3, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Ampalaya plant record.', DATEADD(DAY, -3, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Malunggay plant record.', DATEADD(DAY, -2, SYSUTCDATETIME())),
(8, 'Register', 'User account created.', DATEADD(DAY, -2, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Oregano plant record.', DATEADD(DAY, -2, SYSUTCDATETIME())),
(1, 'Create Plant', 'Added Tanglad plant record.', DATEADD(DAY, -1, SYSUTCDATETIME())),
(4, 'Comment', 'Commented on Sambong entry.', DATEADD(DAY, -5, SYSUTCDATETIME())),
(5, 'Comment', 'Commented on Tsaang Gubat entry.', DATEADD(DAY, -4, SYSUTCDATETIME())),
(6, 'Comment', 'Commented on Akapulko entry.', DATEADD(DAY, -4, SYSUTCDATETIME())),
(2, 'Comment', 'Commented on Tanglad entry.', DATEADD(HOUR, -12, SYSUTCDATETIME())),
(4, 'Comment', 'Commented on Yerba Buena entry.', DATEADD(HOUR, -6, SYSUTCDATETIME())),
(1, 'Create Article', 'Published weekly roundup article.', DATEADD(DAY, -1, SYSUTCDATETIME())),
(1, 'Update Plant', 'Updated Lagundi record details.', DATEADD(DAY, -2, SYSUTCDATETIME())),
(1, 'Update Plant', 'Updated Sambong record details.', DATEADD(DAY, -1, SYSUTCDATETIME()));
GO

SELECT Id, FullName, Email
FROM Users
ORDER BY Id;

SELECT Id, PlantName
FROM Plants
ORDER BY Id;

INSERT INTO Users (FullName, Email, PasswordHash, Role, ProfileImagePath, CreatedAt)
VALUES
('PlantMed Administrator', 'admin@plantmed.local', 'HASHED_PASSWORD_PLACEHOLDER', 'Admin', '/uploads/profiles/admin.jpg', DATEADD(DAY, -7, SYSUTCDATETIME())),
('Maria Santos', 'maria.santos@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/maria.jpg', DATEADD(DAY, -6, SYSUTCDATETIME())),
('John Reyes', 'john.reyes@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/john.jpg', DATEADD(DAY, -6, SYSUTCDATETIME())),
('Angela Cruz', 'angela.cruz@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/angela.jpg', DATEADD(DAY, -5, SYSUTCDATETIME())),
('Kevin Dela Pena', 'kevin.delapena@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/kevin.jpg', DATEADD(DAY, -5, SYSUTCDATETIME())),
('Sofia Lim', 'sofia.lim@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/sofia.jpg', DATEADD(DAY, -4, SYSUTCDATETIME())),
('Daniel Flores', 'daniel.flores@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/daniel.jpg', DATEADD(DAY, -3, SYSUTCDATETIME())),
('Nicole Ramos', 'nicole.ramos@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', '/uploads/profiles/nicole.jpg', DATEADD(DAY, -2, SYSUTCDATETIME()));
GO


INSERT INTO Comments (Content, UserId, PlantId, CreatedAt)
VALUES
('Very helpful entry. I like that the preparation method is easy to understand.', 2, 1, DATEADD(DAY, -6, SYSUTCDATETIME())),
('We actually grow lagundi at home, so this description feels realistic.', 1, 1, DATEADD(DAY, -5, SYSUTCDATETIME()));


INSERT INTO Users (FullName, Email, PasswordHash, Role, CreatedAt)
VALUES
('Maria Santos', 'maria.santos@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -6, SYSUTCDATETIME())),
('John Reyes', 'john.reyes@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -6, SYSUTCDATETIME())),
('Angela Cruz', 'angela.cruz@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -5, SYSUTCDATETIME())),
('Kevin Dela Pena', 'kevin.delapena@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -5, SYSUTCDATETIME())),
('Sofia Lim', 'sofia.lim@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -4, SYSUTCDATETIME())),
('Daniel Flores', 'daniel.flores@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -3, SYSUTCDATETIME())),
('Nicole Ramos', 'nicole.ramos@plantmed.com', 'HASHED_PASSWORD_PLACEHOLDER', 'User', DATEADD(DAY, -2, SYSUTCDATETIME()));



USE PlantMedDb;
GO

SELECT DB_NAME() AS CurrentDatabase;

SELECT COUNT(*) AS TotalUsers FROM Users;
SELECT COUNT(*) AS TotalPlants FROM Plants;
SELECT COUNT(*) AS TotalArticles FROM Articles;
SELECT COUNT(*) AS TotalComments FROM Comments;

SELECT TOP 10 Id, FullName, Email FROM Users ORDER BY Id;
SELECT TOP 10 Id, PlantName FROM Plants ORDER BY Id;
SELECT TOP 10 Id, Title FROM Articles ORDER BY Id;
SELECT TOP 10 Id, Content FROM Comments ORDER BY Id;