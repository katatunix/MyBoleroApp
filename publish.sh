#!/bin/sh -x

./clean.sh
dotnet publish src/MyBoleroApp.fsproj -o dist
