#!/bin/bash

dotnet cake --target=CreateRepoAndBuild --dockerLogin=false "$@"
