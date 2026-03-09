FROM paddlepaddle/paddle:2.6.2

WORKDIR /app

RUN pip install --upgrade pip

RUN pip install --no-cache-dir \
    numpy==1.26.4 \
    paddleocr==2.7.0.3 \
    flask \
    opencv-python-headless

COPY ocr_service.py .

EXPOSE 5000

CMD ["python", "ocr_service.py"]