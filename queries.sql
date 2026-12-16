-- ============================================
-- PIPELINE INSIGHTS - SQL QUERIES
-- ============================================

-- 1. PROJECT QUERIES
-- 1.1 View all projects
-- Hämtar alla project_id, namn och status från Projects
SELECT p.project_id, p.name, p.status 
FROM Projects AS p;

-- 1.2 View project details
-- Hämtar alla project_id, namn och status från Projects. Left join kopplar ihop projekten till deras pipelines och hämtar respektive pipeline_id och pipeline-namn.
SELECT p.project_id AS ProjectID,
	p.name AS ProjectName,
	p.status AS ProjectStatus,
	pi.pipeline_id AS PipelineID,
	pi.name AS PipelineName
FROM Projects p
LEFT JOIN Pipelines pi
	ON p.project_id = pi.project_id
LIMIT @PageSize OFFSET @Offset;

-- 1.3 Search projects
-- Hämtar project_id, namn och status från Project där name innehåller sökordet (@Keyword). CONCAT('%', @Keyword, '%') gör så att sökordet kan förekomma var som helst i namnet.
-- Order by sorterar resultatet efter name i alfabetisk ordning.
SELECT p.project_id, p.name, p.status
FROM Projects AS p
WHERE p.name LIKE CONCAT('%', @Keyword, '%')
ORDER BY p.name;

-- 1.4 Create project
-- Lägger till ny rad i Projects. Värdena av @Name och @Status används för kolumnerna name och status. Project_id behöver inte anges pga autoincrement som ökar med 1 efter varje ny rad.
INSERT INTO Projects (name, status)
VALUES(@Name, @Status);

-- 1.5 Update project
-- Updaterar befintlig rad i Projects där project_id motsvarar parametern @ProjectId. Kolumnerna name och status för det project_id får värdena av @Name och @Status
UPDATE Projects AS p
SET p.name = @Name, p.status = @Status
WHERE p.project_id = @ProjectId;

-- 1.6 Delete project
-- Raderar en rad ur Projects där project_id motsvarar parametern @Project_id
DELETE FROM Projects AS p
WHERE p.project_id = @ProjectId;

-- 2. PIPELINE QUERIES
-- 2.1 Display all pipelines
-- Hämtar alla pipeline_id, name och project_id. Left join kopplar varje pipeline till dens project och hämtar projektnamnet från Projects. Left join ser också till att pipelines utan matchande project visas.
SELECT p.pipeline_id AS PipelineID, 
	p.name AS Name, 
	p.project_id AS ProjectID, 
	pr.name AS ProjectName
FROM Pipelines AS p
LEFT JOIN Projects AS pr ON p.project_id = pr.project_id;

-- 2.2 View Pipeline Details
-- Hämtar all information från VIEW:n PipelineDetails. Order by sorterar resultaten efter pipeline_id och stegens ordning. 
-- LIMIT begränsar antalet rader som hämtas och OFFSET bestämmer vilka rader som ska hoppas över (LIMIT och OFFSET tillsammans hanterar paginering)
SELECT * 
FROM PipelineDetails
ORDER BY PipelineID, StepOrder
LIMIT @PageSize OFFSET @Offset;

-- Räknar det totala antalet rader som returneras när Pipelines, PipelineSteps och Projects kopplas ihop med left join (samma tabeller som PipelineDetails bygger på). Används i samband med View Pipeline Details för pagineringen.
SELECT COUNT(*)
FROM Pipelines p
LEFT JOIN PipelineSteps s
	ON p.pipeline_id = s.pipeline_id 
LEFT JOIN Projects pr
	ON p.project_id = pr.project_id;
	
-- 2.3 Search Pipelines
-- Hämtar pipeline_id, namn och project_id från Pipelines där name innehåller sökordet (@Keyword). CONCAT('%', @Keyword, '%') gör så att sökordet kan förekomma var som helst i namnet.
-- Order by sorterar resultatet efter name i alfabetisk ordning.
SELECT p.pipeline_id, 
	p.name, 
	p.project_id, 
	pr.name AS ProjectName 
FROM Pipelines AS p
LEFT JOIN Projects AS pr 
	ON pr.project_id = p.project_id
