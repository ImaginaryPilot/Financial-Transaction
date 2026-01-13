# Web Engineering Transactions API

This repository contains a transaction analytics API project for the course Web Engineering taught at RuG.

The project contains an API specification in OpenAPI 3.x format, a backend implementation in ASP.NET Core with C#, and a frontend in Vue.js with TypeScript. The application is containerized using Docker for easy deployment.

To start working with the codebase, clone the repository and open the directory in [VS Code](https://code.visualstudio.com/download). Make sure to install all the recommended extensions, to get the basic development experience up and running. This should help you get syntax highlighting and other integrations to work.

For more details on the project design, maturity analysis, and development process, see [REPORT.md](REPORT.md).

## Running the application

This application can be run using Docker. You will need to install Docker on your own PC. Instructions can be found all over the internet, [for Windows](https://docs.docker.com/desktop/windows/install/), [for Mac](https://docs.docker.com/desktop/mac/install/), as well as [for Ubuntu](https://docs.docker.com/engine/install/ubuntu/) and [other distros](https://docs.docker.com/engine/install/). On Linux distributions, Docker Compose should be installed [separately](https://docs.docker.com/compose/install/linux/).

Once you are set up, ensure you are running Docker Engine version >=19.03 by running `docker --version`, and you should make sure Docker Compose is installed by running `docker compose --help`.

The next step is to set up a configuration file `.env` by copying the template file `.env.example` and adjusting any settings you might want to adjust, but the defaults should work fine. Specifically, check whether the ports configured are suitable. For example, you might have a MySQL/MariaDB server running yourself on port 3306 already, then you would want to choose a different port.

**Note!**: You will need a database dump file in `data/sql/` to seed the database with transaction data, **before** running Docker Compose. This file is not included in the repository. Contact the project maintainers for access to the transaction dataset.

Finally, you can get going by running `docker compose up` in the project main directory. It should now automatically build the docker images and start the services: a MariaDB database, the ASP.NET Core backend, and the Vue.js frontend. It will also automatically seed the database based on the SQL export in the `/data/sql` folder. You will see the import process notices scroll by - wait until all data has been imported and the database is up. This might take a minute.
 
## Accessing the applicationsapplications:

- **Frontend**: Visit `http://localhost:5173` view the Vue.js web application
- **Backend API**: The REST API is available at `http://localhost:xxxx`
where you specify the ports you set in your `.env` file.

To simplify testing GET/POST/PUT requests, you can use the Swagger UI at the backend URL(`http://localhost:xxxx/swagger`, only if you run the backend in Development environment), or open the project in [VS Code](https://code.visualstudio.com/download) with the [OpenAPI plugin](https://marketplace.visualstudio.com/items?itemName=42Crunch.vscode-openapi) installed. If you then open the API specification ([specification/spec.yml](specification/spec.yml)) and open the interactive preview (`Ctrl+Shift+P`, search for "OpenAPI preview"), you can send requests directly from VS Code.

## Project Structure

- `backend/` - ASP.NET Core Web API implementation with Entity Framework
- `frontend/` - Vue.js + TypeScript frontend application
- `specification/` - OpenAPI specification
- `data/sql/` - Database seed file (gitignored, available upon request)
- `docker-compose.yml` - Docker Compose configuration for the full stack
- `.env.example` - Template for environment configuration
