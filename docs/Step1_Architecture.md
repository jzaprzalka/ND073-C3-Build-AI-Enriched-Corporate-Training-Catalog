## The arcitecture of the solution

The project is built of 2 technically distinguishable data sources: The course table and the PDFs with articles. I use Azure Data Tables as the source for the courses and Azure Blob Storage as the source for PDFs with Research Articles.

I use Azure Cognitive Search indexer skills and index to allow the users to sieve through the data sources. Azure Static Web App provides the viewport for the data to the end User.

Furthermore, The Blob documents require data enrichments provided By Built-in Azure Cognitive Search Enrichments as well as Custom enrichments hosted by Azure Function. 

The High level diagram presents the components of the application below

![](Step_1_Architecture.png)