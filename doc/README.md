# Azure Application Insights with ASP.NET Core Tutorial

## Overview

To use Azure Application Insights within an ASP.NET Core application the following steps are needed.

### I) Create Azure Application Insights Resource

(1) [Create a Resource Group resource](01-azure-resource-group/README.md)

- Created from Azure Portal

- In this group will create other Azure resources.

(2) [Create a Log Analytical Workspace](02-azure-log-analytics-workspace/README.md)

- Created from Azure Portal

- An application Insights resource must be linked to a Log Analytical Workspace

(3) [Create an Application Insights resource](03-azure-application-insights/README.md)

- Created from Azure Portal

### II) Configure ASP.NET Core Application

(4) [Configure Application Insights](04-configure-application-insights/README.md)

- Create an ASP.NET Core application

- Configure the application to connect to the Application Insights

### III) Query Logs (in Azure)

(5) [Query Application Insights](05-query-messages/README.md)

- From Azure Portal

- Use KQL queries in Application Insights to obtain telemetry information


## References

- https://learn.microsoft.com/en-us/azure/azure-monitor/app/dotnet?tabs=net%2Cnet-1%2Cserver%2Cportal%2Ccsharp%2Cenqueue%2Capi-net

