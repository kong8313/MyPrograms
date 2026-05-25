:: See https://docs.microsoft.com/en-us/ef/core/cli/dotnet for details

dotnet tool install --global dotnet-ef
 
dotnet ef dbcontext scaffold "Server=(local);Database=ConfirmitCATIV15;user id=sa;password=firm;TrustServerCertificate=True" ^
 Microsoft.EntityFrameworkCore.SqlServer ^
 --output-dir Domain\Models\Database\Generated ^
 --no-pluralize ^
 --no-onconfiguring	^
 --context CatiDatabaseContext ^
 --force ^
 --no-build

dotnet ef dbcontext scaffold "Server=(local);Database=ConfirmitCATIV15;user id=sa;password=firm;TrustServerCertificate=True" ^
 Microsoft.EntityFrameworkCore.SqlServer ^
 --output-dir Domain\Models\Database\Generated ^
 --no-pluralize ^
 --no-onconfiguring	^
 --context CatiDefaultDatabaseContext ^
 --force ^
 --no-build^
 -t BvBackendInstance -t BvSupervisorSettings -t BvSystemSettings