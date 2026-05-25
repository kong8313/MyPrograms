
#!/bin/bash

main() {
    dotnet new install Confirmit.Template.NuGet
    pushd $(dirname $0)
    dotnet new nuget -n Confirmit.NetCore.Cati.TestFramework -o . --force --allow-scripts yes
    popd
}

main "$@"
