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

Additional requirements were fulfilled in combination with the necessary requirements. These were

The use of a 3rd party api to change the currency of the amounts in any given situation that is updated in realtime. The API is from the exchangerate-v4 and thus it suffices for a 3rd party use.

The deployment of a CI/CD Pipeline in gitlab. Implementing a `.gitlab-ci.yml` that builds, deploys and vm_deploys such that the Virtual Machine can then pull from the pipeline has also been created. 

The inclusion of an additional endpoint in the form of Merchants. Filtering through and checking the merchants using a seperate endpoint was not included in the requirements and thus it suffices to consider it an additional endpoint.

The automatic generation of the specifications of the backend. Each commit there got something changed in the `backend` folder, the CI/CD Pipeline will automaticly generate a new valid spec.json file and save it as an artifact.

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

Kailu Lorenzo Pucciarelli (S5879183): 

The AI I used was ChatGPT 4.0 for understanding concepts and guidance with my programming for backend, frontend and a little of docker.

The prompts used were:
- "never  give me the code and just guide me with implementing the backend. I have this project and need to implement it in C# using .Net ASP Core Web Api but I have never used it. can you give me a rundown of it?"
- "what are repositoties? are they to connect the git?"
- "what re .envs? "
- "why do i need a seperate folder with a seperate model called apiModel? can I not just the same model in the Model folder?"
- "how do I sintall the dotnet in my linux distro? I have kubunty"
- "what possible files ould I omit from the .gitignore for the backend?"
- "what is docker?"
- "how do I step up docker on my compuer?"
- "why is docker compsoe not working/"
- "i downloade it like ou told me to and it returns with version not dound?????"
- "why is docker not workkkkingi on m y compyer fdslifhsdifjaiof8. I need compsoe no? I ahve donwnloaded it but doesn;t work ijfioaoufdisjf"
- "whats a database context for my project> Like what does it do?"
- "how do i curl my backend to see if it responds"
- "how do I start up my backend in my terminal? Like what commands do I need to use"
- "can you give me a dummy prompt in the curl to test my api backend. Idk if it works or not yet and I wanna check the GET request"
- "why do I have appsettings.Development.json, is it useful? Can i not just have appsettings.jsona nd remove the other one?"
- "whats a dockerfile?"
- "why use docker and split them into containers"
- "is docker like a self contained entity that has all the references in it? like for example it is a box with items inside and you can update the items and ship the box anywhere and anyoe has access to the contenet of the box so long as they have it?"
- "why is my databse dump not working. I downloaded a databaseDump.sql from my friend and he told me how to install it, like put it into the data/sql and it should run up but its just causing errors. it doesn't want to fill the db"
- "how does the frontend know or access the api from the backend? does it reference each other?"
- "I want to test if the backend returns json or not, can you give me a curl that checks if the request is valid or not and then if it returns html?"
- "what is vue and why when i lok at the files, all the text is just white? im in vs, am i missing something?"
- "how does vue work? is it just like a plugin like laravel but for frontend? "
- "my frind made a basic frontend page but the page isnt good plus there is not routing, any idea how i could implement that? "
- "can you give me a basic dummy template for the home page and analytics page? I wanna see if the routing works"
- "what the hell are there errors from vue on these filters like this one?     options: Record<string | number | boolean, string> Type 'string | number | boolean' does not satisfy the constraint 'string | number | symbol'.
  Type 'boolean' is not assignable to type 'string | number | symbol'.ts-plugin(2344)? the code runs just fine but the code that my firned implemented ha these errors?"
- "can you help me he styling for the Analytics page? it looks ugly as shit and my eyes burn from it"
- "can you help with the set up of city average amount transactions? I have the endpoint sey u already in the backend with the apicontroller.cs and it returns everything I need."

Most of the prompts provided me with relative clarity on the questions I asked. It allowed me to narrow my focus on specific and key parts that previously I could not understand and guide me just enough that it would allow me to still challenge myself to learn. It allowed me to learn the use of C# .Net ASP WEB API and its intricacies. It also allowed me to learn Vue.js framework with a bit of TypeScript. However, it did waste my time for certain prompts as I could have simply gone to the documentation and learn from there. Additionally, the AI would annoy me at times to the point where I smash my desk with the answer it gives (the set up of docker being the main issue). This is a rising issue with the overall use of AI as although it looks great to use, the hallucinations and misinformation it spreads caused me numerous fits with my desk sadly.

