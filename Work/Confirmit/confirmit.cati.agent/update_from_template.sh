#!/bin/bash

main() {
    dotnet new install Confirmit.Template.Agent
    pushd $(dirname $0)
    dotnet new agent -n Confirmit.Cati.Agent -o . --force --allow-scripts yes --UpdV1 true
    popd
}

main "$@"
