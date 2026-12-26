# Audio de SoundScene

## Punto de partida del apartado 2.0

En la revisión de 374a8e5, Unity 6000.3.28f1 tenía FMOD for Unity 2.03.15 y el audio nativo desactivado. El prefab Player Controller mantenía un AudioSource sin clip en Visual. La cámara tenía un StudioListener sin objeto de atenuación. La única escena jugable era SoundScene, pero la compilación apuntaba a SampleScene.

## Preparar el proyecto en otro equipo

1. Abrir PruebaSonido.fspro con FMOD Studio 2.03.16 y compilar para Desktop. El proyecto editable se conserva fuera del repositorio de Unity.
2. En la configuración de FMOD de Unity, comprobar que el proyecto de origen apunta a ese archivo. La ruta relativa guardada parte de la raíz de Unity y usa ../../Universidad/Fundamentos_Sonidos/PruebaSonido/PruebaSonido.fspro. Si cambia la estructura de carpetas, seleccionar de nuevo el archivo.
3. Actualizar los bancos desde el menú FMOD. Comprobar Master, Master.strings, Gameplay, Environment y Music en Build/Desktop. Master.strings es el índice de rutas.
4. Mantener la importación mediante StreamingAssets y la carga automática All. RuntimeManager es responsable de cargar y descargar los bancos. No añadir un segundo cargador manual.
5. Comprobar que el navegador de eventos muestra 15 eventos y dos snapshots. La caché del editor no sustituye a los bancos del ejecutable.
