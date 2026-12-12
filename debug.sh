#!/bin/sh -x
ASPNETCORE_URLS=http://127.0.0.1:5056 \
    dotnet watch --no-hot-reload --project src/MyBoleroApp.fsproj
