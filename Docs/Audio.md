# Audio de SoundScene

## Comprobar el audio

Abre SoundScene y selecciona **Tools > Audio > Validate All Audio** para ejecutar las seis pruebas. Cada opción individual revisa solo su apartado. Si falla una referencia de personaje, comprueba primero la escena y el catálogo con **Validate SoundScene**.

Desde una copia cerrada del proyecto puedes ejecutar la misma revisión con Unity CLI.

```text
unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.AudioChecks.ValidateAll
```

## Punto de partida del apartado 2.0

En la revisión de 374a8e5, Unity 6000.3.28f1 tenía FMOD for Unity 2.03.15 y el audio nativo desactivado. El prefab Player Controller mantenía un AudioSource sin clip en Visual. La cámara tenía un StudioListener sin objeto de atenuación. La única escena jugable era SoundScene, pero la compilación apuntaba a SampleScene.

## Preparar el proyecto en otro equipo

1. Abrir PruebaSonido.fspro con FMOD Studio 2.03.16 y compilar para Desktop. El proyecto editable se conserva fuera del repositorio de Unity.
2. En la configuración de FMOD de Unity, comprobar que el proyecto de origen apunta a ese archivo. La ruta relativa guardada parte de la raíz de Unity y usa ../../Universidad/Fundamentos_Sonidos/PruebaSonido/PruebaSonido.fspro. Si cambia la estructura de carpetas, seleccionar de nuevo el archivo.
3. Actualizar los bancos desde el menú FMOD. Comprobar Master, Master.strings, Gameplay, Environment y Music en Build/Desktop. Master.strings es el índice de rutas.
4. Mantener la importación mediante StreamingAssets y la carga automática All. RuntimeManager es responsable de cargar y descargar los bancos. No añadir un segundo cargador manual.
5. Comprobar que el navegador de eventos muestra 15 eventos y dos snapshots. La caché del editor no sustituye a los bancos del ejecutable.

## Usar la integración

La cámara conserva el único StudioListener. Su Attenuation Object apunta al jugador para que la distancia a cada emisor se mida desde el personaje, incluso cuando la cámara se aleje.

El catálogo de Assets/_Scripts/Audio/Resources/AudioCatalog.asset mantiene las referencias de FMOD por GUID. En el espacio de nombres PruebaSonido.Audio, GameAudio.Events da acceso al catálogo. Para un efecto breve se usa GameAudio.PlayOneShot. GameAudio.PlayFootstep envía el material y la velocidad antes de iniciar la pisada. Para música, bucles y snapshots se conserva la instancia que devuelve GameAudio.Start y se llama a GameAudio.Stop(ref instancia) al terminar. La posición y el parámetro opcional se aplican antes del inicio. Si se mueve el emisor, el código que conserve la instancia deberá actualizar su posición.

## Repetir la verificación de 2.0.6

1. Abrir Assets/Scenes/SoundScene.unity y ejecutar **Tools > Audio > Validate SoundScene**. Revisar la consola. La comprobación de este hito encontró un StudioListener, cero componentes de audio nativo, cinco archivos de banco y 17 referencias distintas con la ruta correcta.
2. Para repetir la misma comprobación en modo por lotes, ejecutar desde la raíz de una copia cerrada del proyecto con Unity CLI instalado.

   ~~~powershell
   unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.AudioSetupCheck.Validate
   ~~~

3. La prueba de ejecución es independiente del menú. El 26 de diciembre de 2026 compilamos una copia instrumentada para Windows de 64 bits. Comprobamos la escena inicial, la carga de los bancos, los buses General, Music, Ambience y FX, los 15 eventos y los dos snapshots. Las líneas de tiempo de DynamicMusic, Wind y Chest avanzaron. También iniciamos Pause y liberamos las instancias. Los cinco archivos de StreamingAssets coincidieron byte a byte con los originales de Desktop según SHA-256.

La sonda de prueba se ejecutó solo en la copia. El juego no reproduce esa secuencia al arrancar. La sincronización con las acciones, las zonas y la mezcla en partida se verificará en sus respectivos apartados.