Example:
- "what are composables and components in vue? are they necessary? can i not just the page?"
```
Ah, you’re diving into the core architecture of Vue 3—this can get a little nuanced, but I’ll break it down carefully. Let’s go step by step.

1. Components in Vue

What they are:
Components are reusable pieces of UI. Think of them as custom HTML elements that encapsulate template + logic + styling.

For example, a button component:

<!-- MyButton.vue -->
<template>
  <button @click="handleClick">{{ label }}</button>
</template>

<script setup>
const props = defineProps({
  label: String
})
function handleClick() {
  alert('Clicked!')
}
</script>

<style scoped>
button { background-color: blue; color: white; padding: 8px 12px; }
</style>


You can use it anywhere in your app:

<MyButton label="Save" />


Why use components:

Reusability (write once, use everywhere)

Separation of concerns (UI, logic, styles together but isolated)

Easier testing & maintenance

Makes your app more modular

2. Composables in Vue (Vue 3 / Composition API)

What they are:
Composables are functions that encapsulate reusable logic. They don’t define UI; they define behavior. Usually, these are written in a separate .js or .ts file and imported where needed.

Example: a composable to track window size:

// useWindowSize.js
import { ref, onMounted, onUnmounted } from 'vue'

export function useWindowSize() {
  const width = ref(window.innerWidth)
  const height = ref(window.innerHeight)

  function update() {
    width.value = window.innerWidth
    height.value = window.innerHeight
  }

  onMounted(() => window.addEventListener('resize', update))
  onUnmounted(() => window.removeEventListener('resize', update))

  return { width, height }
}


Then in a component:

<script setup>
import { useWindowSize } from './useWindowSize'

const { width, height } = useWindowSize()
</script>

<template>
  <p>Window: {{ width }} x {{ height }}</p>
</template>


Why use composables:

Encapsulate logic, not UI

Reuse across components/pages

Keeps components clean and focused on the template

3. Are they necessary?

No, not strictly.

You can technically write everything in a single page component.

For small projects, this is fine.

But as your app grows:

Pages get huge and messy

Logic duplication becomes a problem

Testing/reusing parts becomes harder

Think of it like Lego blocks:

Pages = big Lego structures

Components = mini Lego bricks

Composables = instructions to build parts of the bricks repeatedly

4. When can you skip components/composables?

Tiny app with 1–2 pages

No repeated logic or UI

You’re okay with some duplication

Otherwise, Vue encourages breaking things down. It’s not mandatory, but it’s a best practice.

💡 Quick analogy:

Component: a reusable widget like a button or navbar

Composable: a reusable function like “fetch data from API” or “track mouse position”

Page: the overall view that uses components and composables

If you want, I can draw a diagram showing how pages, components, and composables interact—it makes it super intuitive.

Do you want me to do that?
```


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


# Sem Visser
Prompts(chatGPT);
terminal commands, many short questions like;
- git cherry-pick b841678..68cdac4 which commits will this actually pick?
- git, how to force pull, ignoring any conflicts, just get all the new stuff.
- docker, got container running with mariadb, is there easy command to count rows/tables etc. like a little overview. 
- ef migrations, how exactly does this work. I just updated models, how do I make sure things are going correct in the right order, and I dont screw up the whole db again.
- should I just delete everything and start over?
- regex for string either "Swipe Transaction" or "Online Transaction"

databaseSeeder/databaseDump.sql (long conversation discussing, irritating, because ai was not as usefull as hoped) conversation was like:
- questions about if there are libraries, to make sure it will read the csv data file without errors etc
- questions about speeding things up, alternatives. I know about the possibility of a databasedump.sql. but that would require first manually creating one right. How do we do that. And how do we make sure that it like follows the migrations we got/make
- fixing some errors etc.
- is it best practise, even though we got like a databasedump, to have a seeder, that would initialize the db with the correct tables etc, if there is no dumpfile? 

ASP.NET Core;
- stuff about error messages; The first thing in endpoint controllers we are checking if (!ModelState.IsValid) return BadRequest(ModelState); But this actually never gets called does it? because the return is not like BadRequest, but it is a validationproblem. 
- Can we make our own validationProblem later during like the manual validation of the data. 

csvformatter;
after first searching the whole web, trying everything, trying to work around nested objects showing in csv format, error messages also getting formatted and what not. chatGPT was not really usefull. I gave up, and finally chatGPT gave up aswell; after shouting 200 times to fix the problems, it finally gave a somewhat working solution.

swagger:
- ASP.net Core backend, using swaggerUI. currently it shows no summary, and like no details about parameters. it should be possible to like have comments in the code, that show up on swaggerui aswell right.
- it should be possible to like automaticly generate like a spec file from a backend right, ASP.net Core. 
- Possible to generate it without running the backend(which needs the db running...) but just from static command?
- We dont have a startup() function, it seems that that is the problem that we cant use the swagger tofile command. Is there an easy workaround? or is there an easy way to like run the backend without connecting to database, but generating the specifications?
- could you search more the web, and give me some sources of stuff that talks about the startup() class?

Conclusion:
Generative AI is good at small tasks. Most of the terminal commands were perfectly good, and gave a faster answer than searching the web would. At bigger tasks, problems that were formed in multiple files, an usefull answer was not always immediately found. If there is not as much information to find about the issue on the internet, it's a bit of a gamble whether chatGPT could give good help. With the automatic specification generation for example, without running the backend. Ai gave me quickly from the most random sources, but usefull link to people that got the same problem / a solution. For another case, the csvformatter; chatGPT went more in a loop, 'fixing' issues the same way 20 times. 
In the end, I think my usage of generative ai in general had a positive impact on time usage. If after the first propmt, the ai was not as usefull as anticipated, immediately switching away from it gave the most benefits. 