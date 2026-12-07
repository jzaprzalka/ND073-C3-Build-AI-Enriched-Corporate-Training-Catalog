Queries after adding Custom Enrichemnts

## 1. Courses - adding the instructor profile 
Query:
```json
{
  "search": "*",
  "filter": "source eq 'Company Moodle'",
  "select": "title,instructor,instructor_profile",
  "top": 50,
  "count": true
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "@odata.count": 14,
  "value": [
    {
      "@search.score": 1,
      "title": "O365",
      "instructor": "Gerald Dominguez",
      "instructor_profile": [
        "Gerald is a Junior IT Administrator and has been with the company for 1 year. Gerald played NCAA soccer and is a part-time soccer coach on weekends. "
      ]
    },
    {
      "@search.score": 1,
      "title": "Security for database code",
      "instructor": "Eileen Diaz",
      "instructor_profile": [
        "Eileen is our Senior Security Engineer responsible for application and service security. She has been with the company for 9 years and enjoys writing Sci-Fi in her spare time."
      ]
    },
    {
      "@search.score": 1,
      "title": "Onboarding - Technology Policies ",
      "instructor": "Mike Montoya",
      "instructor_profile": [
        "Mike  is our HR trainer responsible for helping employees be successful in their careers at our company.  He has been with us for 3 years. Mike is an amateur chef and enjoys outdoor live music events."
      ]
    },
    {
      "@search.score": 1,
      "title": "Maps",
      "instructor": "Robert Gillis",
      "instructor_profile": [
        "Robert is our GIS specialist in charge of making beautiful maps for our users. He has been with the company for 8 years and enjoys hiking, fishing, and any other outdoor activity."
      ]
    },
    {
      "@search.score": 1,
      "title": "DevOps for Ops",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    },
    {
      "@search.score": 1,
      "title": "Onboarding - Time Tracking ",
      "instructor": "Mike Montoya",
      "instructor_profile": [
        "Mike  is our HR trainer responsible for helping employees be successful in their careers at our company.  He has been with us for 3 years. Mike is an amateur chef and enjoys outdoor live music events."
      ]
    },
    {
      "@search.score": 1,
      "title": "Ethics in AI",
      "instructor": "Eileen Diaz",
      "instructor_profile": [
        "Eileen is our Senior Security Engineer responsible for application and service security. She has been with the company for 9 years and enjoys writing Sci-Fi in her spare time."
      ]
    },
    {
      "@search.score": 1,
      "title": "Security for database admins",
      "instructor": "Eileen Diaz",
      "instructor_profile": [
        "Eileen is our Senior Security Engineer responsible for application and service security. She has been with the company for 9 years and enjoys writing Sci-Fi in her spare time."
      ]
    },
    {
      "@search.score": 1,
      "title": "Git Workflow ",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    },
    {
      "@search.score": 1,
      "title": "Encryption and security",
      "instructor": "Eileen Diaz",
      "instructor_profile": [
        "Eileen is our Senior Security Engineer responsible for application and service security. She has been with the company for 9 years and enjoys writing Sci-Fi in her spare time."
      ]
    },
    {
      "@search.score": 1,
      "title": "DevOps for Dev",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    },
    {
      "@search.score": 1,
      "title": "Remote work",
      "instructor": "Gerald Dominguez",
      "instructor_profile": [
        "Gerald is a Junior IT Administrator and has been with the company for 1 year. Gerald played NCAA soccer and is a part-time soccer coach on weekends. "
      ]
    },
    {
      "@search.score": 1,
      "title": "Workplace Health",
      "instructor": "Mike Montoya",
      "instructor_profile": [
        "Mike  is our HR trainer responsible for helping employees be successful in their careers at our company.  He has been with us for 3 years. Mike is an amateur chef and enjoys outdoor live music events."
      ]
    },
    {
      "@search.score": 1,
      "title": "Code security",
      "instructor": "Eileen Diaz",
      "instructor_profile": [
        "Eileen is our Senior Security Engineer responsible for application and service security. She has been with the company for 9 years and enjoys writing Sci-Fi in her spare time."
      ]
    }
  ]
}
```

## 2. Courses - search instructor profiles
Query:
```json
{
  "search": "skiing",
  "searchFields": "instructor_profile",
  "select": "title,instructor,instructor_profile",
  "top": 10,
  "count": true
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "@odata.count": 3,
  "value": [
    {
      "@search.score": 1.3179165,
      "title": "DevOps for Ops",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    },
    {
      "@search.score": 1.3179165,
      "title": "Git Workflow ",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    },
    {
      "@search.score": 1.3179165,
      "title": "DevOps for Dev",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    }
  ]
}
```