## 2.1. Sonidos del jugador

PlayerAudio está en Sprite, junto al Animator del prefab Player Controller. Se suscribe a las acciones aceptadas por el controlador. El evento de FMOD es event:/Player/Actions. El parámetro PlayerAction usa los valores Jump (0), AirJump (1), Land (2), Slash (3), Roll (4) y Hurt (5). Los dos ataques visuales comparten Slash. Los saltos se distinguen en la rama que consume cada impulso, aunque sus fuerzas coincidan. El aterrizaje exige una salida del suelo y un impacto superior a 2 unidades por segundo.

PlayerController.NotifyDamageTaken() representa un impacto ya confirmado. Se comprobó mediante una llamada directa. La conexión con el enemigo corresponde a 2.2. La apertura de cofres y la recogida de objetos tienen eventos independientes.

### Pasos

Run.anim llama a OnFootstep en los fotogramas 1 y 6. Se exige movimiento horizontal efectivo en el sentido de avance, apoyo físico por debajo del personaje, ausencia de rodada y un peso de al menos 0,5 en la animación. Las paredes y los disparadores no aportan apoyo. El contacto más vertical decide el material. Un objeto sin FootstepSurface queda en silencio.

El componente FootstepSurface del Tilemap usa tierra por defecto. Las regiones se editan en celdas locales en el Inspector. Si varias se solapan, gana la primera. El dibujo del terreno se repite por todo el nivel, por lo que asignamos hierba al bosque, la zona arbolada oriental y la plantación, y piedra al cementerio y la base del pozo. Los tablones, el ascensor y los objetos de madera tienen su propio componente. Para ampliar el nivel, asignar FootstepSurface al objeto con el Collider2D y elegir su material.

Cada apoyo inicia una sola instancia de event:/Steps. FloorChange selecciona Dirt (0), Grass (1), Stone (2) o Wood (3). El banco Desktop expone Speed como parámetro discreto de 0 a 1. Enviamos 1 a partir del 65 % de la velocidad máxima y 0 por debajo. FMOD aplica la curva de tono y la aleatoriedad de cada Multi Instrument. Las variantes y los cambios de tono se editan en FMOD Studio.

### Comprobación

Con SoundScene abierta, ejecutar **Tools > Audio > Validate Player Audio**. Revisa el receptor, los dos apoyos, el orden de las etiquetas y la presencia de los cuatro materiales. En una copia cerrada se puede ejecutar con Unity CLI.

~~~powershell
unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.PlayerAudioCheck.Validate
~~~

El 26 de diciembre de 2026 probamos una copia en Windows con entradas programadas y salida de FMOD a WAV. Se registraron las seis acciones, nueve apoyos en cuatro materiales y silencio en reposo, en el aire y durante la rodada para el evento Steps. El intento de tercer salto y las pulsaciones durante la recuperación de ataque y rodada no duplicaron sonidos. La prueba, sus capturas y el registro se conservan en Evidencias 2.1.zip fuera del repositorio. La copia de prueba no forma parte del juego.

## 2.2. Sonidos del enemigo

Los cuatro esqueletos tienen un BasicEnemy y un EnemyAudio en el mismo objeto que su Animator. El controlador comunica cada acción aceptada. EnemyAudio usa event:/Enemy/Actions y fija EnemyAction antes de iniciar la instancia en la posición del esqueleto. El evento 3D del banco Gameplay ya contenía Strike (0), Hit (1) y Fall (2). Las muestras y sus variaciones se gestionan en FMOD Studio.

### Ataque y daño al jugador

La detección con la máscara Player mantiene el radio de 2 unidades de la escena. El fotograma 0 de Attack fija la orientación del ataque. El fotograma 5 activa Strike una vez por ciclo. Con 60 muestras por segundo y velocidad 0,2 del estado, el instante previsto es 5 / (60 × 0,2), unos 0,42 s desde el inicio. La velocidad de la animación puede cambiar sin añadir temporizadores al código.

