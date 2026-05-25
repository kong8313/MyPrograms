# Confirmit.CatiSupervisor.Api 

*Short description of the project and its purpose*  

>Feel free to modify this file. It is this repository README.md file which is visible on the first page of the project GIT repository.
Describe all project details here. Give a meaningful description.
The template documentation from which the 'ConfirmitMicroserviceTemplate' project was created you can read in the [TEMPLATE.md](./TEMPLATE.md) file. Below given section that you can use as a starting point. Leave only parts relevant to the project. 

## Team
Category | Value
---         | ---
Team        | fill in       
Developers  | fill in
Slack       | fill in

## Rationale
- *Rationale for this project to exists.*  
- *High-level overview of what problem it solves.*  

## Terminology
- *Key terminology related to the project domain.*

## Requirements/Features
- *Key capabilities and functionalities.*  

## Architecture/Solution
- *Overview of architecture/solution.*
- *Link to internal documentation, Confluence.*

## Tech Stack

*List of programming languages, frameworks, and dependencies.*

Category            | Service
---                 | ---
Language            | C#
Database            | Microsoft SQL
Event streaming     | Kafka
Message Broker      | RabbitMQ

## Configuration

The service is configured via appsettings.json file and standard Horizons platform configuration means.

Section | Parameter | Default Value | Description
---     | ---       | ---           | ---
Section1 | KeepDataForDays | 42  | Defines the time windows in days for keeping data.

## Testing
*Any specific on running tests or manual testing*

## Local Setup & Installation & Usage
### Prerequisites 
*Required permissions, dependencies and etc.*
### Installation
*Steps to get, build and prepare to run the project locally*

`git clone ...`

`dotnet cake`
### Usage
*How to run the project locally*

## Deployment
*How to deploy the project*

## Monitoring & Logging
*List of metrics, a link to Grafana Dashboard, and etc.*

## Troubleshooting
*Hint how to troubleshot the problem, description of specific log records or properties*

## Development Guidelines
*Anything what is important when contributing to the project*

## Mend scan

Mend tool runs a Software Composition Analysis (SCA) scan.

How to run Mend scan:

*Full scan (production+test code):*

docker run --rm 
   -e MEND_EMAIL=%env.MEND_EMAIL% 
   -e MEND_URL=%env.MEND_URL% 
   -e MEND_USER_KEY=%env.MEND_USER_KEY% 
   -e MEND_DEP_ARGS="-d /src/app/reponame/code --no-default-exclusions" 
   mend-scan

*Production scan:*

docker run --rm 
-e MEND_EMAIL=%env.MEND_EMAIL% 
-e MEND_URL=%env.MEND_URL% 
-e MEND_USER_KEY=%env.MEND_USER_KEY% 
-e MEND_DEP_ARGS="-d /src/app/reponame/code/src" 
mend-scan