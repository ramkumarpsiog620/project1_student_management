$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
npm install
if ($LASTEXITCODE -ne 0) { throw 'npm install failed' }
New-Item -ItemType Directory -Force wwwroot/vendor | Out-Null
Copy-Item node_modules/angular/angular.min.js wwwroot/vendor/ -Force
Copy-Item node_modules/angular-route/angular-route.min.js wwwroot/vendor/ -Force
Write-Host 'AngularJS frontend dependencies ready.'
