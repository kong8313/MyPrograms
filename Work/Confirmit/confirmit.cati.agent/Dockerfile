FROM confirmithorizonsdev.azurecr.io/rfcurated/dotnet/sdk:10.0-jammy-rfcurated AS sdk
USER root
ARG NuGetPackageSourceKey \
    NuGetPackageSourceUrl \
    NuGetPackageSourceCredentials
ENV NuGetPackageSourceCredentials_$NuGetPackageSourceKey=$NuGetPackageSourceCredentials
RUN dotnet nuget add source --name $NuGetPackageSourceKey $NuGetPackageSourceUrl
RUN dotnet nuget trust source nuget.org --source-url https://api.nuget.org/v3/index.json
RUN mkdir -p /src/app/Confirmit.Cati.Agent
WORKDIR  /src/app/Confirmit.Cati.Agent

FROM sdk AS builder
RUN mkdir -p /artifacts/PublishOutput
ENV TEAMCITY_PROJECT_NAME=Confirmit.Cati.Agent
COPY code/Confirmit.Cati.Agent.sln ./code/
COPY code/src/Confirmit.Cati.Agent/Confirmit.Cati.Agent.csproj ./code/src/Confirmit.Cati.Agent/
COPY code/test/Confirmit.Cati.Agent.xUnitTests/Confirmit.Cati.Agent.xUnitTests.csproj ./code/test/Confirmit.Cati.Agent.xUnitTests/
COPY code/test/Confirmit.Cati.Agent.xIntegrationTests/Confirmit.Cati.Agent.xIntegrationTests.csproj ./code/test/Confirmit.Cati.Agent.xIntegrationTests/
RUN dotnet restore ./code/
COPY ./code ./code
RUN dotnet test --no-restore --logger "console;verbosity=normal" --verbosity normal code/test/Confirmit.Cati.Agent.xUnitTests
RUN dotnet publish --no-restore --configuration Release --output /artifacts/PublishOutput code/src/Confirmit.Cati.Agent/Confirmit.Cati.Agent.csproj

FROM confirmithorizonsdev.azurecr.io/confirmit/whitesource-environment:1 AS whitesource-scanning
ARG OSS_Params
ENV OSS_Params=${OSS_Params}
COPY --from=builder /src/app/Confirmit.Cati.Agent/code /usr/src/data

FROM builder AS integrationtest-runner
ARG Confirmit__ServiceVersion
ENV Confirmit__ContainerEnvironment=true \
    Confirmit__ServiceVersion=${Confirmit__ServiceVersion}
ENTRYPOINT ["dotnet", "test", "--no-restore", "--no-build", "--logger", "console;verbosity=normal", "--verbosity", "normal", "code/test/Confirmit.Cati.Agent.xIntegrationTests"]
RUN dotnet build --no-restore code/test/Confirmit.Cati.Agent.xIntegrationTests

FROM sdk AS app-dev
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    Confirmit__ContainerEnvironment=true \
    Confirmit__Logging__EnableLogToStdStreams=true \
    DOTNET_WATCH_RESTART_ON_RUDE_EDIT=true
RUN curl -sSL https://aka.ms/getvsdbgsh | /bin/sh /dev/stdin -v latest -l /vsdbg
ENTRYPOINT ["dotnet", "watch", "run", "--project", "code/src/Confirmit.Cati.Agent/Confirmit.Cati.Agent.csproj"]
COPY code/src/Confirmit.Cati.Agent/Confirmit.Cati.Agent.csproj ./code/src/Confirmit.Cati.Agent/
RUN dotnet restore code/src/Confirmit.Cati.Agent/Confirmit.Cati.Agent.csproj
COPY . .

FROM confirmithorizonsdev.azurecr.io/rfcurated/dotnet/runtime:10.0-jammy-rfcurated AS app-production
COPY --from=pyroscope/pyroscope-dotnet:0.13.0-glibc /Pyroscope.Profiler.Native.so /app/Pyroscope.Profiler.Native.so
COPY --from=pyroscope/pyroscope-dotnet:0.13.0-glibc /Pyroscope.Linux.ApiWrapper.x64.so /app/Pyroscope.Linux.ApiWrapper.x64.so
ARG Confirmit__ServiceVersion \
    Confirmit__InstallationDate
ENV CORECLR_PROFILER={BD1A650D-AC5D-4896-B64F-D6FA25D6B26A} \
    CORECLR_PROFILER_PATH=/app/Pyroscope.Profiler.Native.so \
    LD_PRELOAD=/app/Pyroscope.Linux.ApiWrapper.x64.so \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    Confirmit__ContainerEnvironment=true \
    Confirmit__Logging__EnableLogToStdStreams=true \
    Confirmit__ServiceVersion=${Confirmit__ServiceVersion} \
    Confirmit__InstallationDate=${Confirmit__InstallationDate}
WORKDIR /app
USER $APP_UID
ENTRYPOINT ["dotnet", "Confirmit.Cati.Agent.dll"]
COPY --from=builder /artifacts/PublishOutput/ .

FROM sdk AS nuget-builder
COPY OctopusDeploy/OctopusDeploy.csproj ./OctopusDeploy/
RUN dotnet restore ./OctopusDeploy/ --packages /packages

FROM confirmithorizonsdev.azurecr.io/octopusdeploy/octo:7.4.3518-alpine AS nuget-production
WORKDIR /src
RUN mkdir DeployScripts
COPY --from=nuget-builder \
     /packages/confirmit.deployment.deployservicewithoctopus/*/Content/DeployScripts/ConfigurationFileUtils.ps1 \
     /packages/confirmit.deployment.deployservicewithoctopus/*/Content/DeployScripts/ConfirmitUtils.ps1 \
     /packages/confirmit.deployment.deployservicewithoctopus/*/Content/DeployScripts/WindowsServicesConfiguration.ps1 \
      DeployScripts/
ARG Confirmit__AppVersion
COPY --from=builder /artifacts/PublishOutput/ .
COPY OctopusDeploy/DeployScripts/Local.Config.ps1 \
     ./DeployScripts/
COPY OctopusDeploy/Deploy.ps1 \
     OctopusDeploy/PostDeploy.ps1 \
     ./
RUN octo pack \
    --id=Confirmit.Cati.Agent \
    --format=NuPkg \
    --version=${Confirmit__AppVersion} \
    --outFolder=/artifacts \
    --author=Confirmit \
    --title="Confirmit.Cati.Agent" \
    --description="Confirmit.Cati.Agent"
