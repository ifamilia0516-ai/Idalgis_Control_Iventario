# Control de Inventario - Almacén La Económica

* **Nombre:** Idalgis Familia
* **Matrícula:** 2024-1270

## Descripción
Aplicación de escritorio hecha en C# (Windows Forms) en un solo formulario (`frmInventario`) para controlar entradas, salidas, valor del inventario y alertas de reposición de un producto usando `ErrorProvider` y `MessageBox`.

## Datos de Entrada
* **Código (`txtCodigo`):** 3 dígitos.
* **Producto (`txtProducto`):** Nombre del producto.
* **Costo (`txtCosto`):** Decimal mayor que 0.
* **Existencia (`txtExistencia`):** Entero de 0 en adelante.
* **Mínimo (`txtMinimo`):** Entero mayor que 0.
* **Movimiento (`txtMovimiento`):** Entero mayor que 0 (Entrada o Salida).

## Proceso
* Valida todos los campos con `ErrorProvider` antes de registrar o aplicar movimientos.
* Bloquea los datos del producto al registrarlo y calcula `Valor del Inventario = existencia * costo`.
* En las salidas, verifica que no superen la existencia actual y pide confirmación al usuario.
* Alerta cuando la existencia queda menor o igual al mínimo para reponer el producto.

## Salida
* Muestra la existencia actual y el valor del inventario actualizado en RD$.
* Muestra mensajes de alerta (`Error`, `Warning`, `Question`, `Information`) según cada acción.

## Capturas

### Registro inicial (102 - Aceite)
![Registro inicial](capturas/Captura1.jpg)

### Confirmación de salida de 7 unidades
![Confirmación de salida](capturas/Captura2.jpg)

### Salida aplicada (Existencia: 3, Valor: RD$ 1,800.00)
![Salida aplicada](capturas/Captura3.jpg)

### Alerta de reposición (Existencia <= Mínimo)
![Alerta de reposición](capturas/Captura4.jpg)

### Entrada de 5 unidades aplicada
![Entrada aplicada](capturas/Captura5.jpg)

### Movimiento de salida de 25 unidades ingresado
![Movimiento de 25](capturas/Captura6.jpg)

### Error por salida mayor a la existencia con ErrorProvider
![Error en salida](capturas/Captura7.jpg)


