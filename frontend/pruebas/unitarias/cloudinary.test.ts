import { afterEach, describe, expect, it } from "vitest";
import { loaderCloudinary, urlCloudinary } from "@/lib/cloudinary";

const envOriginal = process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME;

afterEach(() => {
  if (envOriginal === undefined) {
    delete process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME;
  } else {
    process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME = envOriginal;
  }
});

describe("cloudinary", () => {
  it("genera URLs con f_auto,q_auto y el preset indicado", () => {
    expect(urlCloudinary("manzana-shop/equipos/iphone 15", "tarjeta", "demo")).toBe(
      "https://res.cloudinary.com/demo/image/upload/f_auto,q_auto,c_limit,w_400/manzana-shop/equipos/iphone%2015",
    );
    expect(urlCloudinary("manzana-shop/equipos/foto1", "og", "demo")).toBe(
      "https://res.cloudinary.com/demo/image/upload/f_auto,q_auto,c_pad,w_1200,h_630,b_white/manzana-shop/equipos/foto1",
    );
    expect(urlCloudinary("manzana-shop/tienda/logo1", "logo", "demo")).toBe(
      "https://res.cloudinary.com/demo/image/upload/f_auto,q_auto,c_limit,w_144/manzana-shop/tienda/logo1",
    );
  });

  it("devuelve cadena vacía si no hay cloudName configurado", () => {
    delete process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME;
    expect(urlCloudinary("manzana-shop/tienda/logo1", "logo")).toBe("");
  });

  it("mapea el loader personalizado a los tamaños fijos permitidos", () => {
    process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME = "demo";
    expect(loaderCloudinary({ src: "manzana-shop/tienda/logo1", width: 36 })).toContain(
      "f_auto,q_auto,c_limit,w_144/manzana-shop/tienda/logo1",
    );
    expect(loaderCloudinary({ src: "manzana-shop/equipos/f1", width: 160 })).toContain(
      "c_fill,w_160,h_160",
    );
    expect(loaderCloudinary({ src: "manzana-shop/equipos/f1", width: 380 })).toContain(
      "c_limit,w_400",
    );
    expect(loaderCloudinary({ src: "manzana-shop/equipos/f1", width: 750 })).toContain(
      "c_limit,w_800",
    );
    expect(loaderCloudinary({ src: "manzana-shop/equipos/f1", width: 1920 })).toContain(
      "c_limit,w_1200",
    );
  });
});
