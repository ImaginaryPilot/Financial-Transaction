# Report

This file contains a short report on the decision making and reflective analysis on the application that is to be delivered.

## Basis of Selection

For our project, we as a group concluded on certain technologies to be used for development. We narrowed the tools to:
* Frontend - Vue.js (TypeScript)
* Backend - ASP.NET Web API (C#)

Initially we chose FastAPI for the backend, however upon further discussion, we changed to ASP.NET Web API using C# as the tutorials in the course were mainly based upon this language and Kailu (s5879183) has some prior experience using C#. 

For the frontend, we opted towards Vue.js using Typescript as this was a recommended option from the assignment document. In addition, the tutorials were conducted using JavaScript/TypeScript, thus it was easier to learn and implement in the project.

## Fulfillments
**Note:** We did not name our client id in snake case `client_id` but rather in camelCase `ClientId` and we were consistent of this throughout the entire project. 

Requirements 1 are all incorported in the `specification/spec.yml` file, which includes the entire design of the API which can be seen using the Swagger plugin. The endpoints designed indeed cover all possible actions of retrieving, creating, updating and deleting of a transaction, in addition to the design of the analytics with average and total amounts. The JSON is returned as a default from the API with the CSV representation possible if the user specifies.

Requirement 4 is fulfilled in the `backend` folder, which contains the implemented version of the API using C#. The documentation of the backend is appropriately included in the Swagger plugin when run or with the comments included. The DB persistence is ensured using mariadb. All requests and responses follow the API documentation and JSON with CSV are the only options returned.

Requirement 5 is fulfilled in the `frontend` folder, which contains the implemented version of the frontend for the Web app. All functionalities mentioned in the design and implemented in the backend are easily accessible using the UI created. The visuals are all done with the use of TypeScript and Vue. All endpoints required are implemented with their respective urls.

Requirement 6 is fulfilled in the root of the project with the `docker-compose.yml` which will run the entire web app with the singular command of `docker compose up` in the root terminal. The `.env`, although not accessible on the repository, has been incorporated to prevent any data leaks from reading the `docker-compose.yml` file itself. 

Requirement 7 is fulfilled with this report and the comments added through the source code provided.

Requirement 8 is fulfilled in the `projectPlan.md` file which contains a section on the use of Generative AI and the policy our group created and abides by.

Requirement 9 is fulfilled within this report with the section below called Generative AI Use.

## Maturity of RESTful API

As maturity could be interpreted in many different ways, we initially would like to define what a mature RESTful API would mean. We used the Richardson REST Maturity Model to discern our very own API.

We believe the maturity level of our API to be Level 2 (HTTP Verbs) as we handle all the URI rules well (Hyphens used, Underscores not used, Lowercase in URI and no file extensions in URI). Additionally, we use the `/` sparingly and only when we wish to indicate a hierarchy.

The API follows the Query Parameters well, with the paging, filtering and sorting all are included as specific parameters in the URI. 

```
http://localhost:3001/transactions?limit=5&offset=5
http://localhost:3001/transactions?year2010&limit=100&offset=0&order-dir=asc&order-by=date
```

The API returns the correct Status Codes in any given situation. For instance if a request was working, it would return 200. 

```
frontend  |  HTTP  1/8/2026 6:02:02 PM 172.18.0.1 GET /transactions
frontend  |  HTTP  1/8/2026 6:02:02 PM 172.18.0.1 Returned 200 in 11 ms
frontend  |  HTTP  1/8/2026 6:02:02 PM 172.18.0.1 GET /assets/index-CxcxjPZP.js
frontend  |  HTTP  1/8/2026 6:02:02 PM 172.18.0.1 GET /assets/index-COGZgLLV.css
frontend  |  HTTP  1/8/2026 6:02:02 PM 172.18.0.1 Returned 304 in 2 ms
frontend  |  HTTP  1/8/2026 6:02:02 PM 172.18.0.1 Returned 304 in 2 ms
```

However, we believe the API Maturity Level is not 3 as we do not handle Hypermedia Controls and HATEOAS (Hypermedia as Transfer Engine Of Application State), nor do we use effective versioning. This is due to the fact that our API already handles the endpoints directly and for the scope of our project, having multiple links are unnecessary to be returned in the json.

## Distribution of Work

We had some discussion on the workload and how to distribute it effectively. Incorporating the individual experiences have on certain technologies, we distributed the work as:
* Kailu (s5879183) - Backend
* Sem (s5585112) - API design, Docker (Deployment), Database Dump
* Radu (s5863430) - Frontend

This, however, is just a general guideline on how the distribution of work was done. In reality, we all inputted in the different bits of the Web app development. Moreover, we would hold meet ups regularly and discuss in person or over WhatsApp on the changes and future plans of our development processes.

## Generative AI Use

This section contains the uses of AI, with the prompts used, usefulness and overall reflection of AI.

