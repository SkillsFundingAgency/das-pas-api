## ⛔Never push sensitive information such as client id's, secrets or keys into repositories including in the README file⛔

# PAS (Provider Apprenticeship Service) API_

<img src="https://avatars.githubusercontent.com/u/9841374?s=200&v=4" align="right" alt="UK Government logo">

[![Build Status](https://sfa-gov-uk.visualstudio.com/Digital%20Apprenticeship%20Service/_apis/build/status%2Fdas-pas-api?repoName=SkillsFundingAgency%2Fdas-pas-api&branchName=refs%2Fpull%2F4%2Fmerge)](https://sfa-gov-uk.visualstudio.com/Digital%20Apprenticeship%20Service/_build/latest?definitionId=4491&repoName=SkillsFundingAgency%2Fdas-pas-api&branchName=refs%2Fpull%2F4%2Fmerge)
[![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=SkillsFundingAgency_das-pas-api&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=SkillsFundingAgency_das-pas-api)
[![License](https://img.shields.io/badge/license-MIT-lightgrey.svg?longCache=true&style=flat-square)](https://en.wikipedia.org/wiki/MIT_License)

PAS manages the provider users and their settings for the Provider portal. 

You can access the swagger here https://at-provideraccounts.apprenticeships.education.gov.uk/index.html. There are two groupings on the swagger i.e. Integration and Management. Normally only PAS would use the management endpoints. Any other modules should restrict themselves to the integration endpoints.

As you can see in the https://github.com/SkillsFundingAgency/das-employer-config/blob/f442d6c08d23079b9331cb3c45e168809630ccb2/app-role-assignments/config.json#L1403, the api has two legacy roles (ReadAccountUsers and ReadUserSettings) and a new `Management` role. All the management endpoints require the management role. The legacy roles are still in use for the integration endpoints.

## Integration Endpoints
- POST `api/Email/{ukprn}/send`:
This endpoint is used to send an email to all provider users who have notifications turned on and are not marked deleted. The endpoint requires the `ReadAccountUsers` role.
- GET `api/Account/{ukprn}/users`: This endpoint is used to get all the active (not deleted) users for an account. The endpoint requires the `ReadAccountUsers` role.
- GET `api/User/{userRef}`: This endpoint is used to get a user's details along with their notification settings.  The endpoint requires the `ReadUserSettings` role. **This endpoint returns user even if they are marked as deleted.** The consumer of this endpoint should check the `IsDeleted` property in the response and react accordingly. 


## 🚀 Developer Setup

### Pre-Requisites

You will need following on your local:

* A clone of this repository
* Visual studio or similar IDE
* .Net 10.0 SDK
* Azurite or similar local storage emulator
* SQL Database

For testing the email sending functionality, you will need to create a folder `.learningtransport` in the solution root. See https://docs.particular.net/transports/learning/

### Configuration

- Create a `Configuration `table in your (Development) local storage account.
- Obtain the [SFA.DAS.PAS.Api.json](https://github.com/SkillsFundingAgency/das-employer-config/blob/master/das-pas-api/SFA.DAS.PAS.Api.json) from das-employer-config and adjust the `DatabaseConnectionString` property to match your local setup.
- Add a row to the Configuration table with fields: 
  - PartitionKey: LOCAL
  - RowKey: SFA.DAS.PAS.Api_1.0
  - Data: {The contents of the `SFA.DAS.PAS.Api.json` file}
- In the `SFA.DAS.PAS.Api` project, add an `appsettings.Development.json` file with the following content:
```json
{
    "Logging": {
      "LogLevel": {
        "Default": "Information",
        "Microsoft": "Warning",
        "Microsoft.Hosting.Lifetime": "Information"
      }
    },
    "ConfigurationStorageConnectionString": "UseDevelopmentStorage=true;",
    "ConfigNames": "SFA.DAS.PAS.Api",
    "EnvironmentName": "LOCAL",
    "Version": "1.0",
    "APPINSIGHTS_INSTRUMENTATIONKEY": ""
  }  
```

## 🔗 External Dependencies
The POST `api/Email/{ukprn}/send` endpoint uses NServiceBus to send  messages to [das-notifications](https://github.com/SkillsFundingAgency/das-notifications) which is responsible for sending the email to the provider users. 


## Technologies
* .Net 10
* Azure SQL Database
* NServiceBus
* Azure Table Storage
* NUnit
* Moq
