EF scaffold

Command link: https://docs.microsoft.com/en-us/ef/core/cli/dotnet
1: Package manager console: cd dal
2: 



dotnet ef dbcontext scaffold "Data Source=192.168.64.1,1434;Initial Catalog=CPA;User Id=hanochg;Password=tT64006400!!QW;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Dal/Entities --context CpaContext --context-dir Dal/Context --no-onconfiguring -f
