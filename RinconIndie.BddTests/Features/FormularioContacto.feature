# language: es
Característica: Formulario de contacto
  Como visitante quiero enviar el formulario de contacto
  para poder comunicarme con el blog

  Escenario: Envío del formulario de contacto
    Dado que el servicio de correo no ha enviado nada
    Cuando envío el formulario de contacto con datos válidos
    Entonces la operación de contacto es aceptada
    Y la aplicación realmente intentó enviar el correo
