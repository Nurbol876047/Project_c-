// ============================================================================
// Laboratory Work 11 - Drawing Graphics and Handling Images
// JavaScript Implementation (Web Version of Windows Forms GDI+)
// ============================================================================

// ============================================================================
// TAB NAVIGATION
// ============================================================================

document.querySelectorAll('.tab-btn').forEach(btn => {
    btn.addEventListener('click', () => {
        // Remove active class from all tabs and sections
        document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
        document.querySelectorAll('.task-section').forEach(s => s.classList.remove('active'));
        
        // Add active class to clicked tab and corresponding section
        btn.classList.add('active');
        document.getElementById(btn.dataset.tab).classList.add('active');
    });
});

// ============================================================================
// TASK 1: Basic Shape Drawing Application
// ============================================================================

const canvas1 = document.getElementById('canvas1');
const ctx1 = canvas1.getContext('2d');

// Initialize canvas with white background
function initCanvas1() {
    ctx1.fillStyle = 'white';
    ctx1.fillRect(0, 0, canvas1.width, canvas1.height);
}

// DrawLine(Pen, x1, y1, x2, y2) - Red line from (50,50) to (200,150)
function drawRedLine() {
    ctx1.beginPath();
    ctx1.strokeStyle = 'red';
    ctx1.lineWidth = 3;
    ctx1.moveTo(50, 50);
    ctx1.lineTo(200, 150);
    ctx1.stroke();
    
    // DrawString - Label
    ctx1.fillStyle = 'red';
    ctx1.font = '14px Segoe UI';
    ctx1.fillText('Red Line', 205, 145);
}

// DrawRectangle(Pen, x, y, width, height) - Blue rectangle at (250,50) 100x80
function drawBlueRectangle() {
    ctx1.beginPath();
    ctx1.strokeStyle = 'blue';
    ctx1.lineWidth = 2;
    ctx1.strokeRect(250, 50, 100, 80);
    
    // DrawString - Label
    ctx1.fillStyle = 'blue';
    ctx1.font = '14px Segoe UI';
    ctx1.fillText('Blue Rectangle', 250, 145);
}

// DrawEllipse(Pen, x, y, width, height) - Green ellipse at (400,50) 120x70
function drawGreenEllipse() {
    ctx1.beginPath();
    ctx1.strokeStyle = 'green';
    ctx1.lineWidth = 2;
    ctx1.ellipse(400 + 60, 50 + 35, 60, 35, 0, 0, 2 * Math.PI);
    ctx1.stroke();
    
    // DrawString - Label
    ctx1.fillStyle = 'green';
    ctx1.font = '14px Segoe UI';
    ctx1.fillText('Green Ellipse', 420, 135);
}

// FillRectangle(Brush, x, y, width, height) - Yellow filled rect at (50,200) 90x60
function drawYellowFilledRect() {
    ctx1.fillStyle = 'yellow';
    ctx1.fillRect(50, 200, 90, 60);
    
    // Black outline for visibility
    ctx1.strokeStyle = 'black';
    ctx1.lineWidth = 1;
    ctx1.strokeRect(50, 200, 90, 60);
    
    // DrawString - Label
    ctx1.fillStyle = '#B8860B'; // DarkGoldenrod
    ctx1.font = '14px Segoe UI';
    ctx1.fillText('Yellow Filled Rect', 50, 280);
}

// FillEllipse(Brush, x, y, width, height) - Purple filled ellipse at (200,200) 100x90
function drawPurpleFilledEllipse() {
    ctx1.beginPath();
    ctx1.fillStyle = 'purple';
    ctx1.ellipse(200 + 50, 200 + 45, 50, 45, 0, 0, 2 * Math.PI);
    ctx1.fill();
    
    // DrawString - Label
    ctx1.fillStyle = 'purple';
    ctx1.font = '14px Segoe UI';
    ctx1.fillText('Purple Filled Ellipse', 200, 305);
}

// Draw all shapes at once
function drawAllShapes() {
    clearCanvas1();
    drawRedLine();
    drawBlueRectangle();
    drawGreenEllipse();
    drawYellowFilledRect();
    drawPurpleFilledEllipse();
    
    // Title
    ctx1.fillStyle = '#2F4F4F';
    ctx1.font = 'bold 16px Segoe UI';
    ctx1.fillText('All Shapes Demonstration', 200, 370);
}

