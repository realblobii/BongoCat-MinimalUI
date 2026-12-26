"""Run at the repository root with Pillow, numpy and scipy."""
from PIL import Image, ImageFont, ImageDraw
from scipy.ndimage import distance_transform_edt
import numpy as np

font = ImageFont.truetype('assets/Fredoka[wdth,wght].ttf', 128)
font.set_variation_by_axes([700, 105])
with open('assets/Glyphs.bin','wb') as out:
    for ch in '0123456789,*.kmb':
        im = Image.new('L',(192,192))
        draw = ImageDraw.Draw(im)
        if ch == '*':
            y,x = np.mgrid[-96:96,-96:96]
            r = np.hypot(x,y)
            angle = (np.arctan2(y,x)+np.pi/8)%(np.pi/4)-np.pi/8
            tooth = np.hypot(np.maximum(0,abs(r*np.sin(angle))-6),
                             np.maximum(0,abs(r*np.cos(angle)-49)-6)) < 9
            mask = ((r<49)|tooth)&(r>22)
        else:
            l,t,right,b = font.getbbox(ch)
            draw.text((96-(l+right)/2,96-(t+b)/2),ch,font=font,fill=255,stroke_width=2,stroke_fill=255)
            mask = np.asarray(im)>127
        out.write(bytes([np.ptp(np.where(mask)[1])+1]))
        d = distance_transform_edt(mask)-distance_transform_edt(~mask)
        out.write(np.clip(128+d[::-1]*3,0,255).astype('uint8').tobytes())
