# Borra de la foto del embed el cartel "Operador" visto desde atrás. Usar después de regrabar la toma E_Itch, desde Trailer/.
import cv2, numpy as np
i = cv2.imread('tomas/itch/sala_ancha.jpg'); x0, y0, x1, y1 = 2090, 700, 2180, 775
z = i[y0:y1, x0:x1]; g = z.astype(np.int16).max(2); fondo = cv2.medianBlur(z, 31).max(2).astype(np.int16)
m = np.zeros(i.shape[:2], np.uint8); m[y0:y1, x0:x1] = cv2.dilate(((fondo - g) > 9).astype(np.uint8) * 255, np.ones((5, 5)))
cv2.imwrite('tomas/itch/sala_embed.jpg', cv2.inpaint(i, m, 5, cv2.INPAINT_TELEA), [cv2.IMWRITE_JPEG_QUALITY, 96])
