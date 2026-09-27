# language: es
Característica: Publicación de comentarios
  Como usuario autenticado quiero publicar comentarios en la comunidad
  para que el resto de lectores pueda verlos en el feed público

  Escenario: Comentario visible en el feed público
    Dado que soy un usuario autenticado
    Cuando creo un comentario "Gran análisis de Hollow Knight, muy completo."
    Y consulto los comentarios públicos
    Entonces mi comentario aparece en el feed
    Y los datos del usuario asociado son los míos

  Escenario: Comentario con imagen accesible mediante URL pública
    Dado que soy un usuario autenticado
    Cuando creo un comentario con imagen "Miren esta captura del juego"
    Y consulto los comentarios públicos
    Entonces el comentario creado trae una imageUrl no vacía
    Y el comentario aparece en el feed con la misma imageUrl
    Y el valor tiene el formato de ruta pública de uploads
