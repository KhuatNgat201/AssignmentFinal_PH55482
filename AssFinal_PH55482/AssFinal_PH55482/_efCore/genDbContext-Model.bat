cmd
cd ..
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.13
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.13
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.13
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.13
dotnet add package Microsoft.AspNetCore.Http.Json --version 8.0.13
dotnet tool install --global dotnet-ef
SET CONNECTION="Data Source=KHUATNGAT201;Initial Catalog=Final_PH55482;Persist Security Info=True;User ID=sa;Password=123456;Trust Server Certificate=True"
SET PROVIDER="Microsoft.EntityFrameworkCore.SqlServer"
dotnet ef dbcontext scaffold %CONNECTION% %PROVIDER% ^
	-o "Models" -d ^
	-f ^
	--context-dir "Models" -c "AppDbContext" ^
	--verbose

::
:: appsettings.json
::"ConnectionStrings": {
::    "DbCnnStr": "Data Source=localhost,1333;Initial Catalog=DemoDuAn1CSharp;Persist Security Info=True;User ID=sa;Password=****;Trust Server Certificate=True"
::  },
:: Add DbContext from appsettings.json ConnectionString > DbCnnStr
:: Program.cs
::builder.Services.AddDbContext<AppDbContext>(options =>
::{
::    options.UseSqlServer(builder.Configuration.GetConnectionString("DbCnnStr"));
::});
::
:: Models > AppDbContext.cs
::protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
::    {
::        if (!optionsBuilder.IsConfigured)
::        {
::            optionsBuilder.UseSqlServer(this.Database.GetDbConnection().ConnectionString);
::        }
::    }
cd .\_efCore
