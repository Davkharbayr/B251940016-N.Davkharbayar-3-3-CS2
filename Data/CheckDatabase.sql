-- Run in SSMS AFTER first successful website launch.
USE CS2HubDB;
SELECT name FROM sys.tables ORDER BY name;
SELECT COUNT(*) AS Teams FROM Teams;
SELECT COUNT(*) AS Players FROM Players;
SELECT t.Ranking,t.Name,COUNT(p.Id) AS Players FROM Teams t LEFT JOIN Players p ON t.Id=p.TeamId GROUP BY t.Ranking,t.Name ORDER BY t.Ranking;
SELECT p.Nickname,t.Name,p.Rating,p.KD,p.Headshot,p.StatsPeriod FROM Players p JOIN Teams t ON p.TeamId=t.Id WHERE p.Nickname IN ('donk','ZywOo');
-- Example of adding verified statistics: replace values with actual sourced data.
-- UPDATE Players SET Rating=..., KD=..., Headshot=..., StatsPeriod=N'...' WHERE Id=...;
