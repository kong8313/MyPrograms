#!/bin/bash

if [ "$1" != "-y" ]; then
echo ""
echo "WARNING: This script uses the manual template update method."
echo "It will overwrite files with --force and may discard your customizations."
echo ""
echo "The recommended approach is to use the Windsurf AI skill instead:"
echo "  1. Open the application repository in Windsurf"
echo "  2. In the Cascade chat panel, ask to 'update from template'"
echo "  3. Cascade will invoke the 'update-template' skill which"
echo "     analyzes template changes and applies them surgically,"
echo "     preserving your customizations."
echo ""
read -p "Do you want to continue with the manual method anyway? (y/N) " answer
if [ "$answer" != "y" ] && [ "$answer" != "Y" ]; then
    echo "Aborted. Use the Windsurf 'update from template' skill instead."
    exit 0
fi
fi

main() {
    dotnet new install Confirmit.Template.MicroService
    pushd $(dirname $0)
    dotnet new micro -n Confirmit.CatiInterviewer.Api -o . -S api/catiinterviewer --force --allow-scripts yes
    popd
}

main "$@"
