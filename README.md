# 🧝 Clicker de Duendes

Proyecto 1DAW programación con **Unity** y **C#**. Consigue oro a base de clics, contrata duendes que trabajan por ti, amplía tu almacén y gasta lo que ganes en los minijuegos del casino.

### [▶️ Jugar en el navegador](https://antonixix2.github.io/clicker-duendes/)

No hace falta instalar nada: funciona en Chrome, Edge o Firefox desde el ordenador. Puede tardar unos segundos en cargar la primera vez.

![Menú principal](docs/menu.jpg)
![Pantalla del clicker](docs/clicker.jpg)

## 🎮 Cómo se juega

- **Haz clic** para generar monedas de oro.
- **Contrata duendes** que producen monedas por segundo (MPS) de forma automática. Cada uno que compras sube el precio del siguiente:

  | Duende | Precio base | Multiplicador |
  |---|---|---|
  | Duende | 25 | ×1.2 |
  | Duende Minero | 50 | ×1.3 |
  | Duende Albino | 120 | ×1.4 |
  | Taladradora Duende | 200 | ×1.5 |

- **Cambia oro por gemas** en el mercado. El tiempo avanza por días de la semana y cada semana la cotización cambia de forma aleatoria, entre 20 y 50 monedas por gema.
- **Construye edificios con gemas** para guardar más oro. Si el almacén está lleno, no puedes acumular más:

  | Edificio | Precio base (gemas) | Espacio extra |
  |---|---|---|
  | Almacén | 20 | +50 |
  | Banco | 50 | +100 |

- **La partida se guarda sola** (con `PlayerPrefs`) al cambiar de escena y al cerrar o pausar el juego.

## 🎰 Minijuegos

| Escena | Descripción |
|---|---|
| **Menú** | Pantalla principal para moverse entre escenas |
| **Clicker** | El juego principal de duendes y edificios |
| **Carrera** | Carrera de criaturas mitológicas: **Dragón vs Fénix** (entrada: 100 monedas) |
| **BlackJack** | Blackjack con baraja y fichas (entrada: 1000 monedas) |
| **Tragaperras** | Máquina tragaperras (no funciona, no me dio tiempo) |

## 🛠️ Aspectos técnicos

- **ScriptableObjects** (`DuendeSO`, `EdificioSO`) para definir duendes y edificios sin tocar código.
- **Singleton** `Controller` con `DontDestroyOnLoad`, que mantiene el estado entre escenas.
- Controladores separados por responsabilidad: `DuendeController`, `EdificioController`, `TimeController`, `TradeController`.
- **Herencia** en la carrera: `AnimalMitologico`, de la que heredan `Dragon` y `Fenix`.
- Coroutines para el paso del tiempo y los mensajes que se desvanecen.

## ▶️ Cómo abrirlo

1. Instala **Unity 6** (`6000.6.10f1` o compatible) desde Unity Hub.
2. Clona el repositorio:
   ```bash
   git clone https://github.com/Antonixix2/clicker-duendes.git
   ```
3. En Unity Hub: **Add → Add project from disk** y elige la carpeta clonada.
4. Abre la escena `Assets/Scenes/Menu.unity` y pulsa ▶️ Play.

## 📁 Estructura

```
Assets/
├── Scenes/       Escenas (Menu, Clicker, Carrera, BlackJack, Tragaperras)
├── Scripts/      Código C# (Carrera/ y Menu/ en subcarpetas)
├── SO/           ScriptableObjects de duendes y edificios
├── Prefab/       Prefabs (Duende, Edificio, Dragon, Fenix, Casilla)
├── Sprites/      Cartas, fichas y fuentes
├── Imagenes/     Fondos e imágenes de la UI
└── animaciones/  Animaciones
```

