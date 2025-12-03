# Laboratory Work 11: Drawing Graphics and Handling Images in Windows Forms

## Описание

Данная лабораторная работа демонстрирует использование GDI+ (Graphics Device Interface) для рисования графики и обработки изображений в Windows Forms.

## Требования

- .NET 8.0 SDK или выше
- Windows Forms (поддерживается только на Windows)

### Установка .NET SDK (если не установлен)

```bash
# Ubuntu/Debian
sudo apt install dotnet-sdk-8.0

# Или через snap
sudo snap install dotnet-sdk

# Windows - скачать с https://dotnet.microsoft.com/download
```

## Структура проекта

```
DrawingLab.sln
├── Task1_BasicShapes/          # Задание 1: Базовое рисование фигур
├── Task2_InteractiveDrawing/   # Задание 2: Интерактивное рисование
├── Task3_PatternGenerator/     # Задание 3: Генератор геометрических паттернов
└── Task4_ImageProcessing/      # Задание 4: Обработка изображений
```

## Запуск проектов

```bash
# Сборка всего решения
dotnet build DrawingLab.sln

# Запуск отдельных заданий
dotnet run --project Task1_BasicShapes
dotnet run --project Task2_InteractiveDrawing
dotnet run --project Task3_PatternGenerator
dotnet run --project Task4_ImageProcessing
```

---

## Задание 1: Basic Shape Drawing Application

### Описание
Простая программа рисования, демонстрирующая базовые возможности рисования фигур с использованием класса Graphics.

### Реализованные функции:
- ✅ Canvas размером 600x400 пикселей
- ✅ Красная линия от (50,50) до (200,150)
- ✅ Синий прямоугольник в (250,50) размером 100x80
- ✅ Зелёный эллипс в (400,50) размером 120x70
- ✅ Жёлтый закрашенный прямоугольник в (50,200) размером 90x60
- ✅ Фиолетовый закрашенный эллипс в (200,200) размером 100x90
- ✅ Кнопка "Clear Canvas" для очистки
- ✅ Отображение названий фигур с помощью DrawString
- ✅ Использование Pen и Brush объектов

### Ключевые методы GDI+:
```csharp
Graphics.DrawLine(Pen, x1, y1, x2, y2)    // Рисование линии
Graphics.DrawRectangle(Pen, x, y, w, h)   // Контур прямоугольника
Graphics.DrawEllipse(Pen, x, y, w, h)     // Контур эллипса
Graphics.FillRectangle(Brush, x, y, w, h) // Закрашенный прямоугольник
Graphics.FillEllipse(Brush, x, y, w, h)   // Закрашенный эллипс
Graphics.DrawString(text, Font, Brush, x, y) // Текст
```

---

## Задание 2: Interactive Color Selection and Drawing Tool

### Описание
Интерактивное приложение для рисования с выбором цвета и различными инструментами.

### Реализованные функции:
- ✅ Canvas размером 500x500 пикселей
- ✅ ColorDialog для выбора цвета
- ✅ Панель предпросмотра выбранного цвета
- ✅ ComboBox с инструментами: Freehand, Line, Rectangle, Ellipse
- ✅ TrackBar (1-10) для размера кисти
- ✅ Обработка событий мыши (MouseDown, MouseMove, MouseUp)
- ✅ Сохранение рисунка через SaveFileDialog (PNG)
- ✅ Загрузка изображения через OpenFileDialog
- ✅ Rubber banding эффект при рисовании фигур

### Особенности реализации:
- Freehand рисование - непрерывные линии при движении мыши
- Рисование фигур с предварительным просмотром (rubber banding)
- Сглаживание линий (AntiAlias)
- Поддержка нескольких форматов при сохранении

---

## Задание 3: Geometric Pattern Generator

### Описание
Программа генерации различных геометрических паттернов с настраиваемыми параметрами.

### Реализованные паттерны:
- ✅ **Concentric Circles** - концентрические круги с чередующимися цветами
- ✅ **Checkerboard** - шахматная доска NxN
- ✅ **Diagonal Lines** - диагональные линии под углом 45°
- ✅ **Spiral Pattern** - спираль Архимеда из линейных сегментов

### Настройки:
- ✅ ComboBox для выбора типа паттерна
- ✅ NumericUpDown для плотности/сложности (3-50)
- ✅ ColorDialog для первичного и вторичного цветов
- ✅ Опция "Random Colors" для случайных цветов
- ✅ Отображение времени генерации в миллисекундах

### Математические формулы:
```csharp
// Спираль Архимеда: r = a + b * θ
double theta = (2 * Math.PI * i) / pointsPerRotation;
double r = a + b * theta;
int x = centerX + (int)(r * Math.Cos(theta));
int y = centerY + (int)(r * Math.Sin(theta));
```

---

## Задание 4: Image Processing and Effects Application

### Описание
Приложение для обработки изображений с различными эффектами и отображением оригинала и результата рядом.

### Реализованные эффекты:

#### 1. Grayscale (Оттенки серого)
Формула яркости: `Gray = 0.299*R + 0.587*G + 0.114*B`

#### 2. Color Inversion (Негатив)
Инверсия: `Inverted = 255 - Original`

#### 3. Brightness Adjustment (Яркость)
- Кнопки +50% и -50%
- TrackBar для плавной регулировки (-128 до +128)
- Реальное время обновления

#### 4. Edge Detection (Обнаружение границ)
Оператор Собеля с матрицами 3x3:
```
Gx:            Gy:
[-1  0  1]     [-1 -2 -1]
[-2  0  2]     [ 0  0  0]
[-1  0  1]     [ 1  2  1]

Magnitude = √(Gx² + Gy²)
```

### Дополнительные функции:
- ✅ Загрузка изображений (PNG, JPG, BMP, GIF)
- ✅ Отображение оригинала и обработанного изображения рядом
- ✅ Сохранение обработанного изображения
- ✅ Кнопка "Reset to Original"
- ✅ Информация об изображении (размеры, размер файла, формат)
- ✅ Опция "Fit to Screen" для масштабирования

### Оптимизация:
Используется `LockBits` для быстрого доступа к пикселям вместо GetPixel/SetPixel.

---

## Ключевые компоненты GDI+

### Graphics Class
Главная поверхность для рисования. Создаётся из:
- `Control.CreateGraphics()`
- `Graphics.FromImage(Bitmap)`
- В событии Paint

### Pen
Для рисования линий и контуров:
```csharp
Pen pen = new Pen(Color.Red, 3f);
pen.StartCap = LineCap.Round;
pen.EndCap = LineCap.Round;
```

### Brush
Для заливки областей:
```csharp
SolidBrush brush = new SolidBrush(Color.Blue);
```

### Bitmap
Для работы с изображениями:
```csharp
Bitmap bmp = new Bitmap(width, height);
BitmapData data = bmp.LockBits(...);
```

### Система координат
- Начало (0,0) в левом верхнем углу
- X увеличивается вправо
- Y увеличивается вниз
- Единицы измерения: пиксели

---

## Автор
Лабораторная работа 11
Дисциплина: Программирование на C#



