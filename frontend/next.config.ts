import type { NextConfig } from "next";

const urlApi = (process.env.API_URL ?? "http://localhost:5080").replace(/\/+$/, "");

const encabezadosSeguridad = [
  { key: "X-Content-Type-Options", value: "nosniff" },
  { key: "Referrer-Policy", value: "strict-origin-when-cross-origin" },
  { key: "X-Frame-Options", value: "DENY" },
];

const nextConfig: NextConfig = {
  images: {
    loader: "custom",
    loaderFile: "./src/lib/cloudinaryLoader.ts",
  },
  async rewrites() {
    return [
      {
        source: "/backend/:path*",
        destination: `${urlApi}/:path*`,
      },
    ];
  },
  async headers() {
    return [
      {
        source: "/:path*",
        headers: encabezadosSeguridad,
      },
    ];
  },
};

export default nextConfig;
