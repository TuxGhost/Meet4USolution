echo off
if "%1" == "" (
    echo no migration name
    exit /b 1
)
dotnet ef migrations add DIT_%1 ^
  --project ../dit.db.sq.migration/dit.db.sq.migration.csproj ^
  --startup-project ../DIT.MVC/DIT.MVC.csproj ^
  --context DitDbContext ^
  --framework net10.0 ^
  --output-dir ./Migrations/DIT ^
  --verbose 
