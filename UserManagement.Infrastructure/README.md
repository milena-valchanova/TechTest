Running migrations locally:
- configure user secrets in UserManagement.Web projects
- add there connection string to SQL db, i.e.:
``` json
{
  "ConnectionStrings": {
    "UsersManagementDb": "Data Source=DESKTOP-1234567\\SQLEXPRESS;Initial Catalog=user_management_db;Integrated Security=True;Trust Server Certificate=True"
  }
}
```
- apply migrations by running from solution level
```
dotnet ef database update --project UserManagement.Infrastructure --startup-project UserManagement.Web
```
