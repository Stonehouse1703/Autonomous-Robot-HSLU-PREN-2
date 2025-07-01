from flask import Flask, jsonify, request
from ultralytics import YOLO
import subprocess
import numpy as np
from PIL import Image
from io import BytesIO
import os
from datetime import datetime

app = Flask(__name__)

# Modelle laden
base_path = os.path.expanduser("/home/pi/netcore/feive/Resources")
objectModel = YOLO(os.path.join(base_path, "ObjectDetection11n.onnx"))
nodeModel = YOLO(os.path.join(base_path, "NodeDetection11n.onnx"))

# Speicherverzeichnis für Bilder
save_dir = os.path.join(os.path.expanduser("~"), "Desktop", "camera_captures")
os.makedirs(save_dir, exist_ok=True)

def PrintResults(object_list):
    print("-----")
    for i, obj in enumerate(object_list, 1):
        print(f"[{i}] {obj['label']} - Confidence: {obj['confidence']:.2%}")
    print("-----")

def save_image(image, detection=False):
    """Speichert das Bild auf dem Desktop"""
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S_%f")
    prefix = "detection_" if detection else "frame_"
    filename = f"{prefix}{timestamp}.jpg"
    filepath = os.path.join(save_dir, filename)

    try:
        Image.fromarray(image).save(filepath, quality=95, subsampling=0)
        print(f"Bild gespeichert: {filepath}")
    except Exception as e:
        print(f"Fehler beim Speichern: {e}")

def run_detection(model_instance):
    try:
        # Bild von Kamera aufnehmen (gedreht um 180°)
        cmd = [
            'libcamera-still',
            '--width', '1920',
            '--height', '1080',
            '--timeout', '1',
            '--output', '-',
            '--nopreview',
            '--rotation', '180'
        ]
        result = subprocess.run(cmd, capture_output=True, timeout=4)

        if result.returncode != 0:
            return jsonify({"error": "Kamerabild konnte nicht aufgenommen werden"}), 500

        jpeg_bytes = result.stdout
        image = Image.open(BytesIO(jpeg_bytes)).convert("RGB")

        # Bildanalyse mit YOLO
        results = model_instance(image, verbose=False, conf=0.2)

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

        frame = np.array(image)
        save_image(frame, detection=True)
        
        PrintResults(object_list)
        return jsonify({"data": {"objects": object_list}})
    except Exception as e:
        return jsonify({"error": str(e)}), 500

@app.route('/detect/<model_id>', methods=['GET'])
def detect_with_model_id(model_id):
    if model_id == "1":
        return run_detection(objectModel)
    elif model_id == "2":
        return run_detection(nodeModel)
    else:
        return jsonify({"error": "Ungültige Modell-ID"}), 400

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000)

