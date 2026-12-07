Queries were run in Search Explorer against the corrected indexes.

## 1. Courses: description search with filter on rating and duration
Query:
```json
{
  "search": "\"machine learning\"",
  "searchFields": "title,description",
  "filter": "rating_average ge 4.5 and duration_minutes le 60",
  "select": "title,description,source,rating_average,duration,duration_minutes",
  "count": true,
  "top": 3
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "@odata.count": 55,
  "value": [
    {
      "@search.score": 15.381994,
      "source": "MS Learn",
      "title": "Train a machine learning model with Azure Machine Learning",
      "duration": "40",
      "rating_average": 4.63,
      "duration_minutes": 40,
      "description": "Train a machine learning model with Azure Machine Learning"
    },
    {
      "@search.score": 15.381994,
      "source": "MS Learn",
      "title": "Automate machine learning model selection with Azure Machine Learning",
      "duration": "25",
      "rating_average": 4.66,
      "duration_minutes": 25,
      "description": "Automate machine learning model selection with Azure Machine Learning"
    },
    {
      "@search.score": 15.381994,
      "source": "MS Learn",
      "title": "Use automated machine learning in Azure Machine Learning",
      "duration": "45",
      "rating_average": 4.75,
      "duration_minutes": 45,
      "description": "Use automated machine learning in Azure Machine Learning"
    }
  ]
}
```

## 2. Courses: sorting by rating, then rating count (restricted to one source so ties are visible)
Query:
```json
{
  "search": "*",
  "filter": "product eq 'azure-machine-learning'",
  "orderby": "rating_count desc",
  "select": "title,rating_average,rating_count,product",
  "top": 5
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "value": [
    {
      "@search.score": 1,
      "title": "Get started with AI on Azure",
      "product": "azure-machine-learning",
      "rating_count": 10997,
      "rating_average": 4.78
    },
    {
      "@search.score": 1,
      "title": "Get started with AI on Azure",
      "product": "azure-machine-learning",
      "rating_count": 10997,
      "rating_average": 4.78
    },
    {
      "@search.score": 1,
      "title": "Get started with AI on Azure",
      "product": "azure-machine-learning",
      "rating_count": 10997,
      "rating_average": 4.78
    },
    {
      "@search.score": 1,
      "title": "Get started with AI on Azure",
      "product": "azure-machine-learning",
      "rating_count": 10997,
      "rating_average": 4.78
    },
    {
      "@search.score": 1,
      "title": "Choose the best AI service for your needs",
      "product": "azure-machine-learning",
      "rating_count": 7268,
      "rating_average": 4.78
    }
  ]
}
```

## 3. Courses: facets
Query:
```json
{
  "search": "*",
  "facets": ["source", "level", "role", "product", "keyPhrases,count:10"],
  "count": true,
  "top": 0
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "@odata.count": 995,
  "@search.facets": {
    "source": [
      {
        "value": "MS Learn",
        "count": 965
      },
      {
        "value": "Udacity",
        "count": 16
      },
      {
        "value": "Company Moodle",
        "count": 14
      }
    ],
    "level": [
      {
        "value": "beginner",
        "count": 632
      },
      {
        "value": "intermediate",
        "count": 326
      },
      {
        "value": "advanced",
        "count": 28
      },
      {
        "value": "beginner ",
        "count": 3
      },
      {
        "value": "Intermediate",
        "count": 2
      },
      {
        "value": "Advanced",
        "count": 1
      },
      {
        "value": "Beginner",
        "count": 1
      },
      {
        "value": "Intermediate ",
        "count": 1
      },
      {
        "value": "intermediate ",
        "count": 1
      }
    ],
    "role": [
      {
        "value": "developer",
        "count": 174
      },
      {
        "value": "solution-architect",
        "count": 130
      },
      {
        "value": "business-user",
        "count": 108
      },
      {
        "value": "devops-engineer",
        "count": 106
      },
      {
        "value": "administrator",
        "count": 105
      },
      {
        "value": "functional-consultant",
        "count": 75
      },
      {
        "value": "data-scientist",
        "count": 56
      },
      {
        "value": "maker",
        "count": 56
      },
      {
        "value": "student",
        "count": 56
      },
      {
        "value": "ai-engineer",
        "count": 47
      }
    ],
    "product": [
      {
        "value": "azure",
        "count": 344
      },
      {
        "value": "github",
        "count": 109
      },
      {
        "value": "azure-devops",
        "count": 84
      },
      {
        "value": "azure-cognitive-services",
        "count": 54
      },
      {
        "value": "dynamics-365",
        "count": 45
      },
      {
        "value": "m365",
        "count": 40
      },
      {
        "value": "azure-machine-learning",
        "count": 34
      },
      {
        "value": "power-platform",
        "count": 32
      },
      {
        "value": "ai-builder",
        "count": 29
      },
      {
        "value": "power-automate",
        "count": 29
      }
    ],
    "keyPhrases": [
      {
        "value": "GitHub",
        "count": 103
      },
      {
        "value": "Azure Pipelines",
        "count": 69
      },
      {
        "value": "GitHub Actions",
        "count": 66
      },
      {
        "value": "module",
        "count": 50
      },
      {
        "value": "organization",
        "count": 49
      },
      {
        "value": "CI/CD pipeline",
        "count": 48
      },
      {
        "value": "Microsoft",
        "count": 48
      },
      {
        "value": "use",
        "count": 48
      },
      {
        "value": "DevOps taxonomy",
        "count": 44
      },
      {
        "value": "developers",
        "count": 43
      }
    ]
  },
  "value": []
}
```

