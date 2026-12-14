# python sheet.py <out folder> <skin-colour>...: contact sheets of the generated styles, big, in motion and at 32 px on white and dark
import sys
from PIL import Image
out=sys.argv[1];b='../../assets/';R="Normal Link Help Working Busy Text Precision Handwriting Unavailable Vertical Horizontal DiagonalNWSE DiagonalNESW Move Alternate".split()
for skin,c in [x.split('-') for x in sys.argv[2:]]:
    W=Image.new('RGB',(1240,820),(201,200,196));p=f'{b}catalog/skins/{skin}/{c}/States/'
    for i,r in enumerate(R):
        im=Image.open(p+r+'.png').convert('RGBA');im=im.crop((0,0,256,256)).resize((145,145));W.paste(im,(5+i%8*154,5+i//8*152),im)
    for j,r in enumerate(('Busy','Working')):
        im=Image.open(p+r+'.png').convert('RGBA');n=im.height//256
        for k in range(10):
            f=im.crop((0,k*n//10*256,256,k*n//10*256+256)).resize((118,118));W.paste(f,(5+k*123,312+j*124),f)
    for j,bg in enumerate(((255,255,255),(28,29,32))):
        for z,s in enumerate((48,32)):
            d=Image.new('RGB',(15*(s+8)+12,s+12),bg)
            for i,r in enumerate(R):
                f=Image.open(f'{b}themes/{skin}-{c}/preview/{r}.png').convert('RGBA').resize((s,s),Image.LANCZOS);d.paste(f,(10+i*(s+8),6),f)
            W.paste(d,(5+z*0,566+j*62+z*130) if z==0 else (5,692+j*48))
    W.save(f'{out}/{skin}-{c}.png')
