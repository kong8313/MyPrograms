FROM confirmithorizonsdev.azurecr.io/rfcurated/dotnet/sdk:10.0-jammy-rfcurated AS sdk
USER root
ARG NuGetPackageSourceKey \
    NuGetPackageSourceUrl \
    NuGetPackageSourceCredentials
ENV NuGetPackageSourceCredentials_$NuGetPackageSourceKey=$NuGetPackageSourceCredentials
RUN dotnet nuget add source --name $NuGetPackageSourceKey $NuGetPackageSourceUrl
RUN dotnet nuget trust source nuget.org --source-url https://api.nuget.org/v3/index.json
RUN mkdir -p /src/app/Confirmit.CatiSupervisor.Api
WORKDIR  /src/app/Confirmit.CatiSupervisor.Api

FROM sdk AS builder
RUN mkdir -p /artifacts/PublishOutput
ENV TEAMCITY_PROJECT_NAME=Confirmit.CatiSupervisor.Api
COPY code/Confirmit.CatiSupervisor.Api.sln ./code/
COPY code/src/Confirmit.CatiSupervisor.Api/Confirmit.CatiSupervisor.Api.csproj ./code/src/Confirmit.CatiSupervisor.Api/
COPY code/test/Confirmit.CatiSupervisor.Api.xUnitTests/Confirmit.CatiSupervisor.Api.xUnitTests.csproj ./code/test/Confirmit.CatiSupervisor.Api.xUnitTests/
COPY code/test/Confirmit.CatiSupervisor.Api.xIntegrationTests/Confirmit.CatiSupervisor.Api.xIntegrationTests.csproj ./code/test/Confirmit.CatiSupervisor.Api.xIntegrationTests/
RUN dotnet restore ./code/
COPY ./code ./code
RUN dotnet test --no-restore --logger "console;verbosity=normal" --verbosity normal code/test/Confirmit.CatiSupervisor.Api.xUnitTests
RUN dotnet publish --no-restore --configuration Release --output /artifacts/PublishOutput code/src/Confirmit.CatiSupervisor.Api/Confirmit.CatiSupervisor.Api.csproj

FROM confirmithorizonsdev.azurecr.io/confirmit/whitesource-environment:1 AS whitesource-scanning
ARG OSS_Params
ENV OSS_Params=${OSS_Params}
COPY --from=builder /src/app/Confirmit.CatiSupervisor.Api/code /usr/src/data

FROM confirmithorizonsdev.azurecr.io/confirmit/mend-environment:latest AS mend-scan
ARG MEND_DEP_ARGS
ENV MEND_DEP_ARGS=${MEND_DEP_ARGS}
COPY --from=builder /src/app/Confirmit.CatiSupervisor.Api/code /usr/src/data

FROM builder AS app-builder
RUN rm /artifacts/PublishOutput/web.config

FROM builder AS integrationtest-runner
ARG Confirmit__ServiceVersion
ENV Confirmit__ContainerEnvironment=true \
    Confirmit__ServiceVersion=${Confirmit__ServiceVersion}
ENTRYPOINT ["dotnet", "test", "--no-restore", "--no-build", "--logger", "console;verbosity=normal", "--verbosity", "normal", "code/test/Confirmit.CatiSupervisor.Api.xIntegrationTests"]
RUN dotnet build --no-restore code/test/Confirmit.CatiSupervisor.Api.xIntegrationTests

FROM sdk AS app-dev
EXPOSE 5000
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    Confirmit__ContainerEnvironment=true \
    Confirmit__Logging__EnableLogToStdStreams=true \
    ASPNETCORE_HTTP_PORTS="" \
    ASPNETCORE_URLS=http://+:5000 \
    DOTNET_WATCH_RESTART_ON_RUDE_EDIT=true
