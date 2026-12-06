#!/bin/sh -x
DOTNET_WATCH_RESTART_ON_RUDE_EDIT=1 dotnet watch --project src/MyBoleroApp.fsproj -- --urls http://localhost:5056 --Gateway:HttpsRedirection:Enabled=false
