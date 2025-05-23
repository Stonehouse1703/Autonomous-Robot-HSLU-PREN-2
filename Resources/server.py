from flask import Flask, jsonify, request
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

# Modelle laden
model1 = YOLO("Resources/bestObject.onnx")
model2 = YOLO("Resources/bestPoint.onnx")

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
    camera_active = True

    while True:
        try:
            cmd = [
                'libcamera-still',
                '--width', '1920',
                '--height', '1080',
                '--timeout', '1',
                '--output', '-',
                '--encoding', 'jpeg',
                '--nopreview'
            ]
            result = subprocess.run(cmd, capture_output=True, timeout=2)

            if result.returncode == 0:
                jpeg_bytes = result.stdout
                img = Image.open(BytesIO(jpeg_bytes))
                frame = np.array(img)

                with lock:
                    latest_frame = frame.copy()
        except Exception as e:
            print(f"Fehler beim Kamerazugriff: {e}")
            camera_active = False
            time.sleep(2)

def run_detection(model_instance):
    if not camera_active:
        return jsonify({"error": "Kamera nicht bereit"}), 503

    with lock:
        if latest_frame is None:
            return jsonify({"error": "Noch kein Frame empfangen"}), 503
        frame = latest_frame.copy()

    try:
        results = model_instance(frame, verbose=False, conf=0.5)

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

        save_image(frame, detection=True)

        return jsonify({"data": {"objects": object_list}})
    except Exception as e:
        return jsonify({"error": str(e)}), 500

@app.route('/detect/<model_id>', methods=['GET'])
def detect_with_model_id(model_id):
    if model_id == "1":
        return run_detection(model1)
    elif model_id == "2":
        return run_detection(model2)
    else:
        return jsonify({"error": "Ungültige Modell-ID"}), 400

# Starte Kamerathread im Hintergrund
Thread(target=camera_thread, daemon=True).start()

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000)
