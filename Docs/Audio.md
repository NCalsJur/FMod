# Audio de SoundScene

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

El catálogo de Assets/_Scripts/Audio/Resources/AudioCatalog.asset mantiene las referencias de FMOD por GUID. En el espacio de nombres PruebaSonido.Audio, GameAudio.Events da acceso al catálogo. Para un efecto breve se usa GameAudio.PlayOneShot. Para música, bucles y snapshots se conserva la instancia que devuelve GameAudio.Start y se llama a GameAudio.Stop(ref instancia) al terminar. La posición y el parámetro opcional se aplican antes del inicio. Si se mueve el emisor, el código que conserve la instancia deberá actualizar su posición.

## Repetir la verificación de 2.0.6

1. Abrir Assets/Scenes/SoundScene.unity y ejecutar **Tools > Audio > Validate SoundScene**. Revisar la consola. La comprobación de este hito encontró un StudioListener, cero componentes de audio nativo, cinco archivos de banco y 17 referencias distintas con la ruta correcta.
2. Para repetir la misma comprobación en modo por lotes, ejecutar desde la raíz de una copia cerrada del proyecto con Unity CLI instalado.

   ~~~powershell
   unity run . --timeout 720 -- -nographics -buildTarget Win64 -executeMethod PruebaSonido.Audio.Editor.AudioSetupCheck.Validate
   ~~~

3. La prueba de ejecución es independiente del menú. El 26 de diciembre de 2026 compilamos una copia instrumentada para Windows de 64 bits. Comprobamos la escena inicial, la carga de los bancos, los buses General, Music, Ambience y FX, los 15 eventos y los dos snapshots. Las líneas de tiempo de DynamicMusic, Wind y Chest avanzaron. También iniciamos Pause y liberamos las instancias. Los cinco archivos de StreamingAssets coincidieron byte a byte con los originales de Desktop según SHA-256.

La sonda de prueba se ejecutó solo en la copia. El juego no reproduce esa secuencia al arrancar. La sincronización con las acciones, las zonas y la mezcla en partida se verificará en sus respectivos apartados.
