from flask import Flask, request, jsonify
from paddleocr import PaddleOCR
import os

app = Flask(__name__)

ocr = PaddleOCR(lang="pt")

@app.route("/ocr", methods=["POST"])
def process():

    file = request.files["file"]

    path = f"/tmp/{file.filename}"
    file.save(path)

    result = ocr.ocr(path)

    texts = []

    for line in result:
        for word in line:
            texts.append(word[1][0])

    return jsonify({
        "text": " ".join(texts)
    })

app.run(host="0.0.0.0", port=5000)