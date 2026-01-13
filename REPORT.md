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


Radu Bordescu (S5863430):

The AI's that I used were Perplexity AI (used mostly for sources to learn VUE 3 and Typescript) and ChatGPT 4.0 (used mostly with errors related to docker and frontend - backend connectivity).

PerplexityAI:
The prompts used were:
- "what are the best frontend frameworks that work with c# backend and Typescript"
- "what are the advantages of using VUE vs React vs Angular"
- "what framework has the best support for Typescript" 
- "where can I learn VUE"
- "good vieos to learn VUE"
- "what is VITE"
- "how does VITE work"
- "how to config VITE to suit my needs for a frontend in VUE + Typescript and backend in C#"
- "what does docker do"
- "small video that explains docker"

Most answers pointed me to solid sources that i used in learning vue before starting the frontend development. It also helped me with chosing vue as a framework to work with, because most of the answers indicated that VUE is a much easier framework to learn compared to Angular or React and the compatibility with Typescript being high. It also coached me on a schedule to learn VUE and indicated the "friendliest" way to start learning this language. There may be more prompts used, but most of them are similar to the ones above, mainly asking for resources to learn doing something with a pleasant aspect for the UI. I also used it to better understand the structure of a website, the frontend and backend connectivity and docker informations.

ChatGPT 4.0:
The prompts used were mostly jibbrish from the terminal that start with "what is happening here" followed by a paste from the terminal with all the errors related to the Database, dockerfile, or connectivity between the frontend and backend. One such prompts more recently used was:
- "what is the problem here? [+] Building 2.7s (31/31) FINISHED                                                                                                 
 => [internal] load local bake definitions                                                                                    0.0s
 => => reading from stdin 1.11kB                                                                                              0.0s
 => [backend internal] load build definition from Dockerfile                                                                  0.0s
 => => transferring dockerfile: 2.10kB                                                                                        0.0s
 => [frontend internal] load build definition from Dockerfile                                                                 0.0s
 => => transferring dockerfile: 663B                                                                                          0.0s
 => [frontend internal] load metadata for docker.io/library/node:20-alpine                                                    0.4s
 => [backend internal] load metadata for mcr.microsoft.com/dotnet/aspnet:9.0                                                  0.1s
 => [backend internal] load metadata for mcr.microsoft.com/dotnet/sdk:9.0                                                     0.1s
 => [backend internal] load .dockerignore                                                                                     0.0s
 => => transferring context: 72B                                                                                              0.0s
 => [backend final 1/3] FROM mcr.microsoft.com/dotnet/aspnet:9.0@sha256:60d515df8920c0e75064da3aebe9f6f62e1a2b2a5211d545082c  0.0s
 => => resolve mcr.microsoft.com/dotnet/aspnet:9.0@sha256:60d515df8920c0e75064da3aebe9f6f62e1a2b2a5211d545082c54c1ad90029e    0.0s
 => [backend build 1/6] FROM mcr.microsoft.com/dotnet/sdk:9.0@sha256:ddc0e6d46a459d1c740dd9e3d2668bc50f24d420274fb751e39cbf7  0.0s
 => => resolve mcr.microsoft.com/dotnet/sdk:9.0@sha256:ddc0e6d46a459d1c740dd9e3d2668bc50f24d420274fb751e39cbf75154b9485       0.0s
 => [backend internal] load build context                                                                                     0.0s
 => => transferring context: 1.70kB                                                                                           0.0s
 => CACHED [backend final 2/3] WORKDIR /app                                                                                   0.0s
 => CACHED [backend build 2/6] WORKDIR /src                                                                                   0.0s
 => CACHED [backend build 3/6] COPY [backend.csproj, ./]                                                                      0.0s
 => CACHED [backend build 4/6] RUN dotnet restore "backend.csproj"                                                            0.0s
 => CACHED [backend build 5/6] COPY [., ./]                                                                                   0.0s
 => CACHED [backend build 6/6] RUN dotnet build "backend.csproj" --no-restore -c Debug -o /app                                0.0s
 => CACHED [backend publish 1/1] RUN dotnet publish "backend.csproj" -c Debug -o /app                                         0.0s
 => CACHED [backend final 3/3] COPY --from=publish /app .                                                                     0.0s
 => [backend] exporting to image                                                                                              0.0s
 => => exporting layers                                                                                                       0.0s
 => => exporting manifest sha256:d3788000fd7bec6c90a8b58f9c34d6f8887d02e2c966a2bcb48174f35b90dc2c                             0.0s
 => => exporting config sha256:0c063049409ae32b10348431dcfa913d6451f2adf659d2a67a3c83c6e31cd88b                               0.0s
 => => exporting attestation manifest sha256:ffcc9f86d2ff02092b1d0b10c889a837b0a155c203b21e5a947f0724b89fd834                 0.0s
 => => exporting manifest list sha256:fb286eb0d10370bbea78db4d2409f331eabe529a3de111dc4e454dfc127b745e                        0.0s
 => => naming to docker.io/library/group-30-project-backend:latest                                                            0.0s
 => => unpacking to docker.io/library/group-30-project-backend:latest                                                         0.0s
 => [backend] resolving provenance for metadata file                                                                          0.0s
 => [frontend internal] load .dockerignore                                                                                    0.0s
 => => transferring context: 2B                                                                                               0.0s
 => [frontend builder 1/6] FROM docker.io/library/node:20-alpine@sha256:658d0f63e501824d6c23e06d4bb95c71e7d704537c9d9272f488  0.0s
 => => resolve docker.io/library/node:20-alpine@sha256:658d0f63e501824d6c23e06d4bb95c71e7d704537c9d9272f488ac03a370d448       0.0s
 => [frontend internal] load build context                                                                                    0.0s
 => => transferring context: 119.80kB                                                                                         0.0s
 => CACHED [frontend builder 2/6] WORKDIR /app                                                                                0.0s
 => CACHED [frontend builder 3/6] COPY package.json package-lock.json* yarn.lock* pnpm-lock.yaml* ./                          0.0s
 => CACHED [frontend builder 4/6] RUN npm ci || npm install                                                                   0.0s
 => [frontend builder 5/6] COPY . .                                                                                           0.3s
 => [frontend builder 6/6] RUN npm run build                                                                                  1.7s
 => CACHED [frontend stage-1 3/4] RUN npm install -g serve                                                                    0.0s
 => [frontend stage-1 4/4] COPY --from=builder /app/dist ./dist                                                               0.0s
 => ERROR [frontend] exporting to image                                                                                       0.1s
 => => exporting layers                                                                                                       0.0s
 => => exporting manifest sha256:8b9f7f6be507f5fcec2e22fbc874d7341f9ffd38e8e72e0143b042090453fd41                             0.0s
 => => exporting config sha256:5c05953d374020231a1f036162d5540d8e0fffaaf97663d8a9c2d6341d47052b                               0.0s
 => => exporting attestation manifest sha256:04cd355a260fc40789d2284e934622c73477ba9507c039db72d295e62ae09b2c                 0.0s
 => => exporting manifest list sha256:af31029e1823a942dc69136ae35a23d7b0ffb698fa81e1a5a15019174f0558f9                        0.0s
 => => naming to docker.io/library/group-30-project-frontend:latest                                                           0.0s
 => => unpacking to docker.io/library/group-30-project-frontend:latest                                                        0.0s
------
 > [frontend] exporting to image:
------
[+] up 0/2
 ⠙ Image group-30-project-backend  Building                                                                                   2.7s 
 ⠙ Image group-30-project-frontend Building                                                                                   2.7s 
target frontend: failed to solve: failed to prepare extraction snapshot "extract-717177119-R-ZQ sha256:5e161a4284026ba348084f4f6d739bad0c15caebe75fea81ed10e88afe984262": parent snapshot sha256:b60f8521ac0882d55592e9fd7969c39078cffa20ffb62eb8d027123215dff218 does not exist: not found "

I noticed that after using ChatGPT for a while trying to understand what the errors were, i started noticing them by myself, resulting in using AI less and less for errors similar to the ones that i have asked before.

In conclusion, I think AI is a powerful tool that can help one improve their skills, but there were also times where the information given to me by ChatGPT or Perplexity that was wrong and got me into a spiral for searching errors that weren't there or losing my time with videos that were supposed to help me with learning VUE or Typescript that didn't have the language that i asked for, and instead a lot of basic information that i skimmed through in hopes of some helping me with the project. If used properly, AI can be a strong "study buddy", but it can also put sticks into your wheels and prevent you to improve.



