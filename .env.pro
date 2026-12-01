# Entorno PRO (Produccion)
COMPOSE_PROJECT_NAME=dwes-pro
ENV_FILE=.env.pro
API_PORT=1995
DB_PORT=5991

# SQL Server
ACCEPT_EULA=Y
MSSQL_SA_PASSWORD=ProdSuperSecurePass2026!
MSSQL_PID=Express

# .NET Web API
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__TiendaRopaDb=Server=db,1433;Database=TiendaRopaDb;User Id=sa;Password=ProdSuperSecurePass2026!;TrustServerCertificate=True;
