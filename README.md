# Pipeline Insights 

## Beskrivning
Pipeline Insights fungerar som en hanterare för CI/CD pipelines. Det finns för tillfället inget sätt att köra några pipeline steg, applikationen används istället för att administrera information kring projekt, pipelines, pipeline-steg och användare, samt att visa körhistorik och statistik.

## Förutsättningar 
- **.NET SDK 10** - programmet är skrivet med C# i .NET.
- **MySQL Server**
- **En MySQL databas** - som kan fyllas med tabeller och testdata. 

## Installation och körning
Följ stegen nedan för att installera Pipeline Insights.

**1. Hämta**
Klona repot från GitHub:

```bash
git clone https://github.com/SimonEriksson3/pipeline-insights
```

**2. Konfigurera databasen**
1. Öppna MySQL databasen.
2. Skapa databasen **PipelineDB**.
3. Kör `schema.sql` för att skapa tabeller och relationer.
4. Kör `data.sql` för att lägga in testdata.
5. Skapa en användare med behörighet för SELECT, INSERT, UPDATE och DELETE:

```sql
CREATE USER 'pipeline_app'@'localhost'
IDENTIFIED BY 'BYT_LÖSENORDET';

GRANT SELECT, INSERT, UPDATE, DELETE
ON PipelineDB.*
TO 'pipeline_app'@'localhost';
```

*kontrollera vilken värdadress MySQL rapporterar och anpassa användarkontots värd ('pipeline_app'@'värd') efter det.*

**3. Konfigurera anslutningen**
Öppna eller skapa en ny .env-fil i `pipeline-insights`-mappen och anpassa anslutningsuppgifterna så att de matchar din databas. Använd autentiseringsuppgifter för en användare som har behörighet att läsa och ändra data (SELECT, INSERT, UPDATE och DELETE).
.env-filen ska se ut så här:

```
DB_HOST=localhost
DB_PORT=3325
DB_NAME=PipelineDB
DB_USER=pipeline_app
DB_PASSWORD=BYT_LÖSENORDET
```

**4. Starta applikationen**
Öppna projektet i Visual Studio och starta projektet, eller starta applikationen från terminalen genom att i projektmappen köra: 

```bash
dotnet restore
dotnet run
```