En ese instante se vuelve a consultar el alcance y se comprueba que el jugador siga delante y a la altura del enemigo. Si se cumplen las condiciones, PlayerController.NotifyDamageTaken activa Hurt en el evento del jugador. La esquiva depende de la posición, sin añadir invulnerabilidad ni un sistema de vida al jugador. El sonido de ataque se conserva aunque el arma falle.

### Golpes y muerte

El rayo del jugador llama a BasicEnemy.TakeDamage en el enemigo alcanzado. El impacto interrumpe el ataque que se estaba preparando. Con vida restante se oye Hit. Al agotar la vida solo se oye Fall por parte del enemigo. Se desactiva de inmediato su colisión y se retira el objeto al terminar Death. La instancia de sonido puede terminar después de que desaparezca el personaje.

### Repetir las comprobaciones

Abrir SoundScene y seleccionar **Tools > Audio > Validate Enemy Audio**. Revisa las etiquetas de EnemyAction, las conexiones de los enemigos, los marcadores de las animaciones y la transición de muerte. Desde la raíz de una copia cerrada también se puede ejecutar con Unity CLI.

~~~powershell
unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.EnemyAudioCheck.Validate
~~~

Para comprobar el resultado en juego, quedarse cerca del primer enemigo dos ciclos, salir del alcance con una rodada durante la preparación del ataque, acercarse desde el lado contrario y atacar cinco veces con X. Escuchar un Hurt por contacto, ninguno al esquivar, cuatro Hit y una sola caída. La prueba automática usó los cuatro enemigos del nivel y desplazó al jugador entre encuentros en una copia para Windows. El registro, las capturas y el WAV se conservan en Evidencias 2.2.zip. La compilación normal no contiene la secuencia de prueba.

## 2.3. Recolección y apertura de cofres

SoundScene usa 39 instancias del prefab Apple 01. PickableItem descarta contactos ajenos al jugador y confirma la recogida una sola vez, incluso si dos colisiones llegan en el mismo paso de física. El contador conserva la cantidad de cada objeto. PickupAudio escucha Collected en la manzana e inicia event:/Interactables/PickupCoin antes de retirar el objeto. Este evento 2D de 243 ms se reproduce de forma independiente y FMOD libera la instancia al terminar. PlayerController no selecciona ni reproduce sonidos de recogida.

Los dos cofres usan Chest Wooden. Se conserva la acción Submit (E o Intro) y el alcance de 1,8 unidades. El clip Open se reproduce una vez al abrir. En el fotograma 6, a los 0,10 s, la tapa cambia de imagen y el Animator llama a ChestAudio.OnLidOpening. El evento 3D event:/Interactables/Chest parte de la posición del cofre. El estado Opened no vuelve a llamar al método. Abrir el cofre no suma manzanas.

### Comprobación

En SoundScene, ejecutar **Tools > Audio > Validate Collectibles Audio** para validar el contador, los triggers, los componentes de audio, las capas, los eventos y la marca del clip. Se puede ejecutar desde la raíz de una copia cerrada con Unity CLI.

~~~powershell
unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.CollectiblesAudioCheck.Validate
~~~

En partida, recoger las dos manzanas sobre el campamento y verificar un incremento y un sonido por objeto. Pulsar E fuera de alcance y luego varias veces junto a cada cofre. Solo debe oírse la primera apertura de cada uno. En la copia de prueba para Windows se simularon también un contacto sin jugador y dos contactos simultáneos sobre la primera manzana. El WAV, las capturas y el registro de la comprobación están en Evidencias 2.3.zip. La versión normal conserva los controles originales y no incluye la prueba automática.

## 2.4. Sonidos del escenario

El objeto **Environment Audio** de SoundScene contiene los dos componentes de escenario. Ambos tienen como referencia al jugador. La cámara mantiene el StudioListener y el jugador sigue siendo su referencia de atenuación. Al seleccionar el objeto con Gizmos visibles se muestran límites, nombres de zona y anclajes.

### Ambiente y música