WHERE p.name LIKE CONCAT('%', @Keyword, '%')
ORDER BY p.name;

-- 2.4 Create Pipeline
-- Lägger till ny rad i Pipelines. Värdena av @ProjectId och @Name används för kolumnerna project_id och name. Pipeline_id behöver inte anges pga autoincrement som ökar med 1 efter varje ny rad.
INSERT INTO Pipelines (project_id, name)
VALUES(@ProjectId, @Name);

-- 2.5 Update Pipeline
-- Updaterar befintlig rad i Pipelines där pipeline_id motsvarar parametern @PipelineId. Kolumnerna name och project_id för det pipeline_id får värdena av @Name och @ProjectId
UPDATE Pipelines AS p
SET p.name = @Name, p.project_id = @ProjectId
WHERE p.pipeline_id = @PipelineId;

-- 2.6 Delete Pipeline
-- Raderar en rad ur Pipelines där pipeline_id motsvarar parametern @PipelineId
DELETE FROM Pipelines AS p
WHERE p.pipeline_id = @PipelineId;

-- 2.7 Manage Steps
-- 2.7.1 View Steps
-- Hämtar alla step_id, pipeline_id, step_name och step_order från PipelineSteps där pipeline_id matchar parametern @PipelineId.
-- Order by sorterar efter step_order. Används för att visa alla existerande pipeline-steps.
SELECT s.step_id AS StepID, 
	s.pipeline_id AS PipelineID, 
	s.step_name AS StepName, 
	s.step_order AS StepOrder
FROM PipelineSteps AS s
WHERE s.pipeline_id = @PipelineId
ORDER BY s.step_order;

-- 2.7.2 Add Steps
-- Lägger till ny rad i PipelineSteps. Kolumnerna pipeline_id, step_name och step_order får värdena av respektive parametrar @PipelineId, @StepName och @StepOrder 
INSERT INTO PipelineSteps (pipeline_id, step_name, step_order)
VALUES(@PipelineId, @StepName, @StepOrder);

-- 2.7.3 Update step
-- Updaterar befintlig rad i PipelineSteps där step_id matchar parametern @StepId. Kolumnerna för det step_id får värdena av @StepName och @StepOrder
Update PipelineSteps AS s
SET s.step_name = @StepName, s.step_order = @StepOrder
WHERE s.step_id = @StepId;

-- 2.7.4 Delete step
-- Raderar befintlig rad i PipelineSteps där både pipeline_id och step_id matchar motsvarande parametrar @PipelineId och @StepId
DELETE FROM PipelineSteps AS p 
WHERE p.pipeline_id = @PipelineId
AND p.step_id = @StepId;

-- 2.7.5 Change step order 
-- Dessa två queries används i kombination för att göra det möjligt att byta plats på två step-orders genom att först flytta step_order #1 till en ledig tillfällig plats, flytta step_order #2 till #1s originalplats, och sedan step_order #1 till step_order #2s originalplats.

-- Hämtar högsta befintliga step_order för den angivna pipelinen och adderar 1. COALESCE säkerställer att värdet blir 1 om pipelinen saknar steg.
SELECT 
COALESCE(MAX(step_order), 0) + 1
FROM PipelineSteps
WHERE pipeline_id = @PipelineId;

-- Uppdaterar step_order för ett specifikt steg i en Pipeline. step_order får värdet av @StepOrder.
UPDATE PipelineSteps
SET step_order = @StepOrder
WHERE pipeline_id = @PipelineId
AND step_id = @StepId;

-- 3. USER QUERIES
-- 3.1 View users
-- Hämtar alla user_id, username och email från Users.
SELECT u.user_id AS UserId, 
	u.username AS Username, 
	u.email AS Email
FROM Users AS u;

-- 3.2 View Users Projects
-- Hämtar alla user_id, username och email från Users. UserProjects används som kopplingstabell för att koppla ihop Users och Projects. Left join ser till att även users som inte har tilldelade Project inkluderas i resultatet.
-- Order by sorterar efter user_id och i andrahand project_id. Limit begränsar antalet rader och Offset bestämmer vilka rader som ska hoppas över vid pagineringen.
SELECT u.user_id AS UserId, 
	u.username AS Username, 
	u.email AS Email, 
	p.project_id AS ProjectId, 
	p.name AS ProjectName, 
	p.status AS Status 
