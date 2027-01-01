# La Leyenda del Muymuyense
<img width="764" height="380" alt="image" src="https://github.com/user-attachments/assets/32d96032-f6ac-4961-ad3e-13b1be13f3f7" />

## Descripción
Este juego está situado en la edad media, siendo el personaje principal un joven que tiene que combatir enemigos planteando en convertirse en un RPG de acción en 2D con mecánicas de survival, el cual la barrera de su mundo empezó a romperse y comenzó a fusionarse con realidades extrañas, desatando criaturas como slimes, duendes, etc sobre su mundo que antes parecían ordinarios.

En su estado actual el proyecto se encuentra en una etapa temprana e incompleta, centrada y enfocada en validar sistemas base como explicación, el combate, pruebas del mapa y mecánicas ambientales. A futuro la visión contempla expandir este universo con un modo historia estructurado, mayor progresión en la narrativa y un cierre audiovisual completo memorable.
Integrantes
Raúl Castillo (AboutSquid)
Mauricio Lacayo (MovingMouse09)
William Hawkins (hawkins.william145)
Jocksand Valladares (jocksand)

## Controles
**Movimiento:** `WASD` o flechas direccionales 
* **Correr** Shift
* **Agacharse** C
* **Abrir o cerrar el mapa grande** M
* **Esc** Cerrar el mapa
* **Abrir Inventario:**  E
* **Moverse a traves del Inventario:**  I y P
* **Abrir Acceso Rapido:** Tab

## Mauricio (MovingMouse09)
### Caracteristicas
* Mundo infinito dividido en chunks que se cargan y descargan según la posición del jugador para evitar los bajos fps

* **Biomas:** pradera, bosque, montaña, playa y nieve.

* Agua, caminos, riscos y mesetas. Las mesetas no se generan en la nieve ni en el agua

* Árboles,rocas,troncos, arbustos y hongos.

* Bordes generados por código y transición entre biomas.

* Minimapa con exploración progresiva y guardado de zonas visitadas.

* Lluvia, ciclo de día y noche, y sombras de nubes.

### Scripts principales

* **WorGen.cs**
Calcula cómo es cada celda del mundo: bioma, agua, camino, altura y densidad de bosque.
Tambien busca el punto de aparición del jugador y ubica las aldeas aunque no e agregados los tiles. 

* **ChunkManager** 
Construye el mundo alrededor del Jugador. Carga los chunks cercanos poco a poco y descarga los lejanos. Pinta suelo, agua, caminos, riscos y decoración en sus Tilemaps, y coloca árboles, rocas, casas y mesetas. Reutiliza los objetos descargados para no crearlos de nuevo. No permite riscos ni mesetas en la nieve ni a su alrededor 

* **World Bootstrap**
Herramienta de preparación. Desde su menú contextual, Crear mundo infinito, genera el Grid, los Tilemaps y el objeto World. Se usa una sola vez: repetirlo duplica el mundo

* **Bordes Automáticos**
Dibuja en tiempo de ejecución los bordes de césped sobre agua y caminos, y funde los biomas vecinos con píxeles dispersos. Crea sus propios tiles y su Tilemap, por lo que no hay que asignar nada. El campo radio define hasta dónde se pintan alrededor del jugador.

* **colisiones** 
Añade colisiones a los objetos según su nombre.Los árboles solo chocan con el tronco pero se puede pasar por detrás de la copa.Rocas chocan con la base y las mesetas en su silueta. Los arbustos, hongos y flores y cualquier decoración del piso se atraviesan.

* **Movimiento**
Controla al personaje: caminar, correr, agacharse. Mueve el RIgidbody 2D

* **LluviaProcedural**

Genera las gotas y las salpicaduras con sistemas de partículas, oscurece el cielo y reproduce el sonido si se le asigna un clip. La intensidad 

