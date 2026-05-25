FROM confirmithorizonsdev.azurecr.io/rfcurated/dotnet/sdk:10.0-jammy-rfcurated AS sdk
USER root
ARG NuGetPackageSourceKey \
    NuGetPackageSourceUrl \
    Version \
    FileVersion \
    AssemblyVersion
ENV Confirmit__ContainerEnvironment=true \
    TEAMCITY_PROJECT_NAME=Confirmit.NetCore.Cati.TestFramework
WORKDIR  /src/app
COPY ./testandpublish.sh .
RUN chmod +x ./testandpublish.sh
COPY code/Confirmit.NetCore.Cati.TestFramework.sln ./code/
COPY code/src/Confirmit.NetCore.Cati.TestFramework/Confirmit.NetCore.Cati.TestFramework.csproj ./code/src/Confirmit.NetCore.Cati.TestFramework/
COPY code/test/Confirmit.NetCore.Cati.TestFramework.xUnitTests/Confirmit.NetCore.Cati.TestFramework.xUnitTests.csproj ./code/test/Confirmit.NetCore.Cati.TestFramework.xUnitTests/
RUN --mount=type=secret,id=NuGetUsername --mount=type=secret,id=NuGetPassword \
    dotnet new nugetconfig && \
    dotnet nuget add source "$NuGetPackageSourceUrl" \
    --name "$NuGetPackageSourceKey" \
    --username "$(cat /run/secrets/NuGetUsername)" \
    --password "$(cat /run/secrets/NuGetPassword)" \
    --store-password-in-clear-text \
    --configfile ./nuget.config && \
    dotnet nuget trust source nuget.org --configfile ./nuget.config --source-url https://api.nuget.org/v3/index.json && \
    dotnet restore code --configfile ./nuget.config && \
    rm ./nuget.config
COPY ./code ./code
RUN dotnet build code --no-restore --configuration Release \
    -p:Version=${Version} \
    -p:FileVersion=${FileVersion} \
    -p:AssemblyVersion=${AssemblyVersion}
RUN dotnet pack code/src/Confirmit.NetCore.Cati.TestFramework/Confirmit.NetCore.Cati.TestFramework.csproj --no-restore --no-build --configuration Release --output /artifacts

FROM sdk AS integrationtest-runner
ENTRYPOINT ["./testandpublish.sh"]

FROM sdk AS mend-scan-base
ARG MEND_DOWNLOAD_URL=https://downloads.mend.io/cli/linux_amd64/mend
ARG MEND_DEP_ARGS=
RUN apt-get update && apt-get install -y --no-install-recommends \
    ca-certificates \
    curl \
    && rm -rf /var/lib/apt/lists/*
RUN test -n "$MEND_DOWNLOAD_URL" && \
    curl -fsSL "$MEND_DOWNLOAD_URL" -o /usr/local/bin/mend && \
    chmod +x /usr/local/bin/mend
ENTRYPOINT ["sh","-lc","mend dep --dir ${MEND_SCAN_DIR} ${MEND_DEP_ARGS}"]

FROM mend-scan-base AS mend-scan-prod
ENV MEND_SCAN_DIR=/src/app/code/src

FROM mend-scan-base AS mend-scan-full
ENV MEND_SCAN_DIR=/src/app/code