FROM Users AS u
LEFT JOIN UserProjects AS up 
	ON up.user_id = u.user_id 
LEFT JOIN Projects AS p 
	ON p.project_id = up.project_id
ORDER BY u.user_id, p.project_id
LIMIT @PageSize OFFSET @Offset;

-- 3.3 Search Users
-- Hämtar user_id, username och email från Users där antingen username eller email matchar sökordet @Keyword.
SELECT u.user_id, u.username, u.email
FROM Users AS u
WHERE u.username LIKE CONCAT('%', @Keyword, '%')
	OR u.email LIKE CONCAT('%', @Keyword, '%')
ORDER BY u.username;


-- Jag har kanske beskrivit för utförligt för varje query. Förklarar bara syftet för resterande queries nu.


-- 3.4 Create User
-- Används för att lägga till en ny användare i Users-tabellen.
INSERT INTO Users (username, email) 
VALUES (@Username, @Email);

-- 3.5 Update User
-- Uppdaterar befintlig användare i Users med nya värden
UPDATE Users AS s 
SET s.email = @Email, 
s.username = @Username 
WHERE s.user_id = @UserId;

-- 3.6 Delete User
-- Raderar befintlig rad från Users
DELETE FROM Users AS s 
WHERE s.user_id = @UserId;

-- 3.7 Manage User Projects
-- 3.7.1 View assigned Projects
-- Används för att visa project_id, namn och status för en specifik användare. 
-- UserProjects används som kopplingstabell för Many-to-Many-relationen mellan Users och Projects.
SELECT p.project_id, p.name, p.status
FROM Projects AS p
INNER JOIN UserProjects AS up ON up.project_id = p.project_id
INNER JOIN Users AS u ON up.user_id = u.user_id 
WHERE u.user_id = @UserId;

-- 3.7.2 Assign Project
-- Används för att kontrollera om en specifik användare redan har ett specifikt projekt tilldelat.
SELECT COUNT(*) 
FROM UserProjects 
WHERE user_id = @UserId 
AND project_id = @ProjectId;

-- Används för att tilldela ett specifikt projekt till en specifik användare (lägger till ny rad i UserProjects).
INSERT INTO 
UserProjects (user_id, project_id) 
VALUES (@UserId, @ProjectId);

-- 3.7.3 Remove Project
-- Används för att ta bort associationen mellan en användare och ett projekt (raderar en specifik rad i UserProjects).
DELETE FROM 
UserProjects AS u 
WHERE u.user_id = @UserId 
AND u.project_id = @ProjectId;

-- 4. RUN HISTORY QUERIES
-- 4.1 View HISTORY
-- Används för att hämta all historik i RunHistory, samt vilken pipeline som historiken tillhör (PipelineName). Sorterar efter datum och RunId. Limit och Offset för paginering.
 SELECT rh.run_id AS RunId, 
	p.name AS PipelineName, 
	rh.result AS Result, 
	rh.date AS Date, 
	rh.run_time AS RunTime 
 FROM RunHistory rh 
 INNER JOIN Pipelines p 
	ON rh.pipeline_id = p.pipeline_id
 ORDER BY rh.date DESC, rh.run_id DESC
 LIMIT @PageSize OFFSET @Offset;
-- 4.2 View Run Details
-- Hämtar körhistorik från RunHistory så att användaren kan välja ett specifikt RunId.	
 SELECT rh.run_id AS RunId,
	rh.pipeline_id AS PipelineId,
	rh.result AS Result,
	rh.date AS Date,
	rh.run_time AS RunTime
 FROM RunHistory rh
 ORDER BY rh.date DESC, rh.run_id DESC;
 -- Efter att ett specifikt RunId har valts så visas ytterligare information genom att hämta data med dessa queries:
 
 -- Används för att hämta körningsinformation för ett specifikt RunId genom att koppla ihop RunHistory med Pipelines och Projects 
 SELECT rh.run_id AS RunId,
	rh.result AS Result,
	rh.pipeline_id AS PipelineId,
	pi.name AS PipelineName,
	pr.name AS ProjectName,
	rh.date AS Date,
	rh.run_time AS TotalRunTime 