// Clear canvas to white
function clearCanvas1() {
    ctx1.fillStyle = 'white';
    ctx1.fillRect(0, 0, canvas1.width, canvas1.height);
}

// Initialize Task 1
initCanvas1();

// ============================================================================
// TASK 2: Interactive Color Selection and Drawing Tool
// ============================================================================

const canvas2 = document.getElementById('canvas2');
const ctx2 = canvas2.getContext('2d');
const colorPicker = document.getElementById('colorPicker');
const colorPreview = document.getElementById('colorPreview');
const drawingTool = document.getElementById('drawingTool');
const brushSize = document.getElementById('brushSize');
const brushSizeValue = document.getElementById('brushSizeValue');
const loadImageInput = document.getElementById('loadImage');

let isDrawing = false;
let startX, startY;
let lastX, lastY;
let tempImageData = null;

// Initialize canvas
function initCanvas2() {
    ctx2.fillStyle = 'white';
    ctx2.fillRect(0, 0, canvas2.width, canvas2.height);
}

// Color picker change
colorPicker.addEventListener('input', (e) => {
    colorPreview.style.backgroundColor = e.target.value;
});

// Initialize color preview
colorPreview.style.backgroundColor = colorPicker.value;

// Brush size change
brushSize.addEventListener('input', (e) => {
    brushSizeValue.textContent = e.target.value;
});

// Open color dialog (uses native color picker)
function openColorDialog() {
    colorPicker.click();
}

// Mouse events for drawing
canvas2.addEventListener('mousedown', (e) => {
    isDrawing = true;
    const rect = canvas2.getBoundingClientRect();
    startX = e.clientX - rect.left;
    startY = e.clientY - rect.top;
    lastX = startX;
    lastY = startY;
    
    // Save current state for rubber banding (shapes)
    if (drawingTool.value !== 'freehand') {
        tempImageData = ctx2.getImageData(0, 0, canvas2.width, canvas2.height);
    }
});

canvas2.addEventListener('mousemove', (e) => {
    if (!isDrawing) return;
    
    const rect = canvas2.getBoundingClientRect();
    const currentX = e.clientX - rect.left;
    const currentY = e.clientY - rect.top;
    
    ctx2.strokeStyle = colorPicker.value;
    ctx2.lineWidth = parseInt(brushSize.value);
    ctx2.lineCap = 'round';
    ctx2.lineJoin = 'round';
    
    if (drawingTool.value === 'freehand') {
        // Freehand drawing - continuous lines
        ctx2.beginPath();
        ctx2.moveTo(lastX, lastY);
        ctx2.lineTo(currentX, currentY);
        ctx2.stroke();
        lastX = currentX;
        lastY = currentY;
    } else {
        // Shapes - rubber banding effect
        if (tempImageData) {
            ctx2.putImageData(tempImageData, 0, 0);
        }
        drawShape(startX, startY, currentX, currentY);
    }
});

canvas2.addEventListener('mouseup', (e) => {
    if (!isDrawing) return;
    isDrawing = false;
    
    if (drawingTool.value !== 'freehand') {
        const rect = canvas2.getBoundingClientRect();
        const endX = e.clientX - rect.left;
        const endY = e.clientY - rect.top;
        
        // Restore original and draw final shape
        if (tempImageData) {
            ctx2.putImageData(tempImageData, 0, 0);
        }
        drawShape(startX, startY, endX, endY);
        tempImageData = null;
    }
});

canvas2.addEventListener('mouseleave', () => {
    isDrawing = false;
    tempImageData = null;
});

// Draw shape based on selected tool
function drawShape(x1, y1, x2, y2) {
    ctx2.strokeStyle = colorPicker.value;
    ctx2.lineWidth = parseInt(brushSize.value);
    
    const width = x2 - x1;
    const height = y2 - y1;
    
    ctx2.beginPath();
    
    switch (drawingTool.value) {
        case 'line':
            ctx2.moveTo(x1, y1);
            ctx2.lineTo(x2, y2);
            ctx2.stroke();
            break;
        case 'rectangle':
            ctx2.strokeRect(Math.min(x1, x2), Math.min(y1, y2), Math.abs(width), Math.abs(height));
            break;
        case 'ellipse':
            ctx2.ellipse(
                (x1 + x2) / 2,
                (y1 + y2) / 2,
                Math.abs(width) / 2,
                Math.abs(height) / 2,
                0, 0, 2 * Math.PI
            );
            ctx2.stroke();
            break;
    }
}

