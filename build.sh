#!/bin/bash

# Hitta projektfilen (.csproj)
echo "Söker efter projektfil..."
project_file=$(find . -name "*.csproj" | head -n 1)

if [ -z "$project_file" ]; then
    echo "Kunde inte hitta någon projektfil (.csproj). Kontrollera att projektet är korrekt extraherat."
    exit 1
fi

echo "Projektfil hittad: $project_file"

# Bygg projektet
echo "Bygger projektet..."
dotnet build "$project_file"

if [ $? -ne 0 ]; then
    echo "Bygget misslyckades."
    exit 1
fi

# Kör tester (om testprojekt finns)
echo "Söker efter testprojekt..."
test_project=$(find . -name "*Tests.csproj" | head -n 1)

if [ -n "$test_project" ]; then
    echo "Testprojekt hittat: $test_project"
    echo "Kör tester..."
    dotnet test "$test_project"

    if [ $? -ne 0 ]; then
        echo "Tester misslyckades."
        exit 1
    fi
else
    echo "Inga testprojekt hittades. Hoppar över tester."
fi

# Kör huvudprogrammet
echo "Startar huvudprogrammet..."
dotnet run --project "$project_file"

if [ $? -ne 0 ]; then
    echo "Programkörning misslyckades."
    exit 1
fi

echo "Bygg och körning slutförd."
