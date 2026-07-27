# 🚗 The Car Simulator - VR

Este proyecto es un simulador de conducción interactivo. Incluye soporte para mecánicas de físicas realistas de vehículos y un sistema completo de secuencia de encendido.

## 🛠️ Requisitos
- **Game Engine:** Unity 2022.3.51f1 (o 2022.3.34f1 en adelante)
- **VR SDK:** OpenXR con soporte para Meta Quest (opcional para probar en teclado)

## 🎮 Controles Nuevos (Teclado)

Se ha implementado una secuencia realista de encendido (HU-01) y sistema de marchas automáticas:

| Tecla | Acción |
|:---:|---|
| **B** | Enciende/Apaga la Batería. |
| **I** | Botón START (Ignición). |
| **1** | Marcha P (Park). |
| **2** | Marcha R (Reversa). |
| **3** | Marcha N (Neutral). |
| **4** | Marcha D (Drive). |
| **W, A, S, D / Flechas** | Mover y girar el coche. |

### 🚀 Secuencia correcta para arrancar:

1. **Entra al juego.** Intenta acelerar con `W`. No pasará nada porque el coche está apagado.
2. **Presiona `B`** para encender la batería (verás que en la pantalla dice `ESTADO: BatteryOn`).
3. **Presiona `I`** para arrancar el motor.
   * Si estás en la marcha **'P'**, empezará el autodiagnóstico visual y en 2 segundos arrancará (`EngineOn`).
   * Si presionaste otra tecla antes (ej. `4` para 'D') y no estás en 'P', te saldrá una alerta en la pantalla pidiendo que pongas la 'P'.
4. Una vez encendido (`EngineOn`), **presiona `4`** para poner la marcha en **'D'** (Drive).
5. **Usa `W`** para avanzar. **Usa `2`** para poner reversa (**'R'**) y usa `W` (o `S`) para moverte hacia atrás.
