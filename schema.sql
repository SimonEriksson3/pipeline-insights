CREATE TABLE Projects (
project_id INT NOT NULL AUTO_INCREMENT,
name VARCHAR(30) NOT NULL,
status VARCHAR(10) NOT NULL,
PRIMARY KEY(project_id)
)Engine=InnoDB;

CREATE TABLE Users (
user_id INT NOT NULL AUTO_INCREMENT,
username VARCHAR(30) NOT NULL UNIQUE,
email VARCHAR(40) NOT NULL UNIQUE,
PRIMARY KEY(user_id)
)Engine=InnoDB;

CREATE TABLE Pipelines (
pipeline_id INT NOT NULL AUTO_INCREMENT,
project_id INT NOT NULL,
name VARCHAR(30) NOT NULL,
PRIMARY KEY (pipeline_id),
CONSTRAINT fk_pipelines_projects
FOREIGN KEY (project_id)
REFERENCES Projects(project_id)
ON DELETE RESTRICT
ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE PipelineSteps (
step_id INT NOT NULL AUTO_INCREMENT,
pipeline_id INT NOT NULL,
step_name VARCHAR(20) NOT NULL,
step_order INT NOT NULL,
PRIMARY KEY (step_id),
CONSTRAINT uq_pipeline_step_order
UNIQUE (pipeline_id, step_order),
CONSTRAINT fk_pipelinesteps_pipelines
FOREIGN KEY (pipeline_id)
REFERENCES Pipelines(pipeline_id)
ON DELETE CASCADE
ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE RunHistory (
run_id INT NOT NULL AUTO_INCREMENT,
pipeline_id INT NOT NULL,
result VARCHAR(7) NOT NULL,
date DATETIME NOT NULL,
run_time DECIMAL (10,2) NOT NULL,
PRIMARY KEY (run_id),
CONSTRAINT fk_runhistory_pipelines
FOREIGN KEY (pipeline_id)
REFERENCES Pipelines(pipeline_id)
ON DELETE RESTRICT -- Ett designval att göra: En pipeline kan inte tas bort om det finns historik kopplat till den. --
ON UPDATE CASCADE  -- Men om en pipeline ändrar ID så kommer den uppdateras här automatiskt --
) ENGINE=InnoDB;

CREATE TABLE UserProjects (
user_id INT NOT NULL,
project_id INT NOT NULL,
PRIMARY KEY (user_id, project_id),
CONSTRAINT fk_userprojects_users
FOREIGN KEY (user_id)
REFERENCES Users(user_id)
ON DELETE CASCADE
ON UPDATE CASCADE,
CONSTRAINT fk_userprojects_projects
FOREIGN KEY (project_id)
REFERENCES Projects(project_id)
ON DELETE CASCADE
ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE ResultForSteps (
result_id INT NOT NULL AUTO_INCREMENT,
run_id INT NOT NULL,
step_id INT NOT NULL,
status VARCHAR(7) NOT NULL,
run_time DECIMAL(10,2) NOT NULL,
PRIMARY KEY (result_id),
CONSTRAINT fk_resultforsteps_runhistory
FOREIGN KEY (run_id)
REFERENCES RunHistory(run_id)
ON DELETE CASCADE
ON UPDATE CASCADE,
CONSTRAINT fk_resultforsteps_pipelinesteps
FOREIGN KEY (step_id)
REFERENCES PipelineSteps(step_id)
ON DELETE RESTRICT -- Samma här med designval --
ON UPDATE CASCADE
) ENGINE=InnoDB;

-- PipelineDetails VIEW --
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