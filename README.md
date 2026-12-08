# TiendaApp - Actividad 5: Del Requerimiento a la Base de Datos

Incluye lo de la Actividad 4 (middleware de monitoreo, sitemap y ruta SEO) más el modelo de datos Code First.

## Pasos
1. En `appsettings.json` cambia `TU_PASSWORD` por tu contraseña de PostgreSQL.
2. Instala la herramienta (una vez): `dotnet tool install --global dotnet-ef`
3. Crea la migración: `dotnet ef migrations add InitialCreate`
4. Aplica: `dotnet ef database update`   <-- captura de terminal
5. `dotnet run` y prueba /Productos

## Evidencias para el PDF
1. Docs/Matriz_de_Modelado.md (pásala a tabla en el PDF)
2. Captura de Models/*.cs (Categoria, Producto, Cliente, Venta, DetalleVenta)
3. Captura de Data/ApplicationDbContext.cs y de `dotnet ef database update` exitoso
4. pgAdmin: clic derecho en la BD > ERD for Database (diagrama de tablas)
5. URL de GitHub

## Git
```
git add .
git commit -m "feat: modelo de datos y migracion inicial de TiendaApp"
git push
```
