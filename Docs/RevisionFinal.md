# Revisión final de SoundScene

El 27 de diciembre de 2026 probamos la integración de `db69ae7` en Windows de 64 bits. Las seis validaciones de Unity pasaron. La prueba conjunta registró 74 comprobaciones correctas durante la primera ejecución y 19 al reiniciar. Usamos puntos de control para cubrir todos los sonidos en una sesión. El recorrido automatizado no evalúa la dificultad del nivel.

## Pruebas del enunciado

| Requisito | Resultado observado |
|---|---|
| Acciones del jugador | Un evento con la hoja PlayerAction. Se activaron Jump, AirJump, Land, Slash, Roll y Hurt. |
| Pasos | Diez apoyos en cuatro materiales. FloorChange selecciona uno de los cuatro Multi Instruments con tres variantes. Cada uno tiene automatización de tono por Speed y un modulador aleatorio. El banco Desktop acepta Speed 0 o 1. |
| Enemigo | Un evento con la hoja EnemyAction. Strike y Hurt coincidieron en el fotograma de impacto. Cinco golpes al esqueleto dieron cuatro Hit y un Fall. La prueba específica de 2.2 cubre también la esquiva. |
| Recogidas | 39 manzanas, 39 eventos PickupCoin, contador final 39. PickupAudio pertenece al objeto. Cada cofre emitió una apertura. |
| Zonas y 3D | Inicio, bosque, cementerio, mercado, plantación y pozo tienen un Scatter por zona. Los 32 emisores se reparten entre hoguera, antorchas, viento, pozo, plantas y grillos. La medición aislada de 2.4 confirmó que la hoguera se atenúa hasta el silencio al alejarse. |
| Música y cueva | Un evento con seis pistas de 40 s y curvas de volumen. Se observaron valores intermedios de MusicZone en los cinco cambios consecutivos y se mantuvo la instancia. Cave atenúa el ambiente 5 dB y añade reverberación. |
| Pausa | Esc, navegación con flechas y ratón, cuatro controles en los buses General, Música, Ambiente y FX. Pause atenúa la música 9 dB y respeta Cave. Al reiniciar se recuperaron 85, 55, 72 y 40 % mediante PlayerPrefs. Restablecer devolvió los cuatro niveles al 100 %. |

## Repetir la verificación

1. Seguir [la configuración de audio](Audio.md) para localizar el proyecto de FMOD. En una copia del proyecto editable, ejecutar `fmodstudiocl -diagnostic PruebaSonido.fspro` y `fmodstudiocl -build -export-guids PruebaSonido.fspro` desde la carpeta que lo contiene.
2. Desde la raíz de Unity, ejecutar `python Tools/verify_fmod.py "../../Universidad/Fundamentos_Sonidos/PruebaSonido"` con Python 3.12 o indicar la carpeta de la copia que se acaba de compilar. El script usa la biblioteca estándar y lee los metadatos de Studio 2.03, los GUID exportados y el catálogo del juego.
3. En Unity, refrescar los bancos de FMOD y abrir SoundScene. Ejecutar **Tools > Audio > Validate All Audio** en la versión 1.1.0. En la versión 1.0.0, la opción equivalente era **Validate Pause Audio**. Se espera un StudioListener, audio nativo sin componentes en la escena, 17 referencias únicas, 25 superficies, cuatro esqueletos, 39 manzanas, dos cofres, seis zonas, 32 emisores y cuatro controles.
4. Compilar SoundScene para Windows x64. Comparar los archivos de StreamingAssets con Build/Desktop por SHA-256. En el arranque normal comprobamos la ausencia de errores en el registro del juego y que la biblioteca del juego no contiene Probe30.
5. Para escuchar la secuencia probada, abrir la grabación de **Evidencias 3.zip**. Los saltos y la rodada empiezan a los 2,7 s. Los pasos se oyen desde el segundo 6, el combate entre 13 y 17 y las recogidas rápidas entre 21 y 29. Las zonas cambian desde el segundo 30 y el menú se abre hacia el 56. El silencio al bajar General a cero es intencionado.

## Mezcla y límites

La señal estéreo de 48 kHz duró 67,19 s. FFmpeg midió −22,7 LUFS integrados y −7,1 dBTP de pico real, sin muestras saturadas. Conservamos la mezcla porque los impactos se distinguen sobre la música y el pozo mantiene su contraste con el mercado. Las variantes aleatorias y el momento de entrada en cada zona cambian el resultado exacto.

La primera prueba leía MusicZone a los 190 ms, cuando el cambio ya había terminado. Al leer cada fotograma se observaron las cinco transiciones. Se corrigió el muestreo de la prueba. El juego y los bancos permanecieron intactos.

El ensayo usó una copia con entradas simuladas, posiciones controladas, claves de preferencias independientes y grabación a WAV. La compilación normal se hizo desde una extracción limpia de Git con los bancos reconstruidos. El proyecto editable de FMOD se conserva fuera de Git. La etiqueta de Unity por sí sola no incluye esos recursos ni los archivos de entrega.

## Revisión de la versión 1.1.0

El 29 de diciembre de 2026 repetimos el recorrido programado en Windows y el reinicio con claves de prueba independientes. Pasaron 74 comprobaciones durante la partida y 19 al reiniciar. Se activaron los 15 eventos y ambos snapshots. Se mantuvo una única instancia de música durante los cambios de zona y se recuperaron los cuatro volúmenes.

En cuatro ejecuciones adicionales pasaron 14 comprobaciones del jugador, 14 de combate, 21 de recogidas y cofres y 44 del escenario. Incluimos la esquiva, los contactos simultáneos, la salida de la cueva y la liberación de instancias. En el editor se ejecutó primero Validate Pause Audio de forma aislada y después Validate All Audio. La segunda opción completó los seis grupos de pruebas.

La grabación de 67,73 s dio −22,8 LUFS y un pico real de −7,1 dBTP, sin saturación. La compilación normal de Windows x64 se hizo desde una extracción limpia. Las pruebas programadas y la captura de audio solo se habilitaron en copias de trabajo. El ejecutable normal se comprobó también con la ventana activada mediante eventos simulados de Windows. Esta revisión no equivale a una partida manual ni a una prueba en otro equipo.