## 3. Courses - facet by instructor
Query:
```json
{
  "search": "*",
  "filter": "source eq 'Company Moodle'",
  "facets": ["instructor"],
  "select": "title,instructor,instructor_profile",
  "top": 5,
  "count": true
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "@odata.count": 14,
  "@search.facets": {
    "instructor": [
      {
        "value": "Eileen Diaz",
        "count": 5
      },
      {
        "value": "Claudia Blackman",
        "count": 3
      },
      {
        "value": "Mike Montoya",
        "count": 3
      },
      {
        "value": "Gerald Dominguez",
        "count": 2
      },
      {
        "value": "Robert Gillis",
        "count": 1
      }
    ]
  },
  "value": [
    {
      "@search.score": 1,
      "title": "O365",
      "instructor": "Gerald Dominguez",
      "instructor_profile": [
        "Gerald is a Junior IT Administrator and has been with the company for 1 year. Gerald played NCAA soccer and is a part-time soccer coach on weekends. "
      ]
    },
    {
      "@search.score": 1,
      "title": "Security for database code",
      "instructor": "Eileen Diaz",
      "instructor_profile": [
        "Eileen is our Senior Security Engineer responsible for application and service security. She has been with the company for 9 years and enjoys writing Sci-Fi in her spare time."
      ]
    },
    {
      "@search.score": 1,
      "title": "Onboarding - Technology Policies ",
      "instructor": "Mike Montoya",
      "instructor_profile": [
        "Mike  is our HR trainer responsible for helping employees be successful in their careers at our company.  He has been with us for 3 years. Mike is an amateur chef and enjoys outdoor live music events."
      ]
    },
    {
      "@search.score": 1,
      "title": "Maps",
      "instructor": "Robert Gillis",
      "instructor_profile": [
        "Robert is our GIS specialist in charge of making beautiful maps for our users. He has been with the company for 8 years and enjoys hiking, fishing, and any other outdoor activity."
      ]
    },
    {
      "@search.score": 1,
      "title": "DevOps for Ops",
      "instructor": "Claudia Blackman",
      "instructor_profile": [
        "Claudia is our senior DevOps engineer. She is charged with overseeing our DevOps operations and has been with the company for 2 years. Claudia enjoys downhill skiing and is a member of the local Search & Rescue Team."
      ]
    }
  ]
}
```

## 4. Library - search by publisher
Query:
```json
{
  "search": "arxiv",
  "searchFields": "publisher",
  "select": "title,metadata_title,publicationName,publisher,doi,arxivId,publicationDate",
  "top": 5,
  "count": true
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('papers')/$metadata#docs(*)",
  "@odata.count": 1,
  "value": [
    {
      "@search.score": 0.2876821,
      "title": "s41109-020-00330-x.pdf",
      "metadata_title": "Detecting problematic transactions in a consumer-to-consumer e-commerce network",
      "publicationName": "Detecting problematic transactions in a consumer-to-consumer e-commerce network",
      "publisher": "arXiv",
      "doi": "10.1007/s41109-020-00330-x",
      "publicationDate": "2019-06-19T08:44:36.000Z",
      "arxivId": "http://arxiv.org/abs/1906.07974v2"
    }
  ]
}
```

## 5. Library - facet by publisher and sort by title
Due to the fact that Springer API Title search was made premium to search by title the arxiv search was used. However the papers could not be found there - only one succeeded. This functionality would require a more reliable api.

Query:
```json
{
  "search": "*",
  "facets": ["publisher"],
  "orderby": "title asc",
  "select": "title,metadata_title,publicationName,publisher,doi,arxivId,publicationDate",
  "top": 5,
  "count": true
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('papers')/$metadata#docs(*)",
  "@odata.count": 20,
  "@search.facets": {
    "publisher": [
      {
        "value": "",
        "count": 19
      },
      {
        "value": "arXiv",
        "count": 1
      }
    ]
  },
  "value": [
    {
      "@search.score": 1,
      "title": "Köchling-Wehner2020_Article_DiscriminatedByAnAlgorithmASys.pdf",
      "metadata_title": "Discriminated by an algorithm: a systematic review of discrimination and fairness by algorithmic decision-making in the context of HR recruitment and HR development",
      "publicationName": "",
      "publisher": "",
      "doi": "",
      "publicationDate": "",
      "arxivId": ""
    },
    {
      "@search.score": 1,
      "title": "Liang-Lin2021_Article_MachineLearningForDigitalTry-o.pdf",
      "metadata_title": "01-CVM0189.pdf",
      "publicationName": "",
      "publisher": "",
      "doi": "",
      "publicationDate": "",
      "arxivId": ""
    },
    {
      "@search.score": 1,
      "title": "s13173-013-0117-7.pdf",
      "metadata_title": null,
      "publicationName": "",
      "publisher": "",
      "doi": "",
      "publicationDate": "",
      "arxivId": ""
    },
    {
      "@search.score": 1,
      "title": "s13640-018-0373-8.pdf",
      "metadata_title": "Augmented reality virtual glasses try-on technology based on iOS platform",
      "publicationName": "",
      "publisher": "",
      "doi": "",
      "publicationDate": "",
      "arxivId": ""
    },
    {
      "@search.score": 1,
      "title": "s13640-020-00545-z.pdf",
      "metadata_title": "A classification method for social information of sellers on social network",
      "publicationName": "",
      "publisher": "",
      "doi": "",
      "publicationDate": "",
      "arxivId": ""
    }
  ]
}
```