FROM RunHistory AS rh 
INNER JOIN Pipelines AS pi 
	ON rh.pipeline_id = pi.pipeline_id 
INNER JOIN Projects AS pr
	ON pi.project_id = pr.project_id 
WHERE rh.run_id = @RunId;

-- Används för att hämta körningsresultat för de individuella stegen genom att koppla ihop PipelineSteps och ResultForSteps
SELECT p.step_order,
	p.step_name,
	r.status,
	r.run_time
FROM PipelineSteps AS p
INNER JOIN ResultForSteps AS r 
	ON r.step_id = p.step_id 
WHERE r.run_id = @RunId
ORDER BY p.step_order;

-- 4.3 Filter History
-- 4.3.1 Filter by Pipeline
-- Hämtar all körningshistorik samt tillhörande pipelinenamn & projektnamn, för en specifik pipeline. 
SELECT rh.run_id AS RunId,
	rh.result AS Result,
	rh.pipeline_id AS PipelineId,
	pi.name AS PipelineName,
	pr.name AS ProjectName,
	rh.date AS Date,
	rh.run_time AS TotalRunTime 
FROM RunHistory AS rh 
INNER JOIN Pipelines AS pi 
	ON rh.pipeline_id = pi.pipeline_id 
INNER JOIN Projects AS pr
	ON pi.project_id = pr.project_id 
WHERE rh.pipeline_id = @PipelineId
ORDER BY rh.date DESC, rh.run_id DESC
LIMIT @PageSize OFFSET @Offset;

-- 4.3.2 Filter by Result
-- Hämtar all körhistorik och tillhörande pipelinenamn och projektnamn, där result matchar värdet av @Result. Används för att visa alla körningar som lyckades (SUCCESS) eller misslyckades (FAILED).
SELECT rh.run_id AS RunId,
	rh.result AS Result,
	rh.pipeline_id AS PipelineId,
	pi.name AS PipelineName,
	pr.name AS ProjectName,
	rh.date AS Date,
	rh.run_time AS TotalRunTime 
FROM RunHistory AS rh 
INNER JOIN Pipelines AS pi 
	ON rh.pipeline_id = pi.pipeline_id 
INNER JOIN Projects AS pr
	ON pi.project_id = pr.project_id 
WHERE rh.result = @Result
ORDER BY rh.date DESC, rh.run_id DESC
LIMIT @PageSize OFFSET @Offset;

-- 4.3.3 Filter by Date
-- Hämtar all körhistorik, tillhörande pipelinenamn och projektnamn för ett angivet datum. Filtreringen gäller hela dagen oavsett tidpunkt. 
SELECT rh.run_id AS RunId,
	rh.result AS Result,
	rh.pipeline_id AS PipelineId,
	pi.name AS PipelineName,
	pr.name AS ProjectName,
	rh.date AS Date,
	rh.run_time AS TotalRunTime 
FROM RunHistory AS rh 
INNER JOIN Pipelines AS pi 
	ON rh.pipeline_id = pi.pipeline_id 
INNER JOIN Projects AS pr
	ON pi.project_id = pr.project_id 
WHERE rh.date BETWEEN @Date AND
	CONCAT(@Date, ' 23:59:59')
ORDER BY rh.date DESC, rh.run_id DESC
LIMIT @PageSize OFFSET @Offset;

-- 5. STATISTICS QUERIES
-- Hämtar antalet rader från Projects, Pipelines, Users eller PipelineSteps.
-- {tableName} är en variabel från koden som ersätts med ett tillåtet tabellnamn. 
SELECT COUNT(*) FROM {tableName};

-- 5.1 Project Statistics
-- Hämtar alla projekt samt räknar hur många pipelines som är kopplade till respektive projekt.
SELECT p.project_id AS ProjectId,
	p.name AS Name,
	p.status AS Status,
COUNT(pi.pipeline_id) AS TotalPipelinesCount
FROM Projects AS p
LEFT JOIN Pipelines AS pi ON pi.project_id = p.project_id 
GROUP BY p.project_id;

