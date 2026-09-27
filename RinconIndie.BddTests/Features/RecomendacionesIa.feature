# language: es
Característica: Recomendaciones mediante IA
  Como lector quiero solicitar recomendaciones de videojuegos indie
  para recibir una respuesta útil del asistente especializado

  Escenario: Lectura de una recomendación generada por IA
    Dado soy un lector autenticado
    Cuando solicito una recomendación de videojuegos indie
    Entonces la operación de IA tiene éxito
    Y la respuesta de IA no es null ni vacía
