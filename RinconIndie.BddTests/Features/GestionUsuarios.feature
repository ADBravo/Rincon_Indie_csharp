# language: es
Característica: Registro y perfil de usuario
  Como visitante quiero registrarme e iniciar sesión
  para poder consultar mi perfil con los datos que suministré

  Escenario: Registro, inicio de sesión y consulta del perfil
    Dado soy un visitante nuevo
    Cuando me registro con datos válidos
    Y inicio sesión
    Y consulto mi perfil
    Entonces debo obtener los mismos datos con los que me registré
