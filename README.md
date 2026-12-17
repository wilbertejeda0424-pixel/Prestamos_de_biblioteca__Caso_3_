Caso 3: una aplicacion en C# con Windows Forms llamada frmPrestamos para registrar prestamos de biblioteca y cobrar mora por retraso.
Como datos de entrada pide el nombre del estudiante solo con letras y espacios, un codigo de 4 digitos, el titulo del libro, la fecha del prestamo,
los dias como numero entero entre 1 y 15 y la fecha de devolucion. En el proceso valida cada campo con ErrorProvider y alertas MessageBox,
calcula la fecha limite sumando los dias, bloquea los datos del prestamo y, al devolver, pide confirmacion, cobra 25 pesos por cada dia de retraso, 
acumula la mora y desbloquea los campos. Como salida muestra la fecha limite, los dias de retraso, la mora, el total acumulado y las alertas correspondientes,
y abajo dejo las capturas de prueba.
