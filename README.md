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
![Registro inicial](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura1.png?raw=true)

### Confirmación de salida de 7 unidades
![Confirmación de salida](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura2.png?raw=true)

### Salida aplicada (Existencia: 3, Valor: RD$ 1,800.00)
![Salida aplicada](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura3.png?raw=true)

### Alerta de reposición (Existencia <= Mínimo)
![Alerta de reposición](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura4.png?raw=true)

### Entrada de 5 unidades aplicada
![Entrada aplicada](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura5.png?raw=true)

### Movimiento de salida de 25 unidades ingresado
![Movimiento de 25](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura6.png?raw=true)

### Error por salida mayor a la existencia con ErrorProvider
![Error en salida](https://github.com/ifamilia0516-ai/Idalgis_Control_Iventario/blob/main/Captura7.png?raw=true)