// Save drawing as PNG using SaveFileDialog concept
function saveDrawing() {
    const link = document.createElement('a');
    link.download = 'drawing.png';
    link.href = canvas2.toDataURL('image/png');
    link.click();
}

// Load image using OpenFileDialog concept
loadImageInput.addEventListener('change', (e) => {
    const file = e.target.files[0];
    if (file) {
        const img = new Image();
        img.onload = () => {
            clearCanvas2();
            // Scale to fit canvas
            const scale = Math.min(canvas2.width / img.width, canvas2.height / img.height);
            const x = (canvas2.width - img.width * scale) / 2;
            const y = (canvas2.height - img.height * scale) / 2;
            ctx2.drawImage(img, x, y, img.width * scale, img.height * scale);
        };
        img.src = URL.createObjectURL(file);
    }
});

// Clear canvas
function clearCanvas2() {
    ctx2.fillStyle = 'white';
    ctx2.fillRect(0, 0, canvas2.width, canvas2.height);
}

// Initialize Task 2
initCanvas2();

// ============================================================================
// TASK 3: Geometric Pattern Generator
// ============================================================================

const canvas3 = document.getElementById('canvas3');
const ctx3 = canvas3.getContext('2d');
const patternType = document.getElementById('patternType');
const complexity = document.getElementById('complexity');
const complexityValue = document.getElementById('complexityValue');
const primaryColor = document.getElementById('primaryColor');
const secondaryColor = document.getElementById('secondaryColor');
const randomColors = document.getElementById('randomColors');
const generationTime = document.getElementById('generationTime');

// Initialize canvas
function initCanvas3() {
    ctx3.fillStyle = 'white';
    ctx3.fillRect(0, 0, canvas3.width, canvas3.height);
}

// Complexity slider
complexity.addEventListener('input', (e) => {
    complexityValue.textContent = e.target.value;
});

// Generate random color
function getRandomColor() {
    return '#' + Math.floor(Math.random() * 16777215).toString(16).padStart(6, '0');
}

// Get color based on settings
function getColor(index, useAlternating = true) {
    if (randomColors.checked) {
        return getRandomColor();
    }
    if (useAlternating) {
        return index % 2 === 0 ? primaryColor.value : secondaryColor.value;
    }
    return primaryColor.value;
}

// Generate pattern
function generatePattern() {
    const startTime = performance.now();
    
    ctx3.fillStyle = 'white';
    ctx3.fillRect(0, 0, canvas3.width, canvas3.height);
    
    const pattern = patternType.value;
    const comp = parseInt(complexity.value);
    
    switch (pattern) {
        case 'concentric':
            drawConcentricCircles(comp);
            break;
        case 'checkerboard':
            drawCheckerboard(comp);
            break;
        case 'diagonal':
            drawDiagonalLines(comp);
            break;
        case 'spiral':
            drawSpiral(comp);
            break;
    }
    
    const endTime = performance.now();
    generationTime.textContent = `${(endTime - startTime).toFixed(2)} ms`;
}

// Concentric Circles - 10 circles with increasing radius and alternating colors
function drawConcentricCircles(count) {
    const centerX = canvas3.width / 2;
    const centerY = canvas3.height / 2;
    const maxRadius = Math.min(centerX, centerY) - 10;
    
    for (let i = count; i > 0; i--) {
        const radius = (maxRadius * i) / count;
        
        ctx3.beginPath();
        ctx3.fillStyle = getColor(i);
        ctx3.arc(centerX, centerY, radius, 0, 2 * Math.PI);
        ctx3.fill();
        
        ctx3.strokeStyle = 'black';
        ctx3.lineWidth = 1;
        ctx3.stroke();
    }
}

