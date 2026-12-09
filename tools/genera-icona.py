"""
Genera l'icona del programma (src/FenceAlternativeVB/app.ico) e un'anteprima PNG.

Disegno "A": contenitore blu con barra del titolo scura, bordo bianco e quattro icone.
Ogni dimensione viene disegnata direttamente (non ridotta da quella grande) con un
leggero sovracampionamento, così resta nitida anche a 16 px.

Uso:  python tools/genera-icona.py        (richiede Pillow: pip install pillow)
"""
from pathlib import Path
from PIL import Image, ImageDraw

SIZES = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256]
BODY = (58, 110, 180, 240)
HEAD = (28, 52, 96, 255)
WHITE = (255, 255, 255, 255)


def draw(size: int) -> Image.Image:
    ss = 8                       # sovracampionamento
    n = size * ss
    im = Image.new("RGBA", (n, n), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    u = n / 256.0                # unità del disegno di riferimento (256 px)

    def box(x0, y0, x1, y1):
        return [round(x0 * u), round(y0 * u), round(x1 * u), round(y1 * u)]

    small = size <= 24
    border = (16 if small else 10) * u          # bordo più spesso in piccolo
    radius = (30 if small else 28) * u
    outer = box(12, 24, 244, 240) if small else box(16, 28, 240, 236)
    head_h = (64 if small else 56) * u

    # corpo e barra del titolo
    d.rounded_rectangle(outer, radius=radius, fill=BODY)
    x0, y0, x1, y1 = outer
    d.rounded_rectangle([x0, y0, x1, y0 + head_h + radius], radius=radius, fill=HEAD)
    d.rectangle([x0, y0 + head_h, x1, y0 + head_h + radius], fill=BODY)

    # quattro icone (rettangoli arrotondati bianchi)
    gap_x, gap_y = (x1 - x0), (y1 - (y0 + head_h))
    iw, ih = gap_x * 0.29, gap_y * 0.30
    cols = [x0 + gap_x * 0.16, x0 + gap_x * 0.55]
    rows = [y0 + head_h + gap_y * 0.13, y0 + head_h + gap_y * 0.55]
    r_icon = max(1, round(iw * 0.18))
    for cx in cols:
        for cy in rows:
            d.rounded_rectangle([round(cx), round(cy), round(cx + iw), round(cy + ih)], radius=r_icon, fill=WHITE)

    # bordo bianco (staccato dallo sfondo scuro o chiaro)
    d.rounded_rectangle(outer, radius=radius, outline=WHITE, width=max(ss, round(border)))
    return im.resize((size, size), Image.LANCZOS)


def main():
    root = Path(__file__).resolve().parent.parent
    images = [draw(s) for s in SIZES]
    ico = root / "src" / "FenceAlternativeVB" / "app.ico"
    images[-1].save(ico, format="ICO", sizes=[(s, s) for s in SIZES], append_images=images[:-1])
    preview = Image.new("RGBA", (sum(SIZES) + 10 * len(SIZES), 256), (240, 240, 240, 255))
    x = 0
    for s, im in zip(SIZES, images):
        preview.alpha_composite(im, (x, 256 - s))
        x += s + 10
    preview.save(root / "tools" / "anteprima-icona.png")
    print(f"Scritto {ico}")


if __name__ == "__main__":
    main()
