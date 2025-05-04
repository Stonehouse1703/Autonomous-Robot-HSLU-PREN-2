from flask import Flask, jsonify
from ultralytics import YOLO
from threading import Thread, Lock
import subprocess
import numpy as np
from PIL import Image
from io import BytesIO
import time
import os
from datetime import datetime

app = Flask(__name__)
model = YOLO("Resources/best3.pt")

# Globale Variablen
latest_frame = None
lock = Lock()
camera_active = False
save_dir = os.path.join(os.path.expanduser("~"), "Desktop", "camera_captures")
os.makedirs(save_dir, exist_ok=True)

def save_image(image, detection=False):
    """Speichert das Bild in Originalgröße auf dem Desktop"""
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S_%f")
    prefix = "detection_" if detection else "frame_"
    filename = f"{prefix}{timestamp}.jpg"
    filepath = os.path.join(save_dir, filename)

    try:
        Image.fromarray(image).save(filepath, quality=95, subsampling=0)
        print(f"Bild gespeichert: {filepath}")
    except Exception as e:
        print(f"Fehler beim Speichern: {e}")

def camera_thread():
    global latest_frame, camera_active

    while True:
        try:
            cmd = [
                'libcamera-vid',
                '--nopreview',
                '--codec', 'mjpeg',
                '--output', '-',
                '--timeout', '0',
                '--framerate', '20',
                '--width', '1920',
                '--height', '1080',
                '--flush'
            ]

            with subprocess.Popen(cmd, stdout=subprocess.PIPE, stderr=subprocess.PIPE, bufsize=0) as proc:
                print("Kamera-Prozess gestartet")
                camera_active = True
                jpeg_bytes = b''

                while True:
                    chunk = proc.stdout.read(1024)
                    if not chunk:
                        break

                    jpeg_bytes += chunk
                    start = jpeg_bytes.find(b'\xff\xd8')
                    end = jpeg_bytes.find(b'\xff\xd9')

                    if start != -1 and end != -1:
                        try:
                            img = Image.open(BytesIO(jpeg_bytes[start:end+2]))
                            frame = np.array(img)
                            with lock:
                                latest_frame = frame.copy()

                            jpeg_bytes = jpeg_bytes[end+2:]
                        except Exception as e:
                            print(f"Bildverarbeitungsfehler: {e}")

        except Exception as e:
            print(f"Kamerafehler: {str(e)}")
            camera_active = False
            time.sleep(2)

# Thread starten
Thread(target=camera_thread, daemon=True).start()

from flask import request  # ergänzen falls nicht vorhanden

@app.route('/detect_image', methods=['POST'])
def detect_image():
    if 'image' not in request.files:
        return jsonify({"error": "Kein Bild hochgeladen"}), 400

    file = request.files['image']
    if file.filename == '':
        return jsonify({"error": "Leerer Dateiname"}), 400

    try:
        img = Image.open(file.stream).convert('RGB')
        frame = np.array(img)

        results = model(frame, verbose=False, conf=0.5)

        object_list = []
        for box in results[0].boxes:
            object_list.append({
                "label": results[0].names[int(box.cls)],
                "confidence": float(box.conf),
                "x1": float(box.xyxy[0][0]),
                "y1": float(box.xyxy[0][1]),
                "x2": float(box.xyxy[0][2]),
                "y2": float(box.xyxy[0][3])
            })

        # Optional: Bild speichern
        save_image(frame, detection=True)

        return jsonify({"data": {"objects": object_list}})
    except Exception as e:
        return jsonify({"error": str(e)}), 500
    
    

@app.route('/detect', methods=['GET'])
def detect():
    if not camera_active:
        return jsonify({"error": "Kamera nicht bereit"}), 503

    with lock:
        if latest_frame is None:
            return jsonify({"error": "Noch kein Frame empfangen"}), 503
        frame = latest_frame.copy()

    try:
        results = model(frame, verbose=False, conf=0.5)

        object_list = []
        for box in results[0].boxes:
            object_list.append({
                "label": results[0].names[int(box.cls)],
                "confidence": float(box.conf),
                "x1": float(box.xyxy[0][0]),
                "y1": float(box.xyxy[0][1]),
                "x2": float(box.xyxy[0][2]),
                "y2": float(box.xyxy[0][3])
            })

        # Speichere Frame mit Detektionen in Originalgröße
        save_image(frame, detection=True)

        return jsonify({"data": {"objects": object_list}})
    except Exception as e:
        return jsonify({"error": str(e)}), 500

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000)