// Checkerboard - 8x8 grid with alternating black and white squares
function drawCheckerboard(gridSize) {
    const cellWidth = canvas3.width / gridSize;
    const cellHeight = canvas3.height / gridSize;
    
    for (let row = 0; row < gridSize; row++) {
        for (let col = 0; col < gridSize; col++) {
            ctx3.fillStyle = getColor(row + col);
            ctx3.fillRect(col * cellWidth, row * cellHeight, cellWidth, cellHeight);
        }
    }
    
    // Draw grid lines
    ctx3.strokeStyle = 'gray';
    ctx3.lineWidth = 1;
    for (let i = 0; i <= gridSize; i++) {
        ctx3.beginPath();
        ctx3.moveTo(i * cellWidth, 0);
        ctx3.lineTo(i * cellWidth, canvas3.height);
        ctx3.stroke();
        
        ctx3.beginPath();
        ctx3.moveTo(0, i * cellHeight);
        ctx3.lineTo(canvas3.width, i * cellHeight);
        ctx3.stroke();
    }
}

// Diagonal Lines - Lines at 45-degree angles covering the canvas
function drawDiagonalLines(lineCount) {
    const spacing = canvas3.width / lineCount;
    const total = lineCount * 3;
    
    ctx3.lineWidth = 2;
    
    // Diagonal lines from top-left to bottom-right
    for (let i = -total; i <= total; i++) {
        ctx3.beginPath();
        ctx3.strokeStyle = getColor(i);
        const offset = i * spacing;
        ctx3.moveTo(offset, 0);
        ctx3.lineTo(offset + canvas3.width, canvas3.height);
        ctx3.stroke();
    }
    
    // Opposite diagonal lines
    for (let i = -total; i <= total; i++) {
        ctx3.beginPath();
        ctx3.strokeStyle = getColor(i + 1);
        const offset = i * spacing;
        ctx3.moveTo(offset, canvas3.height);
        ctx3.lineTo(offset + canvas3.width, 0);
        ctx3.stroke();
    }
}

// Spiral Pattern - Mathematical spiral using line segments (Archimedean spiral)
function drawSpiral(rotations) {
    const centerX = canvas3.width / 2;
    const centerY = canvas3.height / 2;
    
    const a = 0;  // Starting radius
    const b = 3;  // Growth rate
    const pointsPerRotation = 100;
    const totalPoints = rotations * pointsPerRotation;
    
    ctx3.lineWidth = 2;
    
    let prevX = centerX;
    let prevY = centerY;
    
    for (let i = 1; i < totalPoints; i++) {
        const theta = (2 * Math.PI * i) / pointsPerRotation;
        const r = a + b * theta;
        
        const x = centerX + r * Math.cos(theta);
        const y = centerY + r * Math.sin(theta);
        
        ctx3.beginPath();
        
        if (randomColors.checked) {
            ctx3.strokeStyle = getRandomColor();
        } else {
            // Gradient effect between colors
            const ratio = i / totalPoints;
            const c1 = hexToRgb(primaryColor.value);
            const c2 = hexToRgb(secondaryColor.value);
            const r_col = Math.round(c1.r + (c2.r - c1.r) * ratio);
            const g_col = Math.round(c1.g + (c2.g - c1.g) * ratio);
            const b_col = Math.round(c1.b + (c2.b - c1.b) * ratio);
            ctx3.strokeStyle = `rgb(${r_col}, ${g_col}, ${b_col})`;
        }
        
        ctx3.moveTo(prevX, prevY);
        ctx3.lineTo(x, y);
        ctx3.stroke();
        
        prevX = x;
        prevY = y;
    }
}

// Helper: Convert hex color to RGB
function hexToRgb(hex) {
    const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
    return result ? {
        r: parseInt(result[1], 16),
        g: parseInt(result[2], 16),
        b: parseInt(result[3], 16)
    } : { r: 0, g: 0, b: 0 };
}

// Initialize Task 3
initCanvas3();

// ============================================================================
// TASK 4: Image Processing and Effects Application
// ============================================================================

const canvas4original = document.getElementById('canvas4original');
const ctx4original = canvas4original.getContext('2d');
const canvas4processed = document.getElementById('canvas4processed');
const ctx4processed = canvas4processed.getContext('2d');
const loadImage4Input = document.getElementById('loadImage4');
const brightnessSlider = document.getElementById('brightnessSlider');
const brightnessValueDisplay = document.getElementById('brightnessValue');
const imageInfo = document.getElementById('imageInfo');
const fitToScreen = document.getElementById('fitToScreen');

let originalImageData = null;
let currentImageData = null;
let loadedImage = null;
let imageFileInfo = { name: '', size: 0, type: '' };