EnvironmentAudio consulta la posición mundial XY del jugador. La primera región que lo contiene determina la zona. La zona de partida cubre el espacio restante, incluida la pasarela. El orden permite distinguir los tres pisos del mapa. El volumen de la cueva se evalúa por separado. El rectángulo de la cámara de roca abarca X de −33,8 a −22,55 e Y de −8,8 a −0,5. El bosque superior y el acceso exterior quedan fuera.

| Valor de Zone y MusicZone | Zona | Detalle del Scatter Instrument | Mezcla musical |
|---|---|---|---|
| 0 | Inicio | Pinzones | Arpa y flauta, sin tambor |
| 1 | Bosque | Hojas | Flauta y pizzicato |
| 2 | Cementerio | Cuervos | Cuerdas, sin flauta ni tambor |
| 3 | Mercado | Carro | Tambor, arpa y pizzicato |
| 4 | Plantación | Grillos | Arpa y celesta con percusión |
| 5 | Pozo | Gotas | Celesta y cuerdas, sin flauta ni tambor |

El componente inicia una instancia persistente de event:/Environment/ZoneAmbience y una de event:/Music/DynamicMusic. Al cambiar de zona, actualiza la etiqueta Zone y el objetivo continuo MusicZone. La primera posición se aplica al arrancar. En las siguientes se respeta Seek. En FMOD Studio las seis curvas de volumen comparten un bucle de 40 segundos. Los seis Scatter y la selección de muestras también se editan en Studio.

Al entrar en la cámara se inicia snapshot:/Cave. Reduce Ambience en 5 dB y ajusta los envíos a Reverb a −14 dB para Ambience y −9 dB para FX. Al salir se detiene con fundido. Al desactivar los componentes se liberan los bucles y el snapshot.

### Emisores 3D

EnvironmentEmitters vincula cada fuente a un Transform y a un desplazamiento en unidades del mundo. En el Inspector se puede añadir un anclaje sin cambiar el código del jugador. FMOD calcula la atenuación y la panorámica.

| Evento | Anclajes | Alcance máximo | Activación |
|---|---:|---:|---|
| Campfire | 1 | 10 | Hoguera del inicio |
| Torch | 5 | 7 | Tres antorchas de la cueva y dos de la pasarela |
| Well | 1 | 12 | Boca del pozo |
| Wind | 3 | 18 | Copas de los árboles |
| Plants | 18 | 6 | Al acercarse a menos de 1,15 unidades. Se rearma al alejarse más de 1,65 |
| Crickets | 4 | 9 | Llamadas espaciadas entre 3 y 7 segundos tras la primera, dentro del alcance |

Los primeros cuatro eventos se mantienen en bucle. Las antorchas y el viento parten de posiciones distintas de su línea de tiempo para evitar que coincidan las repeticiones.

### Repetir las comprobaciones

Abrir SoundScene y ejecutar **Tools > Audio > Validate Environment Audio**. Comprueba las referencias, 12 posiciones, las seis etiquetas, la música, el snapshot y los 32 anclajes. Desde la raíz de una copia cerrada se puede ejecutar con Unity CLI.

~~~powershell
unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.EnvironmentAudioCheck.Validate
~~~

Comparar el bosque sobre las lápidas con la cámara inferior y volver a salir. Comprobar la continuidad de la música, la reverberación, los cambios de timbre entre mercado y pozo y el roce de las plantas al entrar y salir. El recorrido de prueba en Windows fijó la posición del jugador en ocho puntos sucesivos, midió los parámetros en cada transición y aisló la hoguera para comparar el mismo fragmento a tres distancias. El registro, las capturas y el WAV se conservan en Evidencias 2.4.zip. La versión normal conserva los controles y la cámara del juego.

## 2.5. Menú de pausa y ajustes de sonido

Pulsar Esc para abrir el menú desde SoundScene. Usar el ratón o las flechas verticales para escoger un canal. Las flechas horizontales ajustan el valor de uno en uno. Con un botón seleccionado, las flechas horizontales alternan entre los dos botones e Intro confirma. Esc y **Continuar** devuelven el control al personaje. **Restablecer** devuelve los cuatro canales al 100 % y deja abierto el menú.

### Mezcla y preferencias

