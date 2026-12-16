# Pipeline Insights - reflektion

Databasen är uppdelad så här:
- Projects - lagrar projekt.
- Pipelines - lagrar pipelines som tillhör specifikt projekt.
- PipelineSteps - lagrar stegen som ingår i respektive pipeline.
- ResultForSteps - lagrar resultat och körtid för enskilda pipeline-steg.
- RunHistory - lagrar historik över pipeline-körningar.
- Users - lagrar användare.
- UserProjects - kopplar samman användare och projekt.

Pipelines hör ihop med projekt men jag har separerat tabellerna för att inte upprepa samma projekt flera gånger i tabellen då ett projekt kan ha flera pipelines kopplade till sig. Av samma anledning separerar vi t.ex Pipelines och PipelineSteps eftersom en pipeline kan ha flera steg kopplade till sig. Att dela upp tabellerna innebär att vi undviker överflödig duplicering av data vilket också gör databasen enklare att underhålla.

Den vanligaste relationstypen är one-to-many: 
- ett projekt kan ha flera pipelines 
- en pipeline kan ha flera steg och flera körningar i RunHistory
- pipeline-steg kan ha flera körningsresultat
- En körning kan ha flera stegresultat i ResultForSteps

Vi har också en many-to-many-relation genom kopplingstabellen UserProjects:
- en användare kan vara kopplad till flera olika projekt 
- ett projekt kan vara kopplad till flera olika användare
Tabellen har en sammansatt primärnyckel av user_id och project_id vilket gör att en användare inte kan vara kopplad till samma projekt två gånger.

Jag använder autoincrement på mina primärnycklar (Users.user_id, RunHistory.run_id, ResultForSteps.result_id, Projects.project_id, Pipelines.pipeline_id och PipelineSteps.step_id) vilket gör att vi får ett unikt id när en ny rad skapas. I Users har jag gjort username och email unique för att inte tillåta dubbletter av en användare med samma email eller användarnamn.
Vi använder foreign keys i tabellerna för att koppla samman och referera till varandra. Till exempel så innehåller UserProjects endast user_id och project_id där både är foreign keys från Users respektive Projects. Vi hanterar referensintegritet på olika sätt beroende på hur vi vill att databasen ska fungera:

- Pipelines har FK project_id som refererar till project_id i föräldratabellen Projects. Den har RESTRICT på ON DELETE vilket innebär att den stoppar från att ett projekt raderas om det finns pipelines kopplade till den. CASCADE på ON UPDATE innebär att om ett projekt ändras och uppdateras så ska ändringen uppdateras i Pipelines också.
- PipelineSteps har FK pipeline_id som refererar till pipeline_id i föräldratabellen Pipelines. Den har CASCADE på både ON DELETE och ON UPDATE vilket innebär att ändringar från föräldratabellen automatiskt kommer att följa med till barntabellen.
- RunHistory har också FK pipeline_id från föräldratabellen Pipelines. ON UPDATE har CASCADE så att om en pipeline ändrar ID så kommer ändringen att ske i RunHistory också. På ON DELETE så har den dock RESTRICT så att en pipeline inte kan tas bort om den har historik kopplad till sig.
- UserProjects har två FOREIGN KEYS: user_id från Users och project_id från Projects. Den har CASCADE på både ON DELETE och ON UPDATE för båda FK, vilket innebär att om en användare eller projekt raderas så kommer kopplingen att raderas från UserProjects. 
- ResultForSteps har också två FOREIGN KEYS: run_id från RunHistory och step_id från PipelineSteps. run_id har CASCADE för både ON DELETE och ON UPDATE, vilket innebär att om en körning ändras eller tas bort från historiken så tas resultatet av de individuella stegen bort också. step_id har CASCADE på ON UPDATE men RESTRICT på ON DELETE för att inte tillåta radering av PipelineSteps om stegen har resultat kopplad till sig.
Att inte tillåta radering av pipelines eller pipeline-steg om de har historik kopplad till sig handlar om att man ska kunna veta vilken pipeline eller vilka pipeline-steg som historiken handlar om.

Jag skapade en vy vid namn PipelineDetails, mest för att uppfylla kravet på att använda en view. Den sammanställer information från Projects, Pipelines och PipelineSteps. Att använda en vy innebär bland annat att vi direkt i databasen kan ändra hur informationen sammanställs istället för att bygga om frågan i applikationen. Vi kan också ge användare behörighet att hämta vyn utan att behöva ge behörighet att hämta underliggande tabeller.
Vi använder ORDER BY för att kontrollera i vilken ordning datan hämtas. Ibland vill vi sortera efter ID, ibland behöver vi sortera efter datum och tid. Vi använder GROUP BY för att gruppera data i kombination med aggregatfunktioner i framför allt statistiken för att t.ex räkna antalet lyckade eller misslyckade körningar, samt längsta eller kortast körningstid. 
Vi använder WHERE och LIKE för att kunna söka efter specifika värden eller nyckelord. Om vi har större mängder data så så begränsar vi antalet rader vi får åt gången med LIMIT, samt avgör vilka rader vi ska hoppa över med OFFSET. Resultatet blir flera sidor vi kan bläddra mellan. 

Applikationen är skriven i C#. Databasanslutningen hanteras med MySqlConnector och SQL-frågorna körs med hjälp av C#-biblioteket Dapper. Jag kan använda Dapper för att skicka frågor till databasen och få tillbaka resultatet i form av objekt av mina klasser, till exempel Pipeline-objekt eller Project-objekt. Genom att skicka frågorna till databasen parameteriserade kan vi separera frågorna och användarinmatningen, vilket i sin tur minskar risken SQL-injection då inmatningen hanteras som värden och inte som en del av SQL-frågan.
Vi använder en .env-fil för att sätta våra autentiseringsuppgifter till databasen, och filen ignoreras vid push till GitHub. Användarkontot som interagerar med databasen har behörighet till SELECT, INSERT, UPDATE och DELETE.
Det finns inget sätt att köra några pipelines på riktigt utan applikationen fungerar som administration kring projekt, pipelines, pipeline-steg, användare samt för att se historik och statistik. 
Jag har skrivit mestadels av koden själv men fick be AI skriva mer och mer av den ju mer tiden gick för att hinna bli färdig med hela projektet. 