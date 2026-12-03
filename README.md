# FitZona - Inscripción

**Estudiante:** Adonis Junior Alburquerque Araujo  
**Matrícula:** 2025-3296  

## Descripción del programa
Aplicación de escritorio en C# con Windows Forms para registrar inscripciones mensuales del gimnasio FitZona. Organiza los controles mediante `Panel` y `GroupBox`, valida los campos obligatorios y calcula el monto mensual a pagar según el plan elegido, los servicios adicionales y la forma de pago.

## Datos de entrada, proceso y salida

### Entradas
- **Datos del cliente:** nombre completo, teléfono y edad (`NumericUpDown` entre `14` y `80`).
- **Plan:** básico (`RD$ 1,200`), estándar (`RD$ 1,800`) o premium (`RD$ 2,500`).
- **Servicios adicionales:** entrenador personal (`RD$ 1,000`), casillero (`RD$ 300`) y clases de spinning (`RD$ 500`).
- **Forma de pago:** efectivo (`5%` de descuento), tarjeta (`3%` de recargo) o transferencia (sin cambio).

### Proceso
- Mantiene `grpServicios` deshabilitado hasta que se selecciona un plan y `pnlResumen` oculto hasta completar un cálculo válido.
- Al pulsar **Calcular**, valida que el nombre y el teléfono no estén vacíos y que haya un plan y una forma de pago seleccionados, mostrando advertencias con `MessageBox` cuando falta algún dato.
- Suma el valor del plan y los servicios marcados para obtener el subtotal, calcula descuento o recargo según la forma de pago y obtiene el total (`subtotal - descuento + recargo`).
- Permite restablecer el formulario al estado inicial con **Limpiar** y solicita confirmación antes de cerrar con **Salir**.

### Salida
- Muestra en `pnlResumen` el subtotal, el descuento, el recargo y el total a pagar con formato de moneda (`RD$`) y dos decimales.

## Capturas de pantalla

### Estado inicial
<img width="815" height="622" alt="b5e812ba-a8b0-4440-aa7c-c20a882ad0f8" src="https://github.com/user-attachments/assets/675747fd-3313-4caf-a2ff-0f07db2ddfb3" />

### Mensaje de validación
<img width="816" height="615" alt="image" src="https://github.com/user-attachments/assets/8e968e66-5b10-4234-be8b-e5b59dc225f1" />

### Cálculo realizado
<img width="800" height="609" alt="image" src="https://github.com/user-attachments/assets/7518598b-d323-4d58-96f3-99fa8de6db7e" />

### Confirmación de salida
<img width="801" height="614" alt="image" src="https://github.com/user-attachments/assets/3989e9a8-7c0e-4032-b8f6-b7279fd16350" />