El prefab Assets/Prefabs/PauseAudio/PauseAudioMenu.prefab tiene su propio Canvas escalable de uGUI y comparte el EventSystem de la escena. Su referencia HUD apunta al Canvas de juego. PauseAudioMenu carga los niveles en Awake aunque el panel esté oculto. Cada fila conecta un Slider entero de 0 a 100 y su porcentaje con AudioLevels. El valor dividido entre 100 es la ganancia lineal del bus. El control General se combina con los tres subgrupos.

| Control | Bus de FMOD | Clave de PlayerPrefs |
|---|---|---|
| General | bus:/ | PruebaSonido.Volume.General |
| Música | bus:/Music | PruebaSonido.Volume.Music |
| Ambiente | bus:/Ambience | PruebaSonido.Volume.Ambience |
| FX | bus:/FX | PruebaSonido.Volume.FX |

El cambio de valor se escucha de inmediato. Cada modificación actualiza la clave y se escribe en disco al reanudar, perder el foco con el menú abierto o desactivar el componente durante la pausa. El valor predeterminado es 100. Las preferencias conservan el porcentaje del usuario independientemente de los snapshots.

### Pausa de la partida

El menú guarda Time.timeScale, la visibilidad del HUD y la selección. Al abrir fija la escala de tiempo en cero y dispara event:/UI/Open y snapshot:/Pause. PlayerController deja de leer acciones y CameraFollow2D omite el seguimiento con tiempo nulo. La interfaz sigue funcionando y FMOD mantiene la música en marcha con una reducción de 9 dB. Al reanudar en LateUpdate se restaura la escala anterior, se libera Pause con fundido y se reproduce event:/UI/Close. Esto evita que el clic o Intro se use también para atacar o abrir un cofre en ese fotograma. EnvironmentAudio mantiene el control de Cave.

### Repetir las comprobaciones

Abrir SoundScene y seleccionar **Tools > Audio > Validate Pause Audio**. La validación revisa los cuatro controles, sus rutas, porcentajes y navegación, los botones, el sistema de entrada, la interfaz de juego y los eventos de FMOD. En una copia cerrada se puede ejecutar desde la raíz con Unity CLI.

~~~powershell
unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.PauseAudioCheck.Validate
~~~

1. Pulsar Esc en el campamento y comprobar que el personaje se detiene mientras la música continúa atenuada.
2. Probar General al 0 % y volver a subirlo. Fijar General, Música, Ambiente y FX en 85, 55, 72 y 40 %. Reanudar con Esc.
3. Repetir dentro de la cámara del cementerio. Al continuar debe recuperar el nivel de música sin perder la reverberación de Cave.
4. Reiniciar el juego y comprobar que los cuatro controles mantienen sus valores. Pulsar Restablecer y Continuar.

Las pruebas de Windows se hicieron en una copia con teclado y ratón virtuales, salida de FMOD a WAV y claves de prueba independientes. El ejecutable normal usa las claves de la tabla. Evidencias 2.5.zip contiene capturas, audio y registros de ambas ejecuciones.

## Revisión final

[Resultados por requisito, verificación de los bancos y prueba conjunta en Windows](RevisionFinal.md)

## Cambios de la versión 1.1.0

- El personaje elige la superficie a partir de la normal de contacto. La elección de la muestra y la variación del tono se mantienen en FMOD.
- El sonido del ataque se dispara al mover el arma. CanHit verifica la dirección y el solapamiento vertical antes de avisar al jugador.
- Las distancias de activación y rearme de las plantas se distinguen de la distancia de escucha de los grillos. La zona musical y la entrada a la cueva se actualizan por separado.
- AudioLevels se ocupa de los límites, la ganancia y el guardado. La interfaz mantiene el cierre al final del fotograma.
- Las pruebas de editor comparten la apertura de la escena y las comprobaciones básicas. Se pueden ejecutar por separado o desde el menú general.

El desarrollo de la integración, la revisión de código, las pruebas automatizadas y la documentación contaron con asistencia de Codex. La memoria detalla la procedencia de los recursos, la composición y el uso de Sound.
