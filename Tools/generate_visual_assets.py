#!/usr/bin/env python3
"""Generate original seamless textures for the Neon Run prototype."""

import math
import random
import struct
import zlib
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
TEXTURE_DIR = ROOT / "Assets" / "Resources" / "Textures"


def write_png(path, width, height, pixels):
    def chunk(tag, data):
        body = tag + data
        return struct.pack(">I", len(data)) + body + struct.pack(">I", zlib.crc32(body) & 0xFFFFFFFF)

    raw = b"".join(
        b"\x00" + bytes(channel for pixel in row for channel in pixel)
        for row in pixels
    )
    png = (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", struct.pack(">2I5B", width, height, 8, 2, 0, 0, 0))
        + chunk(b"IDAT", zlib.compress(raw, 9))
        + chunk(b"IEND", b"")
    )
    path.write_bytes(png)


def smooth_noise_tile(size, grid_size, seed):
    random.seed(seed)
    grid = [[random.uniform(-1.0, 1.0) for _ in range(grid_size)] for _ in range(grid_size)]
    result = []
    for y in range(size):
        gy = y * grid_size / size
        y0 = int(gy) % grid_size
        y1 = (y0 + 1) % grid_size
        fy = gy - int(gy)
        row = []
        for x in range(size):
            gx = x * grid_size / size
            x0 = int(gx) % grid_size
            x1 = (x0 + 1) % grid_size
            fx = gx - int(gx)
            fx = fx * fx * (3.0 - 2.0 * fx)
            fy_smooth = fy * fy * (3.0 - 2.0 * fy)
            top = grid[y0][x0] * (1.0 - fx) + grid[y0][x1] * fx
            bottom = grid[y1][x0] * (1.0 - fx) + grid[y1][x1] * fx
            row.append(top * (1.0 - fy_smooth) + bottom * fy_smooth)
        result.append(row)
    return result


def asphalt_texture():
    size = 128
    noise = smooth_noise_tile(size, 18, 8264)
    random.seed(192)
    pixels = []
    for y in range(size):
        row = []
        for x in range(size):
            grain = random.randrange(-7, 8)
            value = int(39 + noise[y][x] * 13 + grain)
            row.append((value, value + 3, value + 7))
        pixels.append(row)
    write_png(TEXTURE_DIR / "asphalt_tile.png", size, size, pixels)


def facade_texture():
    width, height = 128, 128
    pixels = []
    for y in range(height):
        row = []
        for x in range(width):
            column = x % 32
            floor = y % 32
            if column < 3 or column > 28 or floor < 3 or floor > 28:
                row.append((15, 25, 34))
            else:
                glow = (x // 32 + y // 32) % 4
                if glow == 0:
                    row.append((95, 155, 176))
                elif glow == 1:
                    row.append((42, 91, 112))
                elif glow == 2:
                    row.append((129, 116, 74))
                else:
                    row.append((38, 70, 91))
        pixels.append(row)
    write_png(TEXTURE_DIR / "city_facade.png", width, height, pixels)


def main():
    TEXTURE_DIR.mkdir(parents=True, exist_ok=True)
    asphalt_texture()
    facade_texture()
    for image in sorted(TEXTURE_DIR.glob("*.png")):
        print(f"{image.relative_to(ROOT)} ({image.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