// Initialize canvases
function initCanvas4() {
    ctx4original.fillStyle = '#d0d0d0';
    ctx4original.fillRect(0, 0, canvas4original.width, canvas4original.height);
    ctx4original.fillStyle = '#888';
    ctx4original.font = '16px Segoe UI';
    ctx4original.textAlign = 'center';
    ctx4original.fillText('Load an image', canvas4original.width / 2, canvas4original.height / 2);
    
    ctx4processed.fillStyle = '#d0d0d0';
    ctx4processed.fillRect(0, 0, canvas4processed.width, canvas4processed.height);
    ctx4processed.fillStyle = '#888';
    ctx4processed.font = '16px Segoe UI';
    ctx4processed.textAlign = 'center';
    ctx4processed.fillText('Processed image', canvas4processed.width / 2, canvas4processed.height / 2);
}

// Load image
loadImage4Input.addEventListener('change', (e) => {
    const file = e.target.files[0];
    if (file) {
        imageFileInfo = { name: file.name, size: file.size, type: file.type };
        
        const img = new Image();
        img.onload = () => {
            loadedImage = img;
            
            // Draw on both canvases
            drawImageOnCanvas(ctx4original, img);
            drawImageOnCanvas(ctx4processed, img);
            
            // Store original image data
            originalImageData = ctx4processed.getImageData(0, 0, canvas4processed.width, canvas4processed.height);
            currentImageData = ctx4processed.getImageData(0, 0, canvas4processed.width, canvas4processed.height);
            
            // Update info
            updateImageInfo(img);
            
            // Reset brightness slider
            brightnessSlider.value = 0;
            brightnessValueDisplay.textContent = '0';
        };
        img.src = URL.createObjectURL(file);
    }
});

// Draw image on canvas with scaling
function drawImageOnCanvas(ctx, img) {
    const canvas = ctx.canvas;
    ctx.fillStyle = '#d0d0d0';
    ctx.fillRect(0, 0, canvas.width, canvas.height);
    
    if (fitToScreen.checked) {
        const scale = Math.min(canvas.width / img.width, canvas.height / img.height);
        const x = (canvas.width - img.width * scale) / 2;
        const y = (canvas.height - img.height * scale) / 2;
        ctx.drawImage(img, x, y, img.width * scale, img.height * scale);
    } else {
        const x = (canvas.width - img.width) / 2;
        const y = (canvas.height - img.height) / 2;
        ctx.drawImage(img, x, y);
    }
}

// Update image information display
function updateImageInfo(img) {
    const sizeKB = (imageFileInfo.size / 1024).toFixed(2);
    imageInfo.textContent = 
        `Dimensions: ${img.width} x ${img.height} px\n` +
        `File Size: ${sizeKB} KB\n` +
        `Format: ${imageFileInfo.type.split('/')[1].toUpperCase()}\n` +
        `File: ${imageFileInfo.name}`;
}

// Brightness slider
brightnessSlider.addEventListener('input', (e) => {
    if (!originalImageData) return;
    
    brightnessValueDisplay.textContent = e.target.value;
    
    // Reset to original and apply brightness
    currentImageData = new ImageData(
        new Uint8ClampedArray(originalImageData.data),
        originalImageData.width,
        originalImageData.height
    );
    applyBrightnessToImageData(currentImageData, parseInt(e.target.value));
    ctx4processed.putImageData(currentImageData, 0, 0);
});

// Apply grayscale effect
// Formula: Gray = 0.299*R + 0.587*G + 0.114*B
function applyGrayscale() {
    if (!currentImageData) return;
    
    const data = currentImageData.data;
    
    for (let i = 0; i < data.length; i += 4) {
        const r = data[i];
        const g = data[i + 1];
        const b = data[i + 2];
        
        // Luminance formula
        const gray = Math.round(0.299 * r + 0.587 * g + 0.114 * b);
        
        data[i] = gray;     // R
        data[i + 1] = gray; // G
        data[i + 2] = gray; // B
        // Alpha stays the same
    }
    
    ctx4processed.putImageData(currentImageData, 0, 0);
}

// Apply color inversion (negative)
// Formula: Inverted = 255 - Original
function applyInvert() {
    if (!currentImageData) return;
    
    const data = currentImageData.data;
    
    for (let i = 0; i < data.length; i += 4) {
        data[i] = 255 - data[i];         // R
        data[i + 1] = 255 - data[i + 1]; // G
        data[i + 2] = 255 - data[i + 2]; // B
        // Alpha stays the same
    }
    
    ctx4processed.putImageData(currentImageData, 0, 0);
}

