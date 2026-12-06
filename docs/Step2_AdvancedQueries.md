## 1. filtering `courses`

Query:
```json
{
  "search": "*",
  "filter": "source eq 'MS Learn' and level eq 'beginner'",
  "select": "title,source,level,role,product",
  "count": true,
  "top": 5
}
```

Results:
```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "@odata.count": 624,
  "value": [
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Run quality tests in your build pipeline by using Azure Pipelines",
      "level": "beginner",
      "role": "solution-architect",
      "product": "azure-devops"
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Enable business users with key AI use cases",
      "level": "beginner",
      "role": "functional-consultant",
      "product": "power-platform"
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Get started with AI Builder Text recognition",
      "level": "beginner",
      "role": "business-user",
      "product": "ai-builder"
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Characterize DevOps Continuous Collaboration and Continuous Improvement",
      "level": "beginner",
      "role": "developer",
      "product": "azure"
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Automate Node.js deployments with Azure Pipelines",
      "level": "beginner",
      "role": "solution-architect",
      "product": "azure"
    }
  ]
}
```

## 2. Facets on Courses
```json
{
  "search": "*",
  "facets": ["source", "level", "role", "product"],
  "count": true,
  "top": 0
}
```

Result:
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
    ]
  },
  "value": []
}
```

## 3. Soring courses by rating
```json
{
  "search": "*",
  "orderby": "rating_average desc",
  "select": "title,source,rating_average",
  "top": 5
}
```

```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('courses')/$metadata#docs(*)",
  "value": [
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Get started with Git and GitHub in Visual Studio",
      "rating_average": 5
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Get started with Git and GitHub in Visual Studio",
      "rating_average": 5
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Get started with Git and GitHub in Visual Studio",
      "rating_average": 5
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Get started with Git and GitHub in Visual Studio",
      "rating_average": 5
    },
    {
      "@search.score": 1,
      "source": "MS Learn",
      "title": "Get started with Git and GitHub in Visual Studio",
      "rating_average": 5
    }
  ]
}
```

## 4. Facets on `library`
```json
{
  "search": "*",
  "facets": ["persons", "organizations"],
  "count": true,
  "top": 0
}
```

```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('papers')/$metadata#docs(*)",
  "@odata.count": 20,
  "@search.facets": {
    "persons": [
      {
        "value": "Liu",
        "count": 8
      },
      {
        "value": "Zhu",
        "count": 7
      },
      {
        "value": "Lee",
        "count": 6
      },
      {
        "value": "Zhang",
        "count": 6
      },
      {
        "value": "Wang",
        "count": 5
      },
      {
        "value": "Yang",
        "count": 5
      },
      {
        "value": "Li",
        "count": 4
      },
      {
        "value": "Yu",
        "count": 4
      },
      {
        "value": "niques",
        "count": 4
      },
      {
        "value": "Bayes",
        "count": 3
      }
    ],
    "organizations": [
      {
        "value": "ACM",
        "count": 9
      },
      {
        "value": "IEEE",
        "count": 9
      },
      {
        "value": "SVM",
        "count": 7
      },
      {
        "value": "Springer",
        "count": 7
      },
      {
        "value": "Creative Commons",
        "count": 6
      },
      {
        "value": "Google",
        "count": 5
      },
      {
        "value": "Springer Nature",
        "count": 5
      },
      {
        "value": "Amazon",
        "count": 4
      },
      {
        "value": "ing",
        "count": 4
      },
      {
        "value": "s",
        "count": 4
      }
    ]
  },
  "value": []
}
```

## 5. Sorting by title in papers
```json
{
  "search": "*",
  "orderby": "title asc",
  "select": "title,persons",
  "top": 5
}
```

```json
{
  "@odata.context": "https://courselib-ai-search-service.search.windows.net/indexes('papers')/$metadata#docs(*)",
  "value": [
    {
      "@search.score": 1,
      "title": "Köchling-Wehner2020_Article_DiscriminatedByAnAlgorithmASys.pdf",
      "persons": [
        "Alina Köchling1",
        "Marius Claus Wehner1",
        "Alina Köchling",
        "Möhlmann",
        "Zalmanson",
        "Chalfin",
        "Lindebaum",
        "Silverman",
        "Waller",
        "Carey",
        "Smith",
        "Savage",
        "Bales",
        "Walker",
        "Wilson",
        "Suen",
        "McDonald",
        "McColl",
        "Michelotti",
        "Woods",
        "Langer",
        "Florentine",
        "Raghavan",
        "Lepri",
        "Lee",
        "Simbeck",
        "Barocas",
        "Selbst",
        "Suresh",
        "Guttag",
        "Chander",
        "Dwork",
        "Diakopoulos",
        "Dastin",
        "Miller",
        "Pasquale",
        "Kaibel",
        "Huselid",
        "Ötting",
        "Maier",
        "Tambe",
        "Cappelli",
        "Russell",
        "Norvig",
        "Kaplan",
        "Haenlein",
        "Paschen",
        "Shin",
        "Murphy",
        "Kael-",
        "bling",
        "Bengio",
        "Deng",
        "Yu",
        "Kauermann",
        "Kuechenhoff",
        "Goodfellow",
        "Kahneman",
        "Friedman",
        "Nissenbaum",
        "Cheng",
        "Hackett",
        "Roscher",
        "Veale",
        "Datta",
        "Barfield",
        "Pagallo",
        "Wolpert",
        "Macready",
        "Leventhal",
        "Hardt",
        "Persson",
        "Bertrand",
        "Frijters",
        "Cascio",
        "Aguinis",
        "Meade",
        "Fetzer",
        "Roth",
        "Bobko",
        "Bartlett",
        "Cropanzano",
        "Cohen-Charash",
        "Spector",
        "Bauer",
        "McCarthy",
        "Hausknecht",
        "Van Hoye",
        "Petticrew",
        "Roberts",
        "Crossan",
        "Apaydin",
        "Siddaway",
        "Gough",
        "Lipsey",
        "Ferguson",
        "Brannick",
        "Moher",
        "Yarger",
        "Varghese",
        "Horton",
        "Gil-Lafuente",
        "Podsakoff",
        "Morrison",
        "ra"
      ]
    },
    {
      "@search.score": 1,
      "title": "Liang-Lin2021_Article_MachineLearningForDigitalTry-o.pdf",
      "persons": [
        "Junbang Liang1",
        "Ming C. Lin1",
        "J. Liang",
        "M. C. Lin",
        "Liang",
        "Lin",
        "Young",
        "Poisson",
        "Yang",
        "Qiao",
        "Frobenius",
        "Huang",
        "Wang",
        "Zheng, Z. H.",
        "Zhang, H. T",
        "Zhang, F. L.",
        "Mu",
        ". J.",
        "Dibra",
        "Jain, H.",
        "Öztireli,",
        "Ziegler, R.",
        "M. HS-Nets",
        "Bălan, A. O.",
        "Black, M. J.",
        "Forsyth",
        "Torr, P.",
        "Lassner, C.",
        "Romero, J.",
        "Kiefel, M",
        "Bogo, F",
        "Black",
        "J",
        "Gehler, P. V.",
        "Loper",
        "M.",
        "Mahmood",
        "N",
        "Pons-Moll, G.",
        "Wei",
        "Ramakrishna, V",
        "Kanade, T.",
        "Sheikh",
        "Cao, Z.",
        "Simon, T.",
        "Wei, S.",
        "Y",
        "Mehta",
        "Sridhar, S",
        "Sotnychenko, O.",
        "Rhodin, H.",
        "Shafiei, M",
        "Seidel, H.",
        "P",
        "Xu",
        "W",
        "Casas, D",
        "Theobalt",
        "Alldieck, T.",
        "Magnor, M.",
        "Theobalt, C",
        "Moll, G.",
        "Kanazawa",
        "A.",
        "Jacobs, D. W.",
        "Malik, J.",
        "Varol",
        "G.",
        "Ceylan, D",
        "Russell, B.",
        "Yang, J.",
        "Laptev, I. Bodynet",
        "Zheng",
        "Z",
        "Yu, T.",
        "Wei, Y.",
        "Dai, Q.",
        "Liu, Y. Deephuman",
        "Saito",
        "S",
        "Huang, Z.",
        "Natsume, R.",
        "Morishima, S.",
        "Kanazawa, A.",
        "Li, H.",
        "Zhu",
        "Tung, T. Denserac",
        "Smith",
        "Loper, M.",
        "Mavroidis, P",
        "Romero",
        "Alldieck",
        "T.",
        "Bhatnagar",
        "B. L",
        "Kolotouros",
        "N.",
        "Pavlakos, G.",
        "Daniilidis",
        "Liang, J.",
        "Lin, M. C.",
        "Pan, Z. R.",
        "Amert, T.",
        "Wang, K.",
        "Yu, L.",
        "Berg, T.",
        "Lin, M",
        "C",
        "Yang, S.",
        "Lin, M. C",
        "Y. L.",
        "Liang, J. B.",
        "Koltun",
        "De Avila Belbute-Peres",
        "Smith, K. A.",
        "Allen, K.",
        "Tenenbaum, J.",
        "Kolter, J. Z.",
        "Degrave",
        "J.",
        "Hermans, M",
        "Dambre, J.",
        "Wyffels, F.",
        "Liu, J.",
        "Spielberg, A.",
        "Freeman, W. T.",
        "Wu, J.",
        "Rus",
        "W. ChainQueen",
        "Anderson",
        "L",
        "Li",
        "Carr, N.",
        "Ragan-Kelley, J.",
        "Durand, F.",
        "Liu",
        ". X",
        "Zeng",
        "Bruniaux",
        "Wang, J.",
        "Yao, J.",
        "Zhao, H.",
        ". Y.",
        "Popović, J.",
        "Mitra",
        "Junbang Liang",
        "Ming C. Lin",
        "Elizabeth",
        "Stevinson Iribe",
        "John R.",
        "Louise S.",
        "Emerita"
      ]
    },
    {
      "@search.score": 1,
      "title": "s13173-013-0117-7.pdf",
      "persons": [
        "Paulo Henrique Pisani",
        "Ana Carolina Lorena",
        "P. H. Pisani",
        "A. C. Lorena",
        "Braz",
        "J Braz",
        "sion",
        "erence",
        "Mendeley",
        "Gaines",
        "gally",
        "Montalvao",
        "Giot",
        "Killourhy",
        "Maxion",
        "Rodrigues",
        "Hosseinzadeh",
        "Krishnan",
        "Bartlow",
        "Cukic",
        "Chang",
        "Montalvao Filho",
        "Freire",
        "Gunetti",
        "Piccardi",
        "Monrose",
        "Rubin",
        "Yu e Cho",
        "Picardi",
        "jeffrey allen",
        "drizzle"
      ]
    },
    {
      "@search.score": 1,
      "title": "s13640-018-0373-8.pdf",
      "persons": [
        "Boping Zhang",
        "Zhang",
        "eling",
        "Huang",
        "Cheng",
        "hance",
        "Gabor",
        "quency",
        "sional",
        "den layer",
        "ameter",
        "Gaussian",
        "ian Laplace",
        "jacent",
        "Harris",
        "Zhu",
        "nally",
        "ginal",
        "Yang",
        "Patras",
        "P",
        "mak",
        "nique",
        "isosceles",
        "ton",
        "gine",
        "ority",
        "path",
        "chants"
      ]
    },
    {
      "@search.score": 1,
      "title": "s13640-020-00545-z.pdf",
      "persons": [
        "Haoliang Cui1",
        "Shuai Shao2*",
        "Shaozhang Niu1",
        "Chengjie Shi3",
        "Lingyu Zhou1",
        "Cui",
        "Kim",
        "Liu",
        "Peters",
        "Devlin",
        "Wu",
        "Malli",
        "Chen",
        "Ning",
        "Yin",
        "nally",
        "Bayes",
        "phrase",
        "D j",
        "j j",
        "Haoliang Cui",
        "Shuai Shao",
        "Y. Bengio",
        "R. Ducharme",
        "P. Vincent",
        "J. Mach.",
        "Kim Y.",
        "R. Johnson",
        "T. Zhang",
        "Otter D W",
        "Medina J R",
        "Kalita J K",
        "R. Jozefowicz",
        "W. Zaremba",
        "I. Sutskever",
        "Liu P",
        "Qiu X",
        "Huang X",
        "Peters M E",
        "Neumann M",
        "Iyyer M",
        "A. Vaswani",
        "N. Shazeer",
        "N. Parmar",
        "Devlin J",
        "Chang M W",
        "Lee K",
        "L. Wu",
        "M. Malli",
        "N. Said",
        "A. Fadlallah",
        "W. Chen",
        "M. Ning",
        "Libo",
        "Sun S",
        "Cheng Y",
        "Gan Z",
        "Yalniz I Z",
        "Jégou H",
        "Chen K",
        "Yaqiong Qiao",
        "Xiangyang Luo",
        "Chenliang Li",
        "Jinwei Wang",
        "Hao Wang",
        "Jian Li",
        "Yun-Qing Shi",
        "Sunil Kr. Jha"
      ]
    }
  ]
}
```