## 4. Courses: sorting by duration
Query:
```json
{
  "search": "*",
  "filter": "duration_minutes ge 1",
  "orderby": "duration_minutes asc",
  "select": "title,duration,duration_minutes",
  "top": 5
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "value": [
    {
      "@search.score": 1,
      "title": "Onboarding - Technology Policies ",
      "duration": "1",
      "duration_minutes": 1
    },
    {
      "@search.score": 1,
      "title": "Onboarding - Time Tracking ",
      "duration": "1",
      "duration_minutes": 1
    },
    {
      "@search.score": 1,
      "title": "Ethics in AI",
      "duration": "1",
      "duration_minutes": 1
    },
    {
      "@search.score": 1,
      "title": "Remote work",
      "duration": "1",
      "duration_minutes": 1
    },
    {
      "@search.score": 1,
      "title": "Workplace Health",
      "duration": "1",
      "duration_minutes": 1
    }
  ]
}
```

## 5. Library: keyword filter and key phrase facet, with a small response
Query:
```json
{
  "search": "*",
  "filter": "keyPhrases/any(k: k eq 'machine learning')",
  "facets": ["keyPhrases,count:10"],
  "select": "title",
  "count": true,
  "top": 5
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('papers')/$metadata#docs(*)",
  "@odata.count": 12,
  "@search.facets": {
    "keyPhrases": [
      {
        "value": "Fig.",
        "count": 11
      },
      {
        "value": "changes",
        "count": 11
      },
      {
        "value": "machine learning",
        "count": 11
      },
      {
        "value": "crossmark",
        "count": 10
      },
      {
        "value": "licenses",
        "count": 10
      },
      {
        "value": "link",
        "count": 10
      },
      {
        "value": "medium",
        "count": 10
      },
      {
        "value": "number",
        "count": 10
      },
      {
        "value": "Creative Commons Attribution 4.0 International License",
        "count": 9
      },
      {
        "value": "creativecommons",
        "count": 9
      }
    ]
  },
  "value": [
    {
      "@search.score": 1,
      "title": "Köchling-Wehner2020_Article_DiscriminatedByAnAlgorithmASys.pdf"
    },
    {
      "@search.score": 1,
      "title": "Liang-Lin2021_Article_MachineLearningForDigitalTry-o.pdf"
    },
    {
      "@search.score": 1,
      "title": "s13640-020-00545-z.pdf"
    },
    {
      "@search.score": 1,
      "title": "s40064-015-1515-4.pdf"
    },
    {
      "@search.score": 1,
      "title": "s40294-016-0016-9.pdf"
    }
  ]
}
```

## 6. Library: sorting by title
Query:
```json
{
  "search": "*",
  "orderby": "title asc",
  "select": "title",
  "top": 5
}
```

Output:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('papers')/$metadata#docs(*)",
  "value": [
    {
      "@search.score": 1,
      "title": "Köchling-Wehner2020_Article_DiscriminatedByAnAlgorithmASys.pdf"
    },
    {
      "@search.score": 1,
      "title": "Liang-Lin2021_Article_MachineLearningForDigitalTry-o.pdf"
    },
    {
      "@search.score": 1,
      "title": "s13173-013-0117-7.pdf"
    },
    {
      "@search.score": 1,
      "title": "s13640-018-0373-8.pdf"
    },
    {
      "@search.score": 1,
      "title": "s13640-020-00545-z.pdf"
    }
  ]
}
```
