# AI-Enriched Corporate Training Catalog

This project uses Azure AI Search to index courses from Azure Table Storage and research papers from Azure Blob Storage. A Vue.js website provides a simple search interface for the two indexes.

## The docs folder

In teh docs forlder I placed all my submission files along with all the screenshots. The overview is also the copy from the project requirements. I prepared The requirements in step 1 and achieved most of them in the further steps. In the end the app has a User interface and it allows propper sorting. The upating of the viewport was beyond the scope of the project but all was shown in the json results.

The project references some outdated libraries and code which needed some work finalizing. I used the assistance odf AI to fix the code errors but deployed and prepared the codre of the submision myself.

The updated to the code are described below:

### Enrichment function

The starter C# function in [`starter/Function`](starter/Function) was updated to use the .NET 10 isolated worker model. It accepts Azure AI Search custom skill requests containing `ArticleName` and looks up the title using the arXiv API instead of the original Springer API. It returns the article title, publisher, DOI, arXiv ID, and publication date when available.

The function is deployed as an Azure Function App and called by the papers skillset. Since arXiv is a different source from Springer, not every library paper will have a match. The function returns an empty DOI when one is unavailable.

### Website and deployment

The site in [`starter/Website`](starter/Website) is deployed to Azure Static Web Apps rather than a Storage static website. The [GitHub Actions workflow](.github/workflows/azure-static-web-apps-victorious-beach-006e8f603.yml) deploys the website and its API on pushes to `master`.

The browser calls `/api/search`; the server-side API then queries Azure AI Search. The search service URL and API key are not embedded in `index.html`. Configure these environment variables in the Static Web App under **Settings > Environment variables**, for the appropriate environment:

| Variable | Value |
| --- | --- |
| `AZURE_SEARCH_SERVICE_URL` | Azure AI Search service endpoint, such as `https://<service-name>.search.windows.net` |
| `AZURE_SEARCH_API_KEY` | An Azure AI Search query key |

The [configuration screenshot](docs/Step4_Static_web_app_config.png) shows the settings with the key hidden. The API reads them at runtime; do not commit real keys or local settings. A placeholder template is available in [`api/.env.example`](starter/Website/api/.env.example).

The API is anonymously accessible and proxies searches to the `courses` and `papers` indexes. Keeping the key server-side prevents it from being sent to the browser, but does not restrict who can use the public search endpoint.
