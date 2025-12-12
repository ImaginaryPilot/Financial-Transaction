# Financial Transactions

Kailu Lorenzo Pucciarelli (S5879183)

Sem Visser (S5585112)

Radu Andrei Bordescu (S5863430)

This document aims to focus on the development of the Financial Transactions CSV files available on Kaggle. The file
used for this project is the transactions data.csv. The Web App must process 3 consecutive years of data. The goal of
this project is to deliver to users both basic and advanced features based on this dataset as a Web app. Development
must take place in separate branch(es). Use the deliverable identifier to label the MR accordingly. All feedback to the
deliverables will be provided through comments on closing the respective MRs, and by opening a separate issue where
necessary.

## Deadlines

* [x] D0 (**November 18th 2025**): Self-enrollment into a group and submission of GitLab username through Brightspace.


* [x] D1 (**November 25th 2025**): Project plan outlining the deadlines for the rest of the deliverables as identified below,
  with the exception of the final (D5) deliverable which has a fixed deadline.


* [x] D2 (**December 2nd 2025**): API design and, optionally, specification.


* [x] D3 (**December 12th 2025**): Functioning but not necessarily complete back-end of the application that can be deployed
  through a Dockerfile and/or docker compose.

* [ ] Extra Soft deadline D3.5 (**December 19th 2025**): Functioning and complete back-end. 

* D4 (**January 6th 2025**): Functioning but not necessarily complete front-end of the application that can also be deployed
  through a Dockerfile and/or docker compose. This can be the same Dockerfile as for the front-end, or a separate one.


* D5 (**January 13th 2025**): Complete application, including its documentation, and the Docker compose file for
  automatically deploying it on the VM that has been provisioned for you.

## Generative AI Policy

This section contains the agreement between the 3 members of the group on the use of Generative and Assistative AIs.

For what purposes do you agree to allow the use of Generative AI?

* We agreed upon the use of AI for brainstorming to gauge different/alternative perspectives on the prompt at hand, in
  addition to a much broader idea and not specific instances.
* We agreed upon the use of AI for explaining new/existing concepts we encounter and struggle to understand.

What tools and models are permitted and going to be adopted?

* Perplexity
* ChatGPT v4

Under what circumstances will you use Generative AI?

* If a member does not understand the concept at hand, we may use the AI to explain it with examples.
* If a member encounters a new concept that after searching the internet (excluding any search browser AIs) and still
  have difficulties understanding, they may use the AI to explain and compare the results found on the internet to
  attain alternative perspectives to the concept and possible different designs to explore.

Additional remarks

* Copying and Pasting source code to a Generative AI expecting it to fix it for us is not allowed.
* Copying and Pasting any code the AI produces is not allowed.
* The use of any Assistative AIs (Copilot, etc) are not allowed.
* Any prompt that requires the code to be included for explanation of ideas must be consented by the member who produced
  the source code.

## Success Criteria

These are certain goals this project plan should aim to achieve for a refined product.

#### REQ_1 (Design and Document RESTful API):

1. [X] Retrieve, create, update, or delete a transaction identified by its unique id [SC#01]
2. [X] Retrieve and delete all available transactions for a specific client (identified by their client id), filtered
   for a
   specific month and year [SC#02]
3. [X] Retrieve the average amount per processed transaction (in USD) in a given city per month and year, excluding
   online
   transactions [SC#03]
4. [X] Retrieve the total amount in process transactions (in USD) per day at a given US state and for a given calendar
   month (e.g. all available Novembers), returned in batches of M = {10, 20, 50, 100} [SC#04]
5. [X] Retrieve the top or bottom N, N ≥ 1 maximum transaction amounts across all data either for a specific year or for
   the
   previous M, M ≥ 1 years, including the information about the specific moment (read: timestamp) and the city where
   this transaction took place or whether this transaction took place online (but not both). [SC#05]
6. [X] Implementing additional endpoints to the API of sufficient complexity and utility, and offering them as features
   in the UI front-end . [SC#06]

#### REQ_2 (Design each API endpoint):

1. [ ] Design an API endpoint to support JSON (application/json) [SC#07]
2. [ ] Design an API endpoint to support CSV (text/csv) [SC#08]
3. [ ] Design the default option of the API endpoint to be JSON if not specified. [SC#09]
4. [ ] The API endpoints must not return HTML representations under any circumstances, including error messages. [SC#10]

#### REQ_3 (Documentation of each API endpoint):

1. [ ] The name and short description of its functionality. [SC#11]
2. [ ] How to access the endpoint [SC#12]
3. [ ] What representations it accepts and returns [SC#13]
4. [ ] What errors are returned together with their meaning [SC#14]

REQ_4 (Back end API Implementation):

1. [ ] Implement the API as the back end of the Web App following the designs from REQ_1 and REQ_2. [SC#15]
2. [ ] Document the Implementation code of the API Back end. [SC#16]
3. [ ] Update the REST API Documentation and specifications in case of deviation from initial API Design. [SC#17]
4. [ ] Dockerise the REST API to a container. [SC#18]

REQ_5 (Front end):

1. [ ] All functionalities designed and implemented for the API must be easily accessible through a User Interface(
   UI). [SC#19]
2. [ ] Include a 3rd Party API to change the currency of the dataset. [SC#20]
3. [ ] Dockerise the Front End to a separate container from the Back End [SC#21]

REQ_6 (Test and Run):

1. [ ] Implement .env files to configure the ports on which the application will be made available on the Docker host
   where
   necessary. [SC#22]
2. [ ] Provide a docker-compose.yml file to start your application after running docker compose up in the root of your
   repository. [SC#23]
3. [ ] Implementing a CI/CD pipeline to automatically build, deploy, and run the Web app [SC#24]

#### REQ_7 (Documentation for App and Short Report):

1. [ ] Report documents technologies used for the application and the basis on which they were selected. [SC#25]
2. [ ] Report documents how the delivered application fulfilled all previous requirements above. [SC#26]
3. [ ] Report documents the level of maturity to the RESTful API and any potential issues with it. [SC#27]
4. [ ] Report documents the distribution of work among group members and the role(s) each member performed. [SC#28]
5. [ ] Documentation artifacts must be navigable and visible by browser preferably but not necessarily as markdown
   documents. [SC#29]
6. [ ] Source Code contains enough comments to be easily understandable in combination with the project report. [SC#30]

#### REQ_8: Generative AI Policy

1. [x] The Generative AI Policy is documented in the project report. [SC#31]

## Tools

* Front End - Vue.js (TypeScript)
* BackEnd - ASP.NET Web API (C#)
* Deployment - Docker