-- 5.2 Pipeline Statistics
-- Hämtar alla pipeline-id, pipeline-namn, projekt-namn samt räknar antalet steps och körningar som respektive pipeline har. DISTINCT gör att vi inte räknar dubbletter som uppstår när steg och körhistorik kombineras.
SELECT pi.pipeline_id AS PipelineId, 
	pi.name AS PipelineName, 
	p.name AS ProjectName,
	COUNT(DISTINCT ps.step_id) AS TotalStepsCount,
	COUNT(DISTINCT rh.run_id) AS TotalRuns
FROM Pipelines AS pi
JOIN Projects AS p 
	ON pi.project_id = p.project_id 
LEFT JOIN PipelineSteps AS ps 
	ON ps.pipeline_id = pi.pipeline_id 
LEFT JOIN RunHistory AS rh 
	ON pi.pipeline_id = rh.pipeline_id 
GROUP BY pi.pipeline_id 
ORDER BY pi.pipeline_id DESC;

-- 5.3 Run Statistics
-- Hämtar antalet körningar, hur många lyckade och misslyckade körningar, genomsnittet av körningstiderna samt kortast och längsta körningstiden. CONCAT lägger till ett "ss efter körningstiden för att visa att de anges i sekunder.
SELECT COUNT(rh.run_id) AS TotalRuns, 
	COUNT(CASE WHEN rh.result = 'SUCCESS' THEN 1 END) AS SuccessfulRuns,
	COUNT(CASE WHEN rh.result = 'FAILED' THEN 1 END) AS FailedRuns,
	CONCAT(ROUND(AVG(rh.run_time), 1), 's') AS AverageRunTime,
	CONCAT(MIN(rh.run_time), 's') AS FastestRun,
	CONCAT(MAX(rh.run_time), 's') AS SlowestRun
FROM RunHistory AS rh;

-- 5.4 Step Statistics
-- Hämtar alla steps och tillhörande pipeline-namn. Räknar totalt antal körningar samt lyckade, misslyckade och skippade körningar.
SELECT 
	ps.step_id AS StepId,
	ps.step_name AS StepName,
	p.name AS PipelineName,
	COUNT(rfs.result_id) AS Total,
	COUNT(CASE WHEN rfs.status = 'SUCCESS' THEN 1 END) AS Successful,
	COUNT(CASE WHEN rfs.status = 'FAILED' THEN 1 END) AS Failed,
	COUNT(CASE WHEN rfs.status = 'SKIPPED' THEN 1 END) AS Skipped
FROM PipelineSteps AS ps
JOIN Pipelines AS p
	ON p.pipeline_id = ps.pipeline_id
LEFT JOIN ResultForSteps AS rfs
	ON rfs.step_id = ps.step_id
GROUP BY ps.step_id;

-- Hämtar alla steps och tillhörande pipeline-namn. Räknar genomsnittet av respektive körningstid, samt kortast och längsta körningstiden.
SELECT 
	ps.step_id AS StepId,
	ps.step_name AS StepName,
	p.name AS PipelineName,
	CONCAT(ROUND(AVG(rfs.run_time), 1), 's') AS Average,
	CONCAT(ROUND(MIN(rfs.run_time), 1), 's') AS Fastest,
	CONCAT(ROUND(MAX(rfs.run_time), 1), 's') AS Slowest
FROM PipelineSteps AS ps
JOIN Pipelines AS p
	ON p.pipeline_id = ps.pipeline_id
LEFT JOIN ResultForSteps AS rfs
	ON rfs.step_id = ps.step_id
GROUP BY ps.step_id;

-- 6. VIEW
-- Skapade mest för att uppfylla kravet. Den hämtar sammanställd information från Pipelines, PipelineSteps och Projects. Används i "View Pipeline Details" i Pipeline-menyn
CREATE VIEW PipelineDetails AS
SELECT
    p.pipeline_id AS PipelineID,
    p.project_id AS ProjectID,
    p.name AS PipelineName,
    pr.name AS ProjectName,
    s.step_id AS StepID,
    s.step_name AS StepName,
    s.step_order AS StepOrder
FROM Pipelines p
LEFT JOIN PipelineSteps s
    ON p.pipeline_id = s.pipeline_id
LEFT JOIN Projects pr
    ON p.project_id = pr.project_id;