// Apply brightness adjustment
function adjustBrightness(amount) {
    if (!currentImageData) return;
    
    applyBrightnessToImageData(currentImageData, amount);
    ctx4processed.putImageData(currentImageData, 0, 0);
}

// Helper: Apply brightness to image data
function applyBrightnessToImageData(imageData, brightness) {
    const data = imageData.data;
    
    for (let i = 0; i < data.length; i += 4) {
        data[i] = Math.max(0, Math.min(255, data[i] + brightness));     // R
        data[i + 1] = Math.max(0, Math.min(255, data[i + 1] + brightness)); // G
        data[i + 2] = Math.max(0, Math.min(255, data[i + 2] + brightness)); // B
    }
}

// Apply edge detection using Sobel operator (3x3 convolution matrix)
// Sobel Gx: [-1, 0, 1; -2, 0, 2; -1, 0, 1]
// Sobel Gy: [-1, -2, -1; 0, 0, 0; 1, 2, 1]
function applyEdgeDetection() {
    if (!currentImageData) return;
    
    // First convert to grayscale
    applyGrayscale();
    
    const width = currentImageData.width;
    const height = currentImageData.height;
    const srcData = currentImageData.data.slice(); // Copy
    const dstData = currentImageData.data;
    
    // Sobel kernels
    const gx = [[-1, 0, 1], [-2, 0, 2], [-1, 0, 1]];
    const gy = [[-1, -2, -1], [0, 0, 0], [1, 2, 1]];
    
    for (let y = 1; y < height - 1; y++) {
        for (let x = 1; x < width - 1; x++) {
            let sumGx = 0;
            let sumGy = 0;
            
            // Apply 3x3 kernel
            for (let ky = -1; ky <= 1; ky++) {
                for (let kx = -1; kx <= 1; kx++) {
                    const idx = ((y + ky) * width + (x + kx)) * 4;
                    const pixel = srcData[idx]; // Grayscale value
                    
                    sumGx += pixel * gx[ky + 1][kx + 1];
                    sumGy += pixel * gy[ky + 1][kx + 1];
                }
            }
            
            // Calculate gradient magnitude
            let magnitude = Math.sqrt(sumGx * sumGx + sumGy * sumGy);
            magnitude = Math.min(255, Math.max(0, magnitude));
            
            const dstIdx = (y * width + x) * 4;
            dstData[dstIdx] = magnitude;
            dstData[dstIdx + 1] = magnitude;
            dstData[dstIdx + 2] = magnitude;
        }
    }
    
    ctx4processed.putImageData(currentImageData, 0, 0);
}

// Reset to original image
function resetToOriginal() {
    if (!originalImageData) return;
    
    currentImageData = new ImageData(
        new Uint8ClampedArray(originalImageData.data),
        originalImageData.width,
        originalImageData.height
    );
    ctx4processed.putImageData(currentImageData, 0, 0);
    
    brightnessSlider.value = 0;
    brightnessValueDisplay.textContent = '0';
}

// Save processed image
function saveProcessedImage() {
    if (!currentImageData) {
        alert('No image to save!');
        return;
    }
    
    const link = document.createElement('a');
    link.download = 'processed_image.png';
    link.href = canvas4processed.toDataURL('image/png');
    link.click();
}

// Fit to screen toggle
fitToScreen.addEventListener('change', () => {
    if (loadedImage) {
        drawImageOnCanvas(ctx4original, loadedImage);
        
        // Re-apply current processing
        drawImageOnCanvas(ctx4processed, loadedImage);
        originalImageData = ctx4processed.getImageData(0, 0, canvas4processed.width, canvas4processed.height);
        currentImageData = new ImageData(
            new Uint8ClampedArray(originalImageData.data),
            originalImageData.width,
            originalImageData.height
        );
    }
});

// Initialize Task 4
initCanvas4();

// ============================================================================
// INITIALIZATION COMPLETE
// ============================================================================

console.log('Laboratory Work 11 - Web Version Loaded Successfully!');
console.log('GDI+ Graphics concepts implemented using HTML5 Canvas API');