RUN curl -sSL https://aka.ms/getvsdbgsh | /bin/sh /dev/stdin -v latest -l /vsdbg
ENTRYPOINT ["dotnet", "watch", "run", "--project", "code/src/Confirmit.CatiSupervisor.Api/Confirmit.CatiSupervisor.Api.csproj"]
COPY code/src/Confirmit.CatiSupervisor.Api/Confirmit.CatiSupervisor.Api.csproj ./code/src/Confirmit.CatiSupervisor.Api/
RUN dotnet restore code/src/Confirmit.CatiSupervisor.Api/Confirmit.CatiSupervisor.Api.csproj
COPY . .

FROM confirmithorizonsdev.azurecr.io/rfcurated/dotnet/aspnet:10.0-jammy-rfcurated AS app-production
COPY --from=pyroscope/pyroscope-dotnet:0.14.5-glibc /Pyroscope.Profiler.Native.so /app/Pyroscope.Profiler.Native.so
COPY --from=pyroscope/pyroscope-dotnet:0.14.5-glibc /Pyroscope.Linux.ApiWrapper.x64.so /app/Pyroscope.Linux.ApiWrapper.x64.so
ARG Confirmit__ServiceVersion \
    Confirmit__InstallationDate
ENV CORECLR_PROFILER={BD1A650D-AC5D-4896-B64F-D6FA25D6B26A} \
    CORECLR_PROFILER_PATH=/app/Pyroscope.Profiler.Native.so \
    LD_PRELOAD=/app/Pyroscope.Linux.ApiWrapper.x64.so \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    Confirmit__ContainerEnvironment=true \
    Confirmit__Logging__EnableLogToStdStreams=true \
    Confirmit__ServiceVersion=${Confirmit__ServiceVersion} \
    Confirmit__InstallationDate=${Confirmit__InstallationDate} \
    DOTNET_hostBuilder:reloadConfigOnChange=false \
    ASPNETCORE_HTTP_PORTS="" \
    ASPNETCORE_URLS=http://+:5000
WORKDIR /app
EXPOSE 5000
USER $APP_UID
ENTRYPOINT ["dotnet", "Confirmit.CatiSupervisor.Api.dll"]
COPY --from=app-builder /artifacts/PublishOutput/ .

FROM sdk AS nuget-builder
COPY OctopusDeploy/OctopusDeploy.csproj ./OctopusDeploy/
RUN dotnet restore ./OctopusDeploy/ --packages /packages

FROM confirmithorizonsdev.azurecr.io/octopusdeploy/octo:7.4.3518-alpine AS nuget-production
WORKDIR /src
RUN mkdir DeployScripts
COPY --from=nuget-builder \
     /packages/confirmit.deployment.deploy2iiswithoctopus/*/Content/DeployScripts/ConfigurationFileUtils.ps1 \
     /packages/confirmit.deployment.deploy2iiswithoctopus/*/Content/DeployScripts/ConfirmitUtils.ps1 \
     /packages/confirmit.deployment.deploy2iiswithoctopus/*/Content/DeployScripts/BaseMethods.ps1 \
     /packages/confirmit.deployment.deploy2iiswithoctopus/*/Content/DeployScripts/IISConfigurationMethods.ps1 \
     /packages/confirmit.deployment.deploy2iiswithoctopus/*/Content/DeployScripts/IISConfiguration.ps1 \
      DeployScripts/
ARG Confirmit__AppVersion
COPY --from=builder /artifacts/PublishOutput/ .
COPY OctopusDeploy/DeployScripts/Local.Config.ps1 \
     OctopusDeploy/DeployScripts/CatiSupervisorDeploy.ps1 \
     ./DeployScripts/
COPY OctopusDeploy/Deploy.ps1 \
     OctopusDeploy/PostDeploy.ps1 \
     ./
RUN octo pack \
    --id=Confirmit.CatiSupervisor.Api \
    --format=NuPkg \
    --version=${Confirmit__AppVersion} \
    --outFolder=/artifacts \
    --author=Confirmit \
    --title="Confirmit.CatiSupervisor.Api" \
    --description="Confirmit.CatiSupervisor.Api"