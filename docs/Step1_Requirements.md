## Requirements for the project

This document describes the required Azure AI Search capabilities for the Corporate Training Catalog. The requirements are based on the project overview.

## Course data

The course data is stored in Azure Table Storage and originally imported from `starter/Data/courses.csv`.

### Source fields

The following fields are available directly in the CSV:

- Source
- Title
- Description
- Instructor
- Level
- Role
- Product / Technology
- Duration
- Rating Count
- Rating Average
- URL

### Derived fields

The following fields must be created during ingestion or index preparation:

- Course Type
  - MS Learn: Module
  - Udacity: Nanodegree
  - Company Moodle: Internal
- Normalized Level
  - Beginner
  - Intermediate
  - Advanced
- Combined Role collection
- Combined Product / Technology collection

### Enriched fields

The following fields should be created using Azure AI Search enrichment:

- Skills
  - Key phrases extracted from the course title and description
  - The Product / Technology field should remain a separate, explicit technology facet
- Instructor Profile
  - The existing instructor name should be matched to an instructor profile containing a description
  - The profile source is `starter/Data/MoodleInstructorProfiles.json`

No standard Azure AI Search skill can derive a meaningful popularity value from this CSV. Popularity therefore requires a separate usage/popularity data source.

The CSV does not contain course review or popularity fields. Review and popularity capabilities remain unavailable until those fields are provided.

### Course requirements

- Users should be able to search course data by Title, Description, Role, Product / Technology, Skills, Instructor, Level, and Type.
- Users should be able to search course data by keywords and phrases.
- Users should be able to retrieve Source, Title, Description, Instructor, Instructor Profile, Type, URL, Duration, Rating Average, Rating Count, Product / Technology, Role, Level, and Skills.
- Users should be able to filter course data by Rating Average, Type, Source, Duration, Rating Count, and Level.
- Users should be able to facet course data by Source, Type, Product / Technology, Role, Level, and Skills.
- Users should be able to sort course data alphabetically by Title and by Rating Average, Rating Count, Duration, and Level.

## Curated library

The PDF documents in the curated library are assumed to produce the following fields through Azure AI Search document enrichment and metadata lookup:

- Content
- Authors
- Publisher
- Publication Date
- Publication Title
- Keywords
- Institution
- DOI URL

### Curated library requirements

- Users should be able to search the curated library by Keywords, phrases from Content, Authors, Institutions, Publisher, Publication Title, and Publication Date.
- Users should be able to retrieve DOI URL, Publisher, Publication Title, Authors, Publication Date, Institution, and Content in search results.
- Users should be able to facet the curated library by Publisher, Authors, Publication Date, Institution, and Keywords.

## Additional requirements

The following capabilities are additions to the project overview:

- Users should be able to facet course data by Rating Average, Popularity, and Instructor.
- Users should be able to filter course data by Popularity when a popularity data source is available.
- Users should be able to filter curated-library papers by Keywords.
- Users should be able to sort curated-library papers by Publication Date.
