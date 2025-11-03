# Interfaz de Control - Entrenamiento Cognitivo

Interfaz para el control y monitoreo de sesiones de entrenamiento cognitivo.

---

## Requisitos

- **Python**: 3.8.10  ([Descargar Python 3.8.10](https://www.python.org/downloads/release/python-3810/))
- **Dispositivo**: HTC XR Elite

---

## Instalación

1. Clonar o descargar este repositorio:

```shell
git clone <URL_DEL_REPOSITORIO>
cd py-scrcpy-client
```

2. Instalar los requirements
```shell
pip install -r requirements.txt
```

---

## Fichero de configuración

**Asegúrate de editar este archivo antes de iniciar la aplicación.**

../TemplateTerapiaEscaleras.ini

Hay que incluir: 
- hmd_ip: Dirección IP de las gafas XR (puedes obtenerla con: *adb shell ip route*)
- EnableVideo: Si se quiere guardar un vídeo de la grabación de la sesión (True: Sí, False: No)
- VideoDir: Path donde se quiera guardar el la grabación de la sesión
- LogsDir: Path donde se quieran guardar los datos de las sesioens

---

## Control interfaz

1. Incluir ID del paciente y Nº de sesión y pulsar botón *EMPEZAR APLICACIÓN*
2. Una vez inicializada la aplicación se puede controlar
    - Lanzamiento audio
    - Lanzamiento escena amigable del eye tracking *Lanza escena eye tracking*
    - Lanzamiento de escenas virtuales: Tarea + nivel
    - En el caso de la tarea 1 del supermercado, se pueden añadir barras separadoras en las estanterías
    - Reiniciar nivel
    - En caso de que se haya caido algún producto, recolocar productos
    - En caso de que haya cometido un error y no lo haya detectado la aplicación: *Lanzar error*
3. Cuando la sesión esté finalizada, pulsar botón *PARAR APLICACIÓN*

---

## Conexión del HMD al ordenador

1. Con el script: 

```shell
Connect_HMD_adb.sh
```

2. Con línea de comandos
```shell
adb tcpip 5555
adb connect ipHMD:5555 #ipHMD es del estilo: xxx.xx.xx.xx
```

3. La vista del HMD se verá directamente en el área de la derecha de la interfaz

## Inicio de la app

Dos posibles formas

1. Con el script

```shell
Open_app.sh
```

2. Con línea de comandos

```shell
cd scrcpy_ui #Si no entras dentro de este directorio no va a funcionar la interfaz
python main.py
```


