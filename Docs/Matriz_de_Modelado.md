# Matriz de Modelado — TiendaApp "La Económica"

| Requerimiento funcional | Entidad identificada | Atributos clave |
|---|---|---|
| Organizar los productos por tipo (abarrotes, lácteos, bebidas) | Categoria | Id, Nombre (único, obligatorio, 50) |
| Registrar productos con precio y stock | Producto | Id, Nombre, Precio (decimal 18,2), Stock, Descripcion (opcional), CategoriaId (FK) |
| Registrar a los clientes del barrio | Cliente | Id, Nombre, Telefono (opcional) |
| Registrar cada venta realizada | Venta | Id, Fecha, Total (decimal 18,2), ClienteId (FK) |
| Detallar qué productos y cuántos se vendieron en cada venta | DetalleVenta | Id, Cantidad, PrecioUnitario (decimal 18,2), VentaId (FK), ProductoId (FK) |

## Relaciones (verbos → relaciones)
- Una **Categoria** *agrupa* muchos **Producto** (1:N)
- Un **Cliente** *realiza* muchas **Venta** (1:N)
- Una **Venta** *contiene* muchos **DetalleVenta** (1:N)
- Un **Producto** *aparece en* muchos **DetalleVenta** (1:N) → Venta ↔ Producto es N:M resuelta con DetalleVenta

## Decisiones de diseño
- `decimal(18,2)` para todo dinero (ODS 8), configurado globalmente en `OnModelCreating`.
- Nulabilidad: `Descripcion` y `Telefono` son `string?` (opcionales); el resto es obligatorio.
- `DeleteBehavior.Restrict` en Producto→Categoria y DetalleVenta→Producto para no perder historial; `Cascade` en Venta→DetalleVenta.
