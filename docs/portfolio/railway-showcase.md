# Railway Portfolio Showcase

This branch deploys the static portfolio page from the existing Web project. It does not run the response application, Web API, database, authentication, AI services, Azure integrations, or background workers.

## Railway service settings

Connect the `AI-Emergency-Response` GitHub repository and select branch `deploy/portfolio-showcase`. Keep the service root directory at `/` so the Docker build context includes the repository projects.

Set the service variable:

```text
ASPNETCORE_ENVIRONMENT=PortfolioShowcase
```

Set `RAILWAY_DOCKERFILE_PATH` to:

```text
docker/Dockerfile.web
```

Railway injects `PORT`. The showcase validates it and listens on `0.0.0.0:$PORT`. Keep the Dockerfile's default start command (`dotnet EmergencyResponse.Web.dll`); no extra command, service, database, or add-on is needed.

Configure the Railway health check path as:

```text
/health/ready
```

Railway expects a successful 2xx response from the configured health check before activating the deployment. See [Railway Dockerfiles](https://docs.railway.com/builds/dockerfiles) and [Railway health checks](https://docs.railway.com/deployments/healthchecks).

## Local checks

From the repository root:

```powershell
docker build -f docker/Dockerfile.web -t ai-emergency-response-portfolio-showcase .
docker run --rm -p 5317:5317 -e ASPNETCORE_ENVIRONMENT=PortfolioShowcase -e PORT=5317 ai-emergency-response-portfolio-showcase
```

Then verify `/` and `/health/ready` return 200 and `/Account/Login` returns 404. The hosted page is a project portfolio with static screenshots, not the working response application.