## Jocksand (jocksand)
Jocksand trabajó inicialmente en un script de movimiento, el cual fue descartado como a las 3 horas por un script de Mauricio Lacayo, que fue el que se mantuvo hasta el día de hoy. Me encargué de programar la base del jugador, unicamente algo que contuviera la vida, su nivel, algunas habilidades. También me encargué de hacer el arma. Algunas de las cosas que hizo:
* Characters.cs
* Ataque.cs (despues fue eliminado porque no me gustó la manera en que se manejaba el daño(
* mainCharacter.cs
* Enemies.cs (se intentó hacer una ia de enemigo, pero no podía y lo dejé así, al final todo eso lo hizo mi compañero Raul)
* WeaponController.cs: Hice todo lo relacionado a armas (weaponData, sprites de armas como una espada, dos hachas, un arco). Hice un script de proyectil para que la flecha tuviese caida y mientras mas tiempo mantenias presionada la pantalla mas potente salia el disparo
* Pociones: Hice un PocionController, PocionData. La poción podia beberse y tenia un efecto en el jugador (curacion, velocidad, fuerza, veneno). También dibuje cada asset de pocion y la botella vacía. Después por hacer el inventario se tuvo que excluir para poder adaptar bien al inventario y no se terminó de implementar las pociones. Pero tengo devlogs y los archivos siguen en el repo.
* Inventario: Hice un sistema de inventarios, inicialmente basado en una idea vaga como de un inventario tipo Minecraft. Después, mi compañero Raul hizo un asset del inventario de una tipo bolsa y se me ocurrio la idea que se vaya cambiando con I y con P. Asi se alterna, el hizo toda la animacion, yo solo cree una logica. Tuve que hacer otro scriptable objetct que se llama ItemData para que guarde cualquier tipo de scriptable object que pensaba ser stackeable en el Inventario. Por Ahora, solo hay 2 buenos, el WeaponData y la PocionData.
* Acceso rapido: Creé un menu de acceso rapido (el sprite lo dibujó Raul. Yo hice la logica. Este sirve para que vos podas equipar armadura (que no está implementada ni existen scripts de estos todavia). Pero si podes equipar y valida que solo podas meter un item que si sea permitido. Lo abris con tab
* Cofres: También existe un script para cofres, funciona pero no está implementado en la prealpha. Podes dejar items almacenados ahi y todo

## Raul (AboutSquid)

Programó y dibujo ciertas cosas que se utilizaron a lo largo del videojuego, su parte principalmente se basaba en la creación de las IA dentro del juego, ya sean enemigos, NPC y animales. Ademas se contribuyo en menor manera al desarrollo del menu, cosa que se explicará mas adelante y con mayor detalle.

Los principales scripts en los que se contribuyó y desarrolló fueron:

- Todos los scripts que están en la carpeta Enemy, que corresponden a datos generales para hacer cualquier tipo de enemigo, desde el patrullaje hasta el seguimiento puntual del jugador, además un modo de alertar a los enemigos cercanos, además el sistema de ataque es en base a una probabilidad de tipos de ataque, sumando el ataque especial que puede ser perpetrado por los enemigos. (Edite algo del scriptableObject de EnemieData). Los scripts correspondientes a las alertas, como el disparador y alertar se puede ver de mejor manera en la escena “DialogSystem”, donde al acercarse al arquero este se alerta, además empuja al jugador en contra de su dirección para evitar el contacto físico en el obvio caso de combate. Los slime son el único tipo de enemigo que tiene una habilidad especial de momento, la cual consiste en tirar baba que quita vida al jugador de forma pasiva. Para cualquier enemigo que dispare algo se tiene su script, así se facilita la creación de enemigos.

- Todos los scripts de la carpeta Animales, en esa carpeta se muestra el comportamiento
-Todo lo de animaciones
- Todo de las cosas que no puede automatizar
-Todo lo de los humanos NPC








## William Hawkins (hawkins.william145)
En esta entrega me encargue del diseño, programación e implementación inicial de la arquitectura ambiental y fenómenos naturales de este juego, estos fueron trabajados en la carpeta Entorno(excluyendo Tiempito, TemperaturaJugador y ZonaTemperatura que fueron desarrollados por otro integrante). El enfoque principal de esta entrega es priorizar la estabilidad de la compilacion y el testeo en escena tanto en escenas privadas como las escenas globales(como escena mauricio) y testeo en Prueba procedural.

Dado a la fase del desarrollo del proyecto los desastres aún no cuentan con animaciones dedicadas, sprites finales ni pistas de audio, pero para demostrar su funcionamiento interno en demos y revisiones, se implemento visuales básicos mediante el script MarcadorVisualEntorno.

Arquitectura:

DirectorClima y PerfilClima: Se encargan de orquestar los efectos del clima, como transiciones, direccion o intensidad base del viento, temporizadores y pausa global, evitando que cada sistema invente su propio estado de clima.

CicloAtmosfera: Es un motor de probabilidades por “tiradas”, etilo ruleta, penaliza por repeticion, crea incompatibilidades, etc, con fases como entrada, pico, salida y finalizado.

Medioambiente: Controla el viento por rafagas, tambien deja campos para que varie segun la altura o refugio y vibracion en camara en caso que sea muy fuerte el viento.

SistemaHuracan: Este simula un huracan por pases, como el acercamiento, pareddelojo, ojohuracan, alejamiento. Tambien incluye rafagas violentas, la base para en un futuro derribar estructuras, anillos visuales y limites opcionales para que estrictamente este evento ocurra dentro del mapa y minimizar errores.

SistemaFuego, SistemaSismos, SistemaTormentaElectrica y SistemaInundaciones: Son amenazas ambientales modulados agrupados todos en gestorEntorno.

ZonaAltura, ZonaRefugio y SuperficieTerreno: Estos son modificadores del espacio o entorno(aun no aplicados ya que el estado actual del mapa no permiten ser aplicados de forma correcta), estos se encargan de variar los vientos en base a la altura, crear zonas seguras como en casas o cuevas y que la interactuabilidad con el terreno varie segun el tipo de este terreno.

MarcadorVisualEntorno: Util y necesario para mostrar los visuales temporales de los otros eventos.


## Uso de IA
* **Jocksand:** Usé ia para poder entender como hacer bien el inventario. También mi script de proyectil recibí bastante asistencia de ia porque no sabia como aplicarle su caída y eso. También ocupé para consultar varias cosas de unity porque es la primera vez que uso Unity en mi vida 

## Link de google
https://docs.google.com/document/d/1NfudkQdS_ThY1uK-ai4i8M7Jz5NPBv9VlhGTmg4kWTk/edit?tab=